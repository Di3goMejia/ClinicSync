using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace ClinicSyncDesktop.Validations;

public record EntradaPaciente(
    string Identidad,
    string Nombres,
    string Apellidos,
    string TextoFechaNacimiento,
    string? Sexo,
    string Telefono);

public sealed class ResultadoValidacionPaciente : ResultadoValidacion
{
    public string IdentidadNormalizada { get; set; } = string.Empty;
    public string NombresNormalizados { get; set; } = string.Empty;
    public string ApellidosNormalizados { get; set; } = string.Empty;
    public string TelefonoNormalizado { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }
}

public sealed class ValidadorPaciente : IValidador<EntradaPaciente, ResultadoValidacionPaciente>
{
    private const string PatronNombre = @"^[\p{L}]+(?:[ '\-][\p{L}]+)*$";
    private const string PatronIdentidad = @"^([0-9]{13}|[0-9]{4}-[0-9]{4}-[0-9]{5})$";
    private const string PatronTelefono = @"^([23789][0-9]{7}|[23789][0-9]{3}-[0-9]{4})$";

    private static readonly int[] MunicipiosPorDepartamento =
    {
        0, 8, 10, 21, 23, 12, 16, 19, 28, 6, 17,
        4, 19, 28, 16, 23, 28, 9, 11
    };

    private static bool EsIdentidadHondurenaValida(string digitos)
    {
        if (!Regex.IsMatch(digitos, @"^[0-9]{13}$"))
            return false;

        int departamento = int.Parse(digitos.Substring(0, 2));
        int municipio = int.Parse(digitos.Substring(2, 2));
        int anio = int.Parse(digitos.Substring(4, 4));

        return departamento >= 1 && departamento <= 18 &&
               municipio >= 1 && municipio <= MunicipiosPorDepartamento[departamento] &&
               anio >= 1900 && anio <= DateTime.Today.Year;
    }

    public ResultadoValidacionPaciente Validar(EntradaPaciente entrada)
    {
        var resultado = new ResultadoValidacionPaciente
        {
            IdentidadNormalizada = ReglasExtensiones.NormalizarIdentidad(entrada.Identidad),
            NombresNormalizados = NormalizarTexto(entrada.Nombres),
            ApellidosNormalizados = NormalizarTexto(entrada.Apellidos),
            TelefonoNormalizado = ReglasExtensiones.NormalizarTelefono(entrada.Telefono)
        };

        resultado.Campo<string?>(nameof(entrada.Identidad), entrada.Identidad)
            .Requerido("Ingresa una identidad.");
        if (!string.IsNullOrWhiteSpace(entrada.Identidad) &&
            (!Regex.IsMatch(entrada.Identidad.Trim(), PatronIdentidad) ||
             !ReglasExtensiones.EsIdentidadHondurenaValida(resultado.IdentidadNormalizada)))
            resultado.RegistrarError(nameof(entrada.Identidad),
                "Ingresa una identidad hondureña válida (departamento, municipio y año).");

        ValidarNombre(resultado, nameof(entrada.Nombres), resultado.NombresNormalizados,
            "Ingresa los nombres del paciente.", "Ingresa nombres válidos.");
        ValidarNombre(resultado, nameof(entrada.Apellidos), resultado.ApellidosNormalizados,
            "Ingresa los apellidos del paciente.", "Ingresa apellidos válidos.");

        resultado.Campo<string?>(nameof(entrada.TextoFechaNacimiento), entrada.TextoFechaNacimiento)
            .Requerido("Ingresa una fecha de nacimiento.");
        if (!DateTime.TryParseExact(entrada.TextoFechaNacimiento.Trim(), "yyyy/MM/dd",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha))
            resultado.RegistrarError(nameof(entrada.TextoFechaNacimiento), "Ingresa una fecha válida (YYYY/MM/DD).");
        else
        {
            resultado.FechaNacimiento = fecha.Date;

            if (fecha.Year < 1900)
            {
                resultado.RegistrarError(
                    nameof(entrada.TextoFechaNacimiento),
                    "Ingresa una fecha de nacimiento válida.");
            }
            else if (fecha.Date > DateTime.Today.AddYears(-1))
            {
                resultado.RegistrarError(
                    nameof(entrada.TextoFechaNacimiento),
                    "El paciente debe tener al menos 1 año de edad.");
            }
        }

        if (entrada.Sexo is not ("F" or "M"))
            resultado.RegistrarError(nameof(entrada.Sexo), "Selecciona una opción de sexo.");

        resultado.Campo<string?>(nameof(entrada.Telefono), entrada.Telefono)
            .Requerido("Ingresa un teléfono.");
        if (!string.IsNullOrWhiteSpace(entrada.Telefono) &&
            !Regex.IsMatch(entrada.Telefono.Trim(), PatronTelefono))
        {
            resultado.RegistrarError(
                nameof(entrada.Telefono),
                "Ingresa un teléfono hondureño válido de 8 dígitos.");
        }

        return resultado;
    }

    private static void ValidarNombre(ResultadoValidacion resultado, string campo,
        string valor, string requerido, string invalido)
    {
        resultado.Campo<string?>(campo, valor).Requerido(requerido);
        if (string.IsNullOrWhiteSpace(valor))
            return;

        if (valor.Count(char.IsLetter) < 2)
        {
            resultado.RegistrarError(campo,
                campo == nameof(EntradaPaciente.Nombres)
                    ? "Los nombres deben contener al menos 2 letras."
                    : "Los apellidos deben contener al menos 2 letras.");
            return;
        }

        if (valor.Length > 50 || !Regex.IsMatch(valor, PatronNombre))
        {
            resultado.RegistrarError(campo, invalido);
            return;
        }

        if (TieneLetrasRepetidas(valor) ||
            Regex.IsMatch(valor, @"(\p{L})\1{2,}", RegexOptions.IgnoreCase))
        {
            resultado.RegistrarError(
                campo,
                "No se permiten tres o más letras iguales consecutivas en el nombre o apellido.");
        }
    }

    private static bool TieneLetrasRepetidas(string valor)
    {
        string texto = Regex.Replace(
            valor.Normalize(NormalizationForm.FormD),
            @"\p{Mn}", string.Empty).ToUpperInvariant();

        string soloLetras = Regex.Replace(texto, @"[ '\-]", string.Empty);

        if (soloLetras.Length >= 2 &&
            soloLetras.All(c => c == soloLetras[0]))
            return true;

        return Regex.Split(texto, @"[ '\-]+")
            .Any(palabra => palabra.Length >= 3 &&
                           palabra.All(c => c == palabra[0]));
    }

    private static string NormalizarTexto(string valor) =>
        Regex.Replace(valor.Trim(), @"\s+", " ");
}