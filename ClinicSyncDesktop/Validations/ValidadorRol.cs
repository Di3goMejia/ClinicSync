using System.Text.RegularExpressions;

namespace ClinicSyncDesktop.Validations;

/// <summary>
/// 
/// </summary>
/// <seealso cref="System.IEquatable&lt;ClinicSyncDesktop.Validations.EntradaRol&gt;" />
public record EntradaRol(string Nombre, string? Descripcion);

/// <summary>
/// 
/// </summary>
/// <seealso cref="ClinicSyncDesktop.Validations.IValidador&lt;ClinicSyncDesktop.Validations.EntradaRol, ClinicSyncDesktop.Validations.ResultadoValidacion&gt;" />
public class ValidadorRol : IValidador<EntradaRol, ResultadoValidacion>
{
    /// <summary>
    /// The patron nombre rol
    /// </summary>
    private const string PatronNombreRol = @"^[\p{L}0-9()\- ]+$";

    /// <summary>
    /// Validars the specified entrada.
    /// </summary>
    /// <param name="entrada">The entrada.</param>
    /// <returns></returns>
    public ResultadoValidacion Validar(EntradaRol entrada)
    {
        var resultado = new ResultadoValidacion();

        var nombre = entrada.Nombre?.Trim() ?? string.Empty;
        resultado.Campo<string?>(nameof(entrada.Nombre), nombre)
            .Requerido("El nombre del rol es obligatorio.")
            .LongitudMinima(2, "El nombre del rol debe tener entre 2 y 50 caracteres.")
            .LongitudMaxima(50, "El nombre del rol debe tener entre 2 y 50 caracteres.");

        if (nombre.Length is >= 2 and <= 50)
        {
            if (!Regex.IsMatch(nombre, PatronNombreRol))
            {
                resultado.RegistrarError(
                    nameof(entrada.Nombre),
                    "El nombre del rol solo puede contener letras, números, guiones, paréntesis y espacios.");
            }
            else if (nombre.All(c => char.IsDigit(c) || char.IsWhiteSpace(c)))
            {
                resultado.RegistrarError(
                    nameof(entrada.Nombre),
                    "El nombre del rol no puede componerse solo de números.");
            }
        }

        resultado.Campo<string?>(nameof(entrada.Descripcion), entrada.Descripcion)
            .LongitudMaxima(200, "La descripción no puede superar los 200 caracteres.");

        return resultado;
    }

    /// <summary>
    /// Eses the administrador.
    /// </summary>
    /// <param name="rol">The rol.</param>
    /// <returns></returns>
    public static bool EsAdministrador(string? rol)
    {
        return string.Equals(
            rol?.Trim(),
            "ADMINISTRADOR",
            StringComparison.OrdinalIgnoreCase);
    }
}
