
using System.Text.RegularExpressions;

namespace ClinicSyncDesktop.Validations;

/// <summary>
/// 
/// </summary>
/// <seealso cref="System.IEquatable&lt;ClinicSyncDesktop.Validations.EntradaTratamiento&gt;" />
public record EntradaTratamiento(
    string Nombre,
    string TextoPrecio,
    string? Descripcion);

/// <summary>
/// 
/// </summary>
/// <seealso cref="ClinicSyncDesktop.Validations.ResultadoValidacion" />
public class ResultadoValidacionTratamiento : ResultadoValidacion
{
    /// <summary>
    /// Gets or sets the precio normalizado.
    /// </summary>
    /// <value>
    /// The precio normalizado.
    /// </value>
    public decimal PrecioNormalizado { get; set; }
    /// <summary>
    /// Gets or sets the nombre normalizado.
    /// </summary>
    /// <value>
    /// The nombre normalizado.
    /// </value>
    public string NombreNormalizado { get; set; } = string.Empty;
}

/// <summary>
/// 
/// </summary>
/// <seealso cref="ClinicSyncDesktop.Validations.IValidador&lt;ClinicSyncDesktop.Validations.EntradaTratamiento, ClinicSyncDesktop.Validations.ResultadoValidacionTratamiento&gt;" />
public class ValidadorTratamiento :
    IValidador<EntradaTratamiento, ResultadoValidacionTratamiento>
{
    /// <summary>
    /// Validars the specified entrada.
    /// </summary>
    /// <param name="entrada">The entrada.</param>
    /// <returns></returns>
    public ResultadoValidacionTratamiento Validar(
        EntradaTratamiento entrada)
    {
        var resultado = new ResultadoValidacionTratamiento();

        string nombreNormalizado = Regex.Replace(
            entrada.Nombre?.Trim() ?? string.Empty,
            @"\s+",
            " ");

        resultado.NombreNormalizado = nombreNormalizado;

        resultado.Campo<string?>(
                nameof(entrada.Nombre),
                nombreNormalizado)
            .Requerido("El nombre es obligatorio.")
            .LongitudMaxima(
                100,
                "El nombre no puede superar los 100 caracteres.")
            .NombreTratamientoValido(
                "Ingresa un nombre válido para el tratamiento.");

        if (!string.IsNullOrWhiteSpace(nombreNormalizado))
        {
            if (nombreNormalizado.Length < 2)
            {
                resultado.RegistrarError(
                    nameof(entrada.Nombre),
                    "El nombre debe tener al menos 2 caracteres.");
            }
            else if (Regex.IsMatch(
                nombreNormalizado,
                @"(\p{L})\1{2,}",
                RegexOptions.IgnoreCase))
            {
                resultado.RegistrarError(
                    nameof(entrada.Nombre),
                    "No se permiten tres o más letras iguales consecutivas en el nombre.");
            }
        }

        resultado.Campo<string?>(
                nameof(entrada.TextoPrecio),
                entrada.TextoPrecio)
            .Requerido("El precio es obligatorio")
            .DecimalValido(
                out decimal precio,
                "Ingresa un precio válido (ej. 350.00).");

        if (resultado.Errores.All(
            e => e.Campo != nameof(entrada.TextoPrecio)))
        {
            resultado.Campo(
                    nameof(entrada.TextoPrecio),
                    precio)
                .ValorPositivo("El precio debe ser mayor a cero.")
                .ValorMaximo(
                    99_999_999.99m,
                    "El precio supera el limite permitido.")
                .MaximoDecimales(
                    2,
                    "El precio solo puede tener dos decimales.");
        }

        resultado.Campo(
                nameof(entrada.Descripcion),
                entrada.Descripcion)
            .LongitudMaxima(
                200,
                "La descripción no puede superar los 200 caracteres.");

        if (resultado.EsValido)
            resultado.PrecioNormalizado = precio;

        return resultado;
    }
}
