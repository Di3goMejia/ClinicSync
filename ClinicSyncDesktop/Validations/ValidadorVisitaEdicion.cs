
using System;
using System.Globalization;

namespace ClinicSyncDesktop.Validations;

/// <summary>
/// 
/// </summary>
/// <seealso cref="System.IEquatable&lt;ClinicSyncDesktop.Validations.EntradaVisitaEdicion&gt;" />
public record EntradaVisitaEdicion(
    string TextoFecha,
    string Motivo,
    string? Notas = null);

/// <summary>
/// 
/// </summary>
/// <seealso cref="ClinicSyncDesktop.Validations.IValidador&lt;ClinicSyncDesktop.Validations.EntradaVisitaEdicion, ClinicSyncDesktop.Validations.ResultadoValidacion&gt;" />
public sealed class ValidadorVisitaEdicion :
    IValidador<EntradaVisitaEdicion, ResultadoValidacion>
{
    /// <summary>
    /// Validars the specified entrada.
    /// </summary>
    /// <param name="entrada">The entrada.</param>
    /// <returns></returns>
    public ResultadoValidacion Validar(EntradaVisitaEdicion entrada)
    {
        var resultado = new ResultadoValidacion();

        resultado.Campo<string?>(
                nameof(entrada.Motivo), entrada.Motivo)
            .Requerido("El motivo de la visita es obligatorio.")
            .LongitudMaxima(
                255,
                "El motivo de la visita no puede superar los 255 caracteres.");

        if (string.IsNullOrWhiteSpace(entrada.TextoFecha))
        {
            resultado.RegistrarError(
                nameof(entrada.TextoFecha),
                "La fecha de la visita es obligatoria.");
        }
        else if (!DateTime.TryParseExact(
            entrada.TextoFecha.Trim(),
            "yyyy/MM/dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime fecha))
        {
            resultado.RegistrarError(
                nameof(entrada.TextoFecha),
                "Ingresa una fecha válida (YYYY/MM/DD).");
        }
        else if (fecha.Date > DateTime.Today)
        {
            resultado.RegistrarError(
                nameof(entrada.TextoFecha),
                "La fecha de la visita no puede ser posterior a hoy.");
        }

        resultado.Campo<string?>(
                nameof(entrada.Notas), entrada.Notas)
            .LongitudMaxima(
                500,
                "Las notas de la visita no pueden superar los 500 caracteres.");

        return resultado;
    }
}
