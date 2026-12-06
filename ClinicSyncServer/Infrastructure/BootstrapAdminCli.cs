using System.Security.Cryptography;
using System.Text;
using ClinicSyncServer.Common.Data;
using ClinicSyncServer.Common.Opciones;
using ClinicSyncServer.Common.Abstracciones;
using ClinicSyncServer.Features.Usuarios.Requests;
using ClinicSyncServer.Infrastructure.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace ClinicSyncServer.Infrastructure;

public static class BootstrapAdminCli
{
    public static async Task<int> EjecutarAsync(IConfiguration configuration)
    {
        Console.WriteLine("ClinicSync - Bootstrap del administrador inicial");
        Console.WriteLine("Este proceso usa la base de datos configurada y no inicia el servidor HTTP.");
        Console.WriteLine();

        var opciones = configuration.GetSection("ConnectionStrings").Get<OpcionesConexion>()
            ?? new OpcionesConexion();
        var factory = new SqlConnectionFactory(Options.Create(opciones));
        IPasswordHasher hasher = new Argon2PasswordHasher();

        try
        {
            var datos = LeerDatosAdministrador();
            var (tokenHash, passwordHash) = GenerarHashes(hasher, datos.Password);
            var bootstrap = new BootstrapAdminRepository(factory);
            var resultado = await bootstrap.CrearAdministradorAsync(
                datos.Solicitud,
                tokenHash,
                passwordHash);

            Console.WriteLine();
            Console.WriteLine($"Administrador creado correctamente. IdUsuario: {resultado.IdUsuario}.");
            Console.WriteLine("El usuario puede iniciar sesión inmediatamente con la contraseña proporcionada.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine();
            Console.Error.WriteLine($"No se pudo completar el bootstrap: {ex.Message}");
            Console.Error.WriteLine("Verifique la cadena de conexión y que los procedimientos de la base de datos estén desplegados.");
            return 1;
        }
    }

    private static DatosAdministrador LeerDatosAdministrador()
    {
        Console.WriteLine("Datos del administrador:");
        var identidad = LeerNoVacio("Identidad (formato 0000-0000-00000): ");
        var nombres = LeerNoVacio("Nombres: ");
        var apellidos = LeerNoVacio("Apellidos: ");
        var fechaNacimiento = LeerFecha("Fecha de nacimiento (yyyy-MM-dd): ");
        var genero = LeerGenero();
        var telefono = LeerNoVacio("Teléfono: ");
        var nombreUsuario = LeerNoVacio("Nombre de usuario: ");
        var correoLogin = LeerNoVacio("Correo de acceso: ");
        var correoContacto = LeerOpcional("Correo de contacto (Enter para usar el de acceso): ");
        var password = LeerPassword("Contraseña (mínimo 8 caracteres): ");
        var confirmacion = LeerPassword("Confirmar contraseña: ");

        if (password.Length < 8)
            throw new InvalidOperationException("La contraseña debe tener al menos 8 caracteres.");

        if (!string.Equals(password, confirmacion, StringComparison.Ordinal))
            throw new InvalidOperationException("Las contraseñas no coinciden.");

        return new DatosAdministrador(
            nombreUsuario,
            correoLogin,
            new CrearUsuarioRequest(
                identidad,
                nombres,
                apellidos,
                fechaNacimiento,
                genero,
                telefono,
                0,
                nombreUsuario,
                correoLogin,
                string.IsNullOrWhiteSpace(correoContacto) ? correoLogin : correoContacto),
            password);
    }

    private static (byte[] TokenHash, string PasswordHash) GenerarHashes(
        IPasswordHasher hasher,
        string password)
    {
        var tokenHash = SHA256.HashData(RandomNumberGenerator.GetBytes(32));

        // El token se guarda mediante usp_Usuarios_Crear y se consume al establecer la clave.
        return (tokenHash, hasher.Hash(password));
    }

    private static string LeerNoVacio(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            var valor = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(valor))
                return valor;
            Console.WriteLine("El valor es obligatorio.");
        }
    }

    private static string LeerOpcional(string mensaje)
    {
        Console.Write(mensaje);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    private static DateOnly LeerFecha(string mensaje)
    {
        while (true)
        {
            var valor = LeerNoVacio(mensaje);
            if (DateOnly.TryParseExact(valor, "yyyy-MM-dd", out var fecha))
                return fecha;
            Console.WriteLine("Use el formato yyyy-MM-dd.");
        }
    }

    private static char LeerGenero()
    {
        while (true)
        {
            var valor = LeerNoVacio("Género (M/F): ").ToUpperInvariant();
            if (valor is "M" or "F")
                return valor[0];
            Console.WriteLine("El género debe ser M o F.");
        }
    }

    private static string LeerPassword(string mensaje)
    {
        Console.Write(mensaje);
        var caracteres = new StringBuilder();
        ConsoleKeyInfo tecla;
        do
        {
            tecla = Console.ReadKey(intercept: true);
            if (tecla.Key == ConsoleKey.Backspace && caracteres.Length > 0)
                caracteres.Length--;
            else if (!char.IsControl(tecla.KeyChar))
                caracteres.Append(tecla.KeyChar);
        }
        while (tecla.Key != ConsoleKey.Enter);

        Console.WriteLine();
        return caracteres.ToString();
    }

    private sealed record DatosAdministrador(
        string NombreUsuario,
        string CorreoLogin,
        CrearUsuarioRequest Solicitud,
        string Password);
}
