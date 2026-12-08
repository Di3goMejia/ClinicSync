
using System;
using System.Globalization;

namespace ClinicSyncDesktop.Validations;

/// <summary>
/// 
/// </summary>
/// <seealso cref="System.IEquatable&lt;ClinicSyncDesktop.Validations.EntradaCita&gt;" />
public record EntradaCita(
    object? Paciente,
    string Titulo,
    DateTime? FechaInicio,
    DateTime? FechaFin,
    bool TodoElDia,
    string? HoraInicio,
    string? HoraFin);

/// <summary>
/// 
/// </summary>
/// <seealso cref="ClinicSyncDesktop.Validations.ResultadoValidacion" />
public sealed class ResultadoValidacionCita : ResultadoValidacion
{
    /// <summary>
    /// Gets or sets the inicio.
    /// </summary>
    /// <value>
    /// The inicio.
    /// </value>
    public DateTime Inicio { get; set; }
    /// <summary>
    /// Gets or sets the fin.
    /// </summary>
    /// <value>
    /// The fin.
    /// </value>
    public DateTime Fin { get; set; }
}

/// <summary>
/// 
/// </summary>
/// <seealso cref="ClinicSyncDesktop.Validations.IValidador&lt;ClinicSyncDesktop.Validations.EntradaCita, ClinicSyncDesktop.Validations.ResultadoValidacionCita&gt;" />
public sealed class ValidadorCita :
    IValidador<EntradaCita, ResultadoValidacionCita>
{
    /// <summary>
    /// Validars the specified entrada.
    /// </summary>
    /// <param name="entrada">The entrada.</param>
    /// <returns></returns>
    public ResultadoValidacionCita Validar(EntradaCita entrada)
    {
        var resultado = new ResultadoValidacionCita();

        if (entrada.Paciente is null)
        {
            resultado.RegistrarError(
                nameof(entrada.Paciente),
                "Debe seleccionar un paciente activo.");
        }

        string titulo = entrada.Titulo?.Trim() ?? string.Empty;

        resultado.Campo<string?>(
                nameof(entrada.Titulo), titulo)
            .Requerido("El título de la cita es obligatorio.")
            .LongitudMaxima(
                100,
                "El título de la cita no puede superar los 100 caracteres.");

        if (entrada.FechaInicio is null)
        {
            resultado.RegistrarError(
                nameof(entrada.FechaInicio),
                "La fecha inicial es obligatoria.");
        }
        else if (entrada.FechaInicio.Value.Date < DateTime.Today)
        {
            resultado.RegistrarError(
                nameof(entrada.FechaInicio),
                "La fecha inicial no puede ser anterior a hoy.");
        }

        if (entrada.FechaFin is null)
        {
            resultado.RegistrarError(
                nameof(entrada.FechaFin),
                "La fecha final es obligatoria.");
        }

        if (entrada.FechaInicio is not DateTime fechaInicio ||
            entrada.FechaFin is not DateTime fechaFin)
        {
            return resultado;
        }

        resultado.Inicio = fechaInicio.Date;
        resultado.Fin = fechaFin.Date;

        if (fechaFin.Date < fechaInicio.Date)
        {
            resultado.RegistrarError(
                nameof(entrada.FechaFin),
                "La fecha final no puede ser anterior a la fecha inicial.");

            return resultado;
        }

        if (entrada.TodoElDia)
            return resultado;

        if (!TimeSpan.TryParseExact(
            entrada.HoraInicio,
            @"hh\:mm",
            CultureInfo.InvariantCulture,
            out TimeSpan horaInicio))
        {
            resultado.RegistrarError(
                nameof(entrada.HoraInicio),
                "La hora de inicio es obligatoria y debe ser válida.");
        }
        else
        {
            if (horaInicio.Ticks % TimeSpan.FromMinutes(30).Ticks != 0)
            {
                resultado.RegistrarError(
                    nameof(entrada.HoraInicio),
                    "La hora de inicio debe estar en intervalos de 30 minutos.");
            }

            resultado.Inicio = resultado.Inicio.Add(horaInicio);
        }

        if (!TimeSpan.TryParseExact(
            entrada.HoraFin,
            @"hh\:mm",
            CultureInfo.InvariantCulture,
            out TimeSpan horaFin))
        {
            resultado.RegistrarError(
                nameof(entrada.HoraFin),
                "La hora de finalización es obligatoria y debe ser válida.");
        }
        else
        {
            if (horaFin.Ticks % TimeSpan.FromMinutes(30).Ticks != 0)
            {
                resultado.RegistrarError(
                    nameof(entrada.HoraFin),
                    "La hora de finalización debe estar en intervalos de 30 minutos.");
            }

            resultado.Fin = resultado.Fin.Add(horaFin);
        }

        if (resultado.Fin <= resultado.Inicio &&
            entrada.HoraInicio != null &&
            entrada.HoraFin != null)
        {
            resultado.RegistrarError(
                nameof(entrada.HoraFin),
                "La hora final debe ser posterior a la hora de inicio.");
        }

        return resultado;
    }
}