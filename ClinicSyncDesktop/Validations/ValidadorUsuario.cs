using System.IO;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Media.Imaging;

namespace ClinicSyncDesktop.Validations;

public record EntradaUsuario(
    string Identidad, string Nombres, string Apellidos, string Telefono,
    string TextoFechaNacimiento, object? Genero, object? Rol,
    string NombreUsuario, string Correo);

public class ValidadorUsuario : IValidador<EntradaUsuario, ResultadoValidacion>
{
    private const string PatronNombre = @"^[\p{L}]+(?: [\p{L}]+)*$";
    private const string PatronNombreUsuario = @"^[\p{L}0-9_.\-]+$";
    private const string PatronTelefono =
    @"^[23789]\d{7}$|^[23789]\d{3}-\d{4}$";

    public const int AnioNacimientoMinimo = 1900;
    public const int EdadMinima = 18;
    public const long TamanoMaximoImagenBytes = 5 * 1024 * 1024;
    public const int DimensionMinimaImagen = 200;
    public const int DimensionMaximaImagen = 2000;

    public ResultadoValidacion Validar(EntradaUsuario entrada)
    {
        var resultado = new ResultadoValidacion();
        ValidarDatosPersonales(entrada, resultado);
        ValidarCredenciales(entrada, resultado);
        return resultado;
    }

    public ResultadoValidacion ValidarDatosPersonales(EntradaUsuario entrada)
    {
        var resultado = new ResultadoValidacion();
        ValidarDatosPersonales(entrada, resultado);
        return resultado;
    }

    public ResultadoValidacion ValidarCredenciales(EntradaUsuario entrada)
    {
        var resultado = new ResultadoValidacion();
        ValidarCredenciales(entrada, resultado);
        return resultado;
    }

    public static string NormalizarIdentidad(string? identidad) =>
        ReglasExtensiones.NormalizarIdentidad(identidad);

    public static string NormalizarTexto(string? texto) =>
        string.IsNullOrWhiteSpace(texto)
            ? string.Empty
            : Regex.Replace(texto.Trim(), @"\s+", " ");

