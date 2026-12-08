using ClinicSyncServer.Features.Notificaciones.Requests;

namespace ClinicSyncServer.Features.Notificaciones;

public static class NotificacionesEndpoints
{
    public static void MapNotificacionesEndpoints(this WebApplication app)
    {
        var grupo = app.MapGroup("/api/notificaciones").RequireAuthorization();

        // LISTAR Y GENERAR NOTIFICACIONES
        grupo.MapGet("/", async (string? tipo, string? estado, DateTime? desde, DateTime? hasta, string? buscar, INotificacionesService service, CancellationToken ct) =>
        {
                var request = new ListarNotificacionesRequest(tipo, estado, desde, hasta, buscar);
                return Results.Ok(await service.ListarAsync(request, ct));
        });

        // MARCAR UNA NOTIFICACIÓN COMO LEÍDA
        grupo.MapPatch("/{id:long}/leida", async (long id, INotificacionesService service, CancellationToken ct) =>
        {
            if (id <= 0) return Results.BadRequest();
            var cantidad = await service.MarcarLeidaAsync(id, ct);
            return cantidad == 0 ? Results.NotFound() : Results.NoContent();
        });

        // MARCAR TODAS COMO LEÍDAS
        grupo.MapPatch("/leer-todas", async (INotificacionesService service, CancellationToken ct) =>
        {
            await service.MarcarTodasLeidasAsync(ct);
            return Results.NoContent();
        });

        // ARCHIVAR NOTIFICACIÓN
        grupo.MapPatch("/{id:long}/archivar", async (long id, INotificacionesService service, CancellationToken ct) =>
        {
            if (id <= 0) return Results.BadRequest();
            var cantidad = await service.ArchivarAsync(id, ct);
            return cantidad == 0 ? Results.NotFound() : Results.NoContent();
        });
    }
}
