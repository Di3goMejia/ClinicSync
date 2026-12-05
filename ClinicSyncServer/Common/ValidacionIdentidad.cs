using System.Text.RegularExpressions;

namespace ClinicSyncServer.Common;

/// <summary>
/// Reglas comunes de normalización y validación de identidad hondureña (DNI).
/// </summary>
public static class ValidacionIdentidad
{
    // Municipios por departamento (01 a 18), según INE Honduras.
    private static readonly int[] MunicipiosPorDepartamento =
    [
        0, 8, 10, 21, 23, 12, 16, 19, 28, 6, 17,
        4, 19, 28, 16, 23, 28, 9, 11
    ];

    public static string Normalizar(string? identidad) =>
        string.IsNullOrWhiteSpace(identidad)
            ? string.Empty
            : Regex.Replace(identidad.Trim(), @"[ \-]", "");

    public static bool SonDigitosValidos(string? digitos)
    {
        if (string.IsNullOrWhiteSpace(digitos) ||
            digitos.Length != 13 ||
            !digitos.All(char.IsDigit) ||
            digitos.Distinct().Count() == 1)
        {
            return false;
        }

        int departamento = int.Parse(digitos[..2]);
        int municipio = int.Parse(digitos[2..4]);
        int anio = int.Parse(digitos[4..8]);
        int correlativo = int.Parse(digitos[8..13]);

        return departamento is >= 1 and <= 18
            && municipio >= 1 && municipio <= MunicipiosPorDepartamento[departamento]
            && anio >= 1900 && anio <= DateTime.Today.Year
            && correlativo >= 1;
    }

    public static bool EsValida(string? identidad, out string digitosNormalizados)
    {
        digitosNormalizados = string.Empty;
        if (string.IsNullOrWhiteSpace(identidad))
            return false;

        var valor = identidad.Trim();
        if (!Regex.IsMatch(valor, @"^[\d \-]+$"))
            return false;

        digitosNormalizados = Normalizar(valor);
        return SonDigitosValidos(digitosNormalizados);
    }
}