    public static bool TryParseFechaNacimiento(string? texto, out DateTime fecha) =>
        DateTime.TryParseExact(texto?.Trim(), "yyyy/MM/dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out fecha);

    public static string NormalizarTelefono(string? telefono)
        => ReglasExtensiones.NormalizarTelefono(telefono);

    public static string? ValidarImagenArchivo(string rutaArchivo)
    {
        if (string.IsNullOrWhiteSpace(rutaArchivo) || !File.Exists(rutaArchivo))
            return "No se encontró la imagen seleccionada.";

        var extension = Path.GetExtension(rutaArchivo).ToLowerInvariant();
        if (extension is not (".jpg" or ".jpeg" or ".png"))
            return "Solo se permiten imágenes JPG, JPEG o PNG.";

        var info = new FileInfo(rutaArchivo);
        if (info.Length == 0)
            return "La imagen seleccionada está vacía.";

        if (info.Length > TamanoMaximoImagenBytes)
            return "La imagen no puede superar los 5 MB.";

        try
        {
            using var flujo = File.OpenRead(rutaArchivo);
            var decodificador = BitmapDecoder.Create(
                flujo,
                BitmapCreateOptions.DelayCreation,
                BitmapCacheOption.None);

            var frame = decodificador.Frames.FirstOrDefault();
            if (frame is null)
                return "No fue posible leer las dimensiones de la imagen.";

            if (frame.PixelWidth < DimensionMinimaImagen ||
                frame.PixelHeight < DimensionMinimaImagen ||
                frame.PixelWidth > DimensionMaximaImagen ||
                frame.PixelHeight > DimensionMaximaImagen)
            {
                return $"La imagen debe medir entre {DimensionMinimaImagen}x{DimensionMinimaImagen} y {DimensionMaximaImagen}x{DimensionMaximaImagen} píxeles.";
            }
        }
        catch
        {
            return "El archivo seleccionado no es una imagen válida.";
        }

        return null;
    }

    private static void ValidarDatosPersonales(EntradaUsuario entrada, ResultadoValidacion resultado)
    {
        ValidarIdentidad(entrada.Identidad, resultado);
        ValidarNombre(nameof(entrada.Nombres), entrada.Nombres, "Ingresa los nombres.", "Los nombres deben tener entre 2 y 50 caracteres alfabéticos.", resultado);
        ValidarNombre(nameof(entrada.Apellidos), entrada.Apellidos, "Ingresa los apellidos.", "Los apellidos deben tener entre 2 y 50 caracteres alfabéticos.", resultado);

        if (string.IsNullOrWhiteSpace(entrada.TextoFechaNacimiento))
            resultado.RegistrarError(nameof(entrada.TextoFechaNacimiento), "Ingresa la fecha de nacimiento (YYYY/MM/DD).");
        else if (!TryParseFechaNacimiento(entrada.TextoFechaNacimiento, out var fecha))
            resultado.RegistrarError(nameof(entrada.TextoFechaNacimiento), "Ingresa una fecha válida con formato YYYY/MM/DD.");
        else
            ValidarFecha(fecha, resultado);

        if (entrada.Genero is null)
            resultado.RegistrarError(nameof(entrada.Genero), "Selecciona el género.");

        ValidarTelefono(entrada.Telefono, resultado);

        if (entrada.Rol is null)
            resultado.RegistrarError(nameof(entrada.Rol), "Selecciona un rol.");
    }

    private static void ValidarIdentidad(string? identidad, ResultadoValidacion resultado)
    {
        resultado.Campo<string?>(nameof(EntradaUsuario.Identidad), identidad)
            .Requerido("Ingresa la identidad.")
            .IdentidadHondurena("Ingresa una identidad válida de 13 dígitos (solo dígitos, espacios o guiones).");
    }

    private static void ValidarNombre(
        string campo,
        string? valor,
        string mensajeRequerido,
        string mensajeInvalido,
        ResultadoValidacion resultado)
    {
        var normalizado = NormalizarTexto(valor);
        resultado.Campo<string?>(campo, normalizado).Requerido(mensajeRequerido);

        if (string.IsNullOrWhiteSpace(normalizado))
            return;

        if (normalizado.Length < 2 ||
            normalizado.Length > 50 ||
            !Regex.IsMatch(normalizado, PatronNombre))
        {
            resultado.RegistrarError(campo, mensajeInvalido);
        }
        else if (Regex.IsMatch(
            normalizado,
            @"(\p{L})\1{2,}",
            RegexOptions.IgnoreCase))
        {
            resultado.RegistrarError(
                campo,
                "No se permiten tres o más letras iguales consecutivas en el nombre.");
        }
    }
    private static void ValidarTelefono(string? telefono,ResultadoValidacion resultado)
    {
        resultado.Campo<string?>(nameof(EntradaUsuario.Telefono), telefono)
            .Requerido("Ingresa el teléfono.");

        if (string.IsNullOrWhiteSpace(telefono))
            return;

        if (!Regex.IsMatch(telefono.Trim(), PatronTelefono))
        {
            resultado.RegistrarError(
                nameof(EntradaUsuario.Telefono),
                "Ingresa un teléfono hondureño válido de 8 dígitos.");
        }
    }

    private static void ValidarFecha(DateTime fecha,ResultadoValidacion resultado)
    {
        var fechaSolo = fecha.Date;
        var hoy = DateTime.Today;

        if (fechaSolo.Year < AnioNacimientoMinimo)
        {
            resultado.RegistrarError(
                nameof(EntradaUsuario.TextoFechaNacimiento),
                $"La fecha de nacimiento no puede ser anterior al año {AnioNacimientoMinimo}.");
            return;
        }

        if (fechaSolo > hoy)
        {
            resultado.RegistrarError(
                nameof(EntradaUsuario.TextoFechaNacimiento),
                "La fecha de nacimiento no puede ser futura.");
            return;
        }

        if (fechaSolo > hoy.AddYears(-EdadMinima))
        {
            resultado.RegistrarError(
                nameof(EntradaUsuario.TextoFechaNacimiento),
                $"El usuario debe tener al menos {EdadMinima} años.");
        }
    }


    private static void ValidarCredenciales(EntradaUsuario entrada, ResultadoValidacion resultado)
    {
        var usuario = entrada.NombreUsuario?.Trim() ?? string.Empty;
        resultado.Campo<string?>(nameof(entrada.NombreUsuario), usuario)
            .Requerido("Indica un nombre de usuario.");

        if (!string.IsNullOrWhiteSpace(usuario))
        {
            if (usuario.Length < 2 || usuario.Length > 64 || !Regex.IsMatch(usuario, PatronNombreUsuario))
            {
                resultado.RegistrarError(
                    nameof(entrada.NombreUsuario),
                    "El nombre de usuario debe tener entre 2 y 64 caracteres y solo puede contener letras, números, '_', '.' o '-'.");
            }
            else if (usuario.All(char.IsDigit))
            {
                resultado.RegistrarError(
                    nameof(entrada.NombreUsuario),
                    "El nombre de usuario no puede componerse solo de números.");
            }
        }

        resultado.Campo<string?>(nameof(entrada.Correo), entrada.Correo)
            .Requerido("Indica un correo válido.")
            .CorreoValido("Indica un correo válido.");
    }
}
