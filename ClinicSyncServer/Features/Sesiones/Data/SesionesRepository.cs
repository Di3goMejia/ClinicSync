using Microsoft.Data.SqlClient;
using System.Data;
using Dapper;
using ClinicSyncServer.Common.Data;
using ClinicSyncServer.Features.Sesiones.Projections;

namespace ClinicSyncServer.Features.Sesiones.Data
{
    public class SesionesRepository(SqlConnectionFactory factory)
    {
        public async Task<Guid> CrearAsync(int idUsuario, byte[] hashRefresh,
            string equipo, string? ip, DateTime expira, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            return await db.ExecuteScalarAsync<Guid>(new CommandDefinition("api.usp_Sesiones_Crear",
                new
                {
                    IdUsuario = idUsuario,
                    Token = hashRefresh,
                    Equipo = equipo,
                    DireccionIp = ip,
                    Expira = expira
                },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }

        public async Task<SesionRotada?> RotarAsync(byte[] hashActual, byte[] hashNuevo, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);
            return await db.QuerySingleOrDefaultAsync<SesionRotada>(new CommandDefinition("api.usp_Sesiones_Rotar",
                new { TokenActual = hashActual, TokenNuevo = hashNuevo },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }

        public async Task<bool> EsActivaAsync(Guid idSesion, int idUsuario, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            return await db.ExecuteScalarAsync<bool>(new CommandDefinition("api.usp_Sesiones_EsActiva",
                new { IdSesion = idSesion, IdUsuario = idUsuario },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }

        public async Task CerrarAsync(Guid idSesion, string motivo, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);
            await db.ExecuteAsync(new CommandDefinition("api.usp_Sesiones_Cerrar",
                new { IdSesion = idSesion, Motivo = motivo },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }
    }
}
