using Microsoft.Data.SqlClient;
using System.Data;
using Dapper;
using ClinicSyncServer.Common.Data;

namespace ClinicSyncServer.Features.Auth.Data
{
    public class TokensUsuarioRepository(SqlConnectionFactory factory)
    {
        public async Task InsertarAsync(int idUsuario, byte[] tokenHash, string proposito, DateTime expira, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);
            await db.ExecuteAsync(new CommandDefinition("api.usp_TokensUsuario_Insertar",
                new { IdUsuario = idUsuario, TokenHash = tokenHash, Proposito = proposito, FechaExpiracion = expira },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }

        public async Task AnularPendientesAsync(int idUsuario, string proposito, CancellationToken ct = default)
        {
            await using var db = factory.Crear();
            await db.OpenAsync(ct);
            await db.ExecuteAsync(new CommandDefinition(
                "api.usp_TokensUsuario_AnularPendientes",
                new { IdUsuario = idUsuario, Proposito = proposito },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }

        public async Task<bool> ExisteTokenHashAsync(byte[] tokenHash, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            var count = await db.ExecuteScalarAsync<int>(
                new CommandDefinition(
                    "api.usp_TokensUsuario_ExisteTokenHash",
                    new { TokenHash = tokenHash },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct));

            return count > 0;
        }

        public async Task<bool> ValidarTokenAsync(byte[] tokenHash, string proposito, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            var count = await db.ExecuteScalarAsync<int>(
                new CommandDefinition(
                    "api.usp_TokensUsuario_ValidarToken",
                    new { TokenHash = tokenHash, Proposito = proposito },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct));

            return count > 0;
        }
    }
}
