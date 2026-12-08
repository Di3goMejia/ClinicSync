using System.Data;
using ClinicSyncServer.Common.Data;
using ClinicSyncServer.Features.Notificaciones.Requests;
using ClinicSyncServer.Features.Notificaciones.Responses;
using Dapper;

namespace ClinicSyncServer.Features.Notificaciones.Data;

public sealed class NotificacionesRepository(SqlConnectionFactory factory)
{
    public async Task<IEnumerable<NotificacionResponse>> ListarAsync(
        ListarNotificacionesRequest request,
        CancellationToken ct = default)
    {
        await using var db = factory.Crear();
        await db.OpenAsync(ct);

        return await db.QueryAsync<NotificacionResponse>(new CommandDefinition(
            "api.usp_Notificaciones_Listar",
            new
            {
                request.Tipo,
                request.Estado,
                Desde = request.Desde?.Date,
                Hasta = request.Hasta?.Date,
                request.Buscar
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task SincronizarCitasAsync(CancellationToken ct = default)
    {
        await using var db = factory.Crear();
        await db.OpenAsync(ct);

        await db.ExecuteAsync(new CommandDefinition(
            "api.usp_Notificaciones_SincronizarCitas",
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<int> MarcarLeidaAsync(long idNotificacion, CancellationToken ct = default)
    {
        await using var db = factory.Crear();
        await db.OpenAsync(ct);

        return await db.ExecuteScalarAsync<int>(new CommandDefinition(
            "api.usp_Notificaciones_MarcarLeida",
            new { IdNotificacion = idNotificacion },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task MarcarTodasLeidasAsync(CancellationToken ct = default)
    {
        await using var db = factory.Crear();
        await db.OpenAsync(ct);

        await db.ExecuteAsync(new CommandDefinition(
            "api.usp_Notificaciones_MarcarTodasLeidas",
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }

    public async Task<int> ArchivarAsync(long idNotificacion, CancellationToken ct = default)
    {
        await using var db = factory.Crear();
        await db.OpenAsync(ct);

        return await db.ExecuteScalarAsync<int>(new CommandDefinition(
            "api.usp_Notificaciones_Archivar",
            new { IdNotificacion = idNotificacion },
            commandType: CommandType.StoredProcedure,
            cancellationToken: ct));
    }
}
