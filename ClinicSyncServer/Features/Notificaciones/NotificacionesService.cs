using ClinicSyncServer.Features.Notificaciones.Data;
using ClinicSyncServer.Features.Notificaciones.Requests;
using ClinicSyncServer.Features.Notificaciones.Responses;

namespace ClinicSyncServer.Features.Notificaciones;

public sealed class NotificacionesService(NotificacionesRepository repositorio) : INotificacionesService
{
    public async Task<IEnumerable<NotificacionResponse>> ListarAsync(
        ListarNotificacionesRequest request,
        CancellationToken ct = default)
    {
        ValidarFiltros(request);

        if (request.Tipo is null || request.Tipo == "CITA")
            await repositorio.SincronizarCitasAsync(ct);

        return await repositorio.ListarAsync(request, ct);
    }

    public Task<int> MarcarLeidaAsync(long idNotificacion, CancellationToken ct = default)
    {
        ValidarId(idNotificacion);
        return repositorio.MarcarLeidaAsync(idNotificacion, ct);
    }

    public Task MarcarTodasLeidasAsync(CancellationToken ct = default)
        => repositorio.MarcarTodasLeidasAsync(ct);

    public Task<int> ArchivarAsync(long idNotificacion, CancellationToken ct = default)
    {
        ValidarId(idNotificacion);
        return repositorio.ArchivarAsync(idNotificacion, ct);
    }

    private static void ValidarFiltros(ListarNotificacionesRequest request)
    {
        if (request.Tipo is not null && request.Tipo is not ("CITA" or "STOCK"))
            throw new ArgumentException("Tipo inválido.", nameof(request.Tipo));

        if (request.Estado is not null && request.Estado is not ("PENDIENTE" or "LEIDA"))
            throw new ArgumentException("Estado inválido.", nameof(request.Estado));

        if (request.Desde > request.Hasta)
            throw new ArgumentException("Rango de fechas inválido.", nameof(request));
    }

    private static void ValidarId(long idNotificacion)
    {
        if (idNotificacion <= 0)
            throw new ArgumentException("El identificador debe ser mayor que cero.", nameof(idNotificacion));
    }
}
