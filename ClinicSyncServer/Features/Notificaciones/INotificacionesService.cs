using ClinicSyncServer.Features.Notificaciones.Requests;
using ClinicSyncServer.Features.Notificaciones.Responses;

namespace ClinicSyncServer.Features.Notificaciones;

public interface INotificacionesService
{
    Task<IEnumerable<NotificacionResponse>> ListarAsync(
        ListarNotificacionesRequest request,
        CancellationToken ct = default);

    Task<int> MarcarLeidaAsync(long idNotificacion, CancellationToken ct = default);

    Task MarcarTodasLeidasAsync(CancellationToken ct = default);

    Task<int> ArchivarAsync(long idNotificacion, CancellationToken ct = default);
}
