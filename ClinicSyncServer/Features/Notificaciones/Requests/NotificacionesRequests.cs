namespace ClinicSyncServer.Features.Notificaciones.Requests;

public sealed record ListarNotificacionesRequest(
    string? Tipo,
    string? Estado,
    DateTime? Desde,
    DateTime? Hasta,
    string? Buscar);
