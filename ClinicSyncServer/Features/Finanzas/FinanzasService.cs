using ClinicSyncServer.Features.Finanzas.Data;
using ClinicSyncServer.Features.Finanzas.Requests;
using ClinicSyncServer.Features.Finanzas.Responses;

namespace ClinicSyncServer.Features.Finanzas;

public sealed class FinanzasService(FinanzasRepository repositorio) : IFinanzasService
{
    public Task<IEnumerable<dynamic>> ObtenerTratamientosDisponiblesAsync(int idPaciente, DateTime fecha, CancellationToken ct = default)
        => repositorio.ObtenerTratamientosDisponiblesAsync(idPaciente, fecha, ct);

    public Task<IEnumerable<dynamic>> ListarMaterialesAsync(CancellationToken ct = default)
        => repositorio.ListarMaterialesAsync(ct);

    public Task<IEnumerable<dynamic>> ListarIngresosAsync(CancellationToken ct = default)
        => repositorio.ListarIngresosAsync(ct);

    public Task<int> CrearIngresoAsync(CrearIngresoRequest request, int idUsuario, CancellationToken ct = default)
        => repositorio.CrearIngresoAsync(request, idUsuario, ct);

    public Task<IEnumerable<TratamientoIngresoResponse>> ListarTratamientosCatalogoAsync(CancellationToken ct = default)
        => repositorio.ListarTratamientosCatalogoAsync(ct);

    public Task<IngresoDetalleResponse?> ObtenerIngresoAsync(int idIngreso, CancellationToken ct = default)
        => repositorio.ObtenerIngresoAsync(idIngreso, ct);

    public Task ActualizarIngresoAsync(int idIngreso, EditarIngresoRequest request, int idUsuario, CancellationToken ct = default)
        => repositorio.ActualizarIngresoAsync(idIngreso, request, idUsuario, ct);

    public async Task<ResumenResponse> ObtenerGraficoAsync(Periodo periodo, DateOnly? desde, DateOnly? hasta, CancellationToken ct = default)
    {
        var rango = RangoFinanciero.Resolver(periodo, desde, hasta, DateTime.UtcNow);
        var filas = (await repositorio.ObtenerResumenPorPeriodoAsync(rango.Desde, rango.Hasta!.Value, rango.Agrupacion, ct)).ToList();
        var inicio = rango.Desde ?? filas.Select(f => DateOnly.Parse(f.Etiqueta)).DefaultIfEmpty(rango.Hasta.Value).Min();
        var etiquetas = GenerarEtiquetas(inicio, rango.Hasta.Value, rango.Agrupacion);
        var indice = filas.ToDictionary(f => f.Etiqueta);
        var ingresos = filas.Sum(f => f.Ingresos);
        var egresos = filas.Sum(f => f.Egresos);

        return new ResumenResponse
        {
            TotalIngresos = ingresos,
            TotalEgresos = egresos,
            SaldoNeto = ingresos - egresos,
            Grafico = new GraficoResumenResponse
            {
                Periodo = periodo.ToString().ToLowerInvariant(),
                Agrupacion = rango.Agrupacion.ToString().ToLowerInvariant(),
                Desde = inicio.ToString("yyyy-MM-dd"),
                Hasta = rango.Hasta.Value.ToString("yyyy-MM-dd"),
                Etiquetas = etiquetas,
                Ingresos = [.. etiquetas.Select(e => indice.TryGetValue(e, out var f) ? f.Ingresos : 0m)],
                Egresos = [.. etiquetas.Select(e => indice.TryGetValue(e, out var f) ? f.Egresos : 0m)]
            }
        };
    }

    public Task<IEnumerable<MovimientoResumenResponse>> ObtenerResumenAsync(Periodo periodo, DateOnly? desde, DateOnly? hasta, CancellationToken ct = default)
    {
        var rango = RangoFinanciero.Resolver(periodo, desde, hasta, DateTime.UtcNow);
        return repositorio.ObtenerResumenMovimientoAsync(rango.Desde, rango.Hasta!.Value, ct);
    }

    private static List<string> GenerarEtiquetas(DateOnly desde, DateOnly hasta, Agrupacion agrupacion)
    {
        var lista = new List<string>();
        switch (agrupacion)
        {
            case Agrupacion.Hora:
                for (var h = 0; h < 24; h++) lista.Add($"{desde:yyyy-MM-dd}T{h:D2}");
                break;
            case Agrupacion.Dia:
                for (var d = desde; d <= hasta; d = d.AddDays(1)) lista.Add(d.ToString("yyyy-MM-dd"));
                break;
            case Agrupacion.Semana:
                var lunes = desde.AddDays(-(((int)desde.DayOfWeek + 6) % 7));
                for (var s = lunes; s <= hasta; s = s.AddDays(7)) lista.Add(s.ToString("yyyy-MM-dd"));
                break;
            case Agrupacion.Mes:
                for (var m = new DateOnly(desde.Year, desde.Month, 1); m <= hasta; m = m.AddMonths(1)) lista.Add(m.ToString("yyyy-MM"));
                break;
        }
        return lista;
    }
}
