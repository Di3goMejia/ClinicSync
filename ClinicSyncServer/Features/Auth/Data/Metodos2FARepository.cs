using ClinicSyncServer.Common.Data;
using ClinicSyncServer.Infrastructure.Facial;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ClinicSyncServer.Features.Auth.Data
{
    public class Metodos2FARepository(
        SqlConnectionFactory factory,
        ProtectorCredencialFacial protector)
    {
        public async Task<byte[]?> ObtenerCredencialActivaAsync(
            int idUsuario,
            CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            byte[]? credencialProtegida =
                await db.QuerySingleOrDefaultAsync<byte[]>(
                    new CommandDefinition(
                        "api.usp_Metodos2FA_ObtenerCredencialActiva",
                        new { IdUsuario = idUsuario },
                        commandType: CommandType.StoredProcedure,
                        cancellationToken: ct));

            if (credencialProtegida == null)
                return null;

            return protector.Desproteger(credencialProtegida);
        }

        public async Task<bool> TieneMetodoActivoAsync(
            int idUsuario,
            CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            return await db.ExecuteScalarAsync<bool>(
                new CommandDefinition(
                    "api.usp_Metodos2FA_TieneMetodoActivo",
                    new { IdUsuario = idUsuario },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct));
        }

        public async Task<int> RegistrarAsync(
            int idUsuario,
            byte[] credencial,
            CancellationToken ct = default)
        {
            if (credencial == null || credencial.Length == 0)
            {
                throw new ArgumentException(
                    "La credencial facial no puede estar vacía.",
                    nameof(credencial));
            }

            // Cifrar antes de almacenar en SQL Server.
            byte[] credencialProtegida = protector.Proteger(credencial);

            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            return await db.ExecuteScalarAsync<int>(
                new CommandDefinition(
                    "api.usp_Metodos2FA_Registrar",
                    new
                    {
                        IdUsuario = idUsuario,
                        Credencial = credencialProtegida
                    },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct));
        }

        public async Task<bool> DesactivarAsync(
            int idUsuario,
            CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            int filas = await db.ExecuteAsync(
                new CommandDefinition(
                    "api.usp_Metodos2FA_Desactivar",
                    new { IdUsuario = idUsuario },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct));

            return filas > 0;
        }
    }
}
