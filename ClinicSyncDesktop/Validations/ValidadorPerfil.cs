
using System.Globalization;
using System.Text.RegularExpressions;

namespace ClinicSyncDesktop.Validations;

public record EntradaPerfil(
    string Identidad,
    string Nombres,
    string Apellidos,
    string TextoFechaNacimiento,
    string? Sexo,
    string Telefono,
    string CorreoContacto);

public sealed class ResultadoValidacionPerfil : ResultadoValidacion
{
    public string IdentidadNormalizada { get; set; } = string.Empty;
    public string NombresNormalizados { get; set; } = string.Empty;
    public string ApellidosNormalizados { get; set; } = string.Empty;
    public string TelefonoNormalizado { get; set; } = string.Empty;
    public string CorreoContactoNormalizado { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }
}

public sealed class ValidadorPerfil :
    IValidador<EntradaPerfil, ResultadoValidacionPerfil>
{
    private const string PatronNombre =
        @"^[\p{L}]+(?:[ '\-][\p{L}]+)*$";

    private const string PatronIdentidad =
        @"^(\d{13}|\d{4}-\d{4}-\d{5})$";

    private const string PatronTelefono =
        @"^[23789]\d{7}$|^[23789]\d{3}-\d{4}$";

    public ResultadoValidacionPerfil Validar(EntradaPerfil entrada)
    {
        var resultado = new ResultadoValidacionPerfil
        {
            IdentidadNormalizada =
                Regex.Replace(entrada.Identidad.Trim(), @"[ -]", ""),

            NombresNormalizados =
                NormalizarTexto(entrada.Nombres),

            ApellidosNormalizados =
                NormalizarTexto(entrada.Apellidos),

            TelefonoNormalizado =
                entrada.Telefono.Trim().Replace("-", ""),

            CorreoContactoNormalizado =
                entrada.CorreoContacto.Trim()
        };

        resultado.Campo<string?>(
                nameof(entrada.Identidad), entrada.Identidad)
            .Requerido("Ingresa una identidad.");

        if (!string.IsNullOrWhiteSpace(entrada.Identidad) &&
            !Regex.IsMatch(entrada.Identidad.Trim(), PatronIdentidad))
        {
            resultado.RegistrarError(
                nameof(entrada.Identidad),
                "Ingresa una identidad válida de 13 dígitos.");
        }

        ValidarNombre(
            resultado,
            nameof(entrada.Nombres),
            resultado.NombresNormalizados,
            "Ingresa tus nombres.",
            "Ingresa nombres válidos.");

        ValidarNombre(
            resultado,
            nameof(entrada.Apellidos),
            resultado.ApellidosNormalizados,
            "Ingresa tus apellidos.",
            "Ingresa apellidos válidos.");

        resultado.Campo<string?>(
                nameof(entrada.TextoFechaNacimiento),
                entrada.TextoFechaNacimiento)
            .Requerido("Ingresa una fecha de nacimiento.");

        if (!DateTime.TryParseExact(
            entrada.TextoFechaNacimiento.Trim(),
            "yyyy/MM/dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var fecha))
        {
            resultado.RegistrarError(
                nameof(entrada.TextoFechaNacimiento),
                "Ingresa una fecha válida.");
        }
        else
        {
            resultado.FechaNacimiento = fecha.Date;

            if (fecha.Year < 1900)
            {
                resultado.RegistrarError(
                    nameof(entrada.TextoFechaNacimiento),
                    "La fecha de nacimiento no puede ser anterior al año 1900.");
            }
            else if (fecha.Date > DateTime.Today.AddYears(-18))
            {
                resultado.RegistrarError(
                    nameof(entrada.TextoFechaNacimiento),
                    "Debes tener al menos 18 años.");
            }
        }

        if (entrada.Sexo is not ("F" or "M"))
        {
            resultado.RegistrarError(
                nameof(entrada.Sexo),
                "Selecciona una opción de sexo.");
        }

        // TELÉFONO
        resultado.Campo<string?>(
                nameof(entrada.Telefono), entrada.Telefono)
            .Requerido("Ingresa un teléfono.");

        if (!string.IsNullOrWhiteSpace(entrada.Telefono) &&
            !Regex.IsMatch(entrada.Telefono.Trim(), PatronTelefono))
        {
            resultado.RegistrarError(
                nameof(entrada.Telefono),
                "Ingresa un teléfono hondureño válido de 8 dígitos.");
        }

        // CORREO DE CONTACTO
        resultado.Campo<string?>(
                nameof(entrada.CorreoContacto),
                entrada.CorreoContacto)
            .Requerido("Ingresa un correo electrónico.")
            .LongitudMaxima(
                320,
                "El correo electrónico no puede superar los 320 caracteres.")
            .CorreoValido("Ingresa un correo electrónico válido.");

        return resultado;
    }

    private static void ValidarNombre(
        ResultadoValidacion resultado,
        string campo,
        string valor,
        string requerido,
        string invalido)
    {
        resultado.Campo<string?>(campo, valor)
            .Requerido(requerido);

        if (string.IsNullOrWhiteSpace(valor))
            return;

        if (valor.Length < 2 ||
            valor.Length > 50 ||
            !Regex.IsMatch(valor, PatronNombre))
        {
            resultado.RegistrarError(campo, invalido);
            return;
        }

        if (Regex.IsMatch(
            valor,
            @"(\p{L})\1{2,}",
            RegexOptions.IgnoreCase))
        {
            resultado.RegistrarError(
                campo,
                "No se permiten tres o más letras iguales consecutivas en el nombre o apellido.");
        }
    }

    private static string NormalizarTexto(string valor) =>
        Regex.Replace(valor.Trim(), @"\s+", " ");
}
