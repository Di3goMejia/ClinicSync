
using System;
using System.Globalization;

namespace ClinicSyncDesktop.Validations;

public record EntradaVisita(
    int IdEmpleado,
    string Doctor,
    string TextoFecha,
    string Motivo,
    string? Notas = null);

public class ValidadorVisita :
    IValidador<EntradaVisita, ResultadoValidacion>
{
    public ResultadoValidacion Validar(EntradaVisita entrada)
    {
        var resultado = new ResultadoValidacion();

        if (entrada.IdEmpleado <= 0)
        {
            resultado.RegistrarError(
                nameof(entrada.IdEmpleado),
                "No se pudo identificar al doctor responsable.");
        }

        resultado.Campo<string?>(
                nameof(entrada.Doctor), entrada.Doctor)
            .Requerido("El doctor es obligatorio.");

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
                nameof(entrada.Motivo), entrada.Motivo)
            .Requerido("El motivo de la visita es obligatorio.")
            .LongitudMaxima(
                255,
                "El motivo de la visita no puede superar los 255 caracteres.");

        resultado.Campo<string?>(
                nameof(entrada.Notas), entrada.Notas)
            .LongitudMaxima(
                500,
                "Las notas de la visita no pueden superar los 500 caracteres.");

        return resultado;
    }
}
