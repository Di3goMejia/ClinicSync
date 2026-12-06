using ClinicSyncServer.Common.Data;
using ClinicSyncServer.Features.Auth.Projections;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ClinicSyncServer.Features.Auth.Data
{
    public class CredencialesRepository(SqlConnectionFactory factory)
    {
        public async Task<UsuarioAuth?> ObtenerParaLoginAsync(string identificador, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            return await db.QuerySingleOrDefaultAsync<UsuarioAuth>(new CommandDefinition(
                "api.usp_Usuarios_ObtenerParaLogin",
                new { Identificador = identificador },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }

        public async Task RegistrarLoginExitosoAsync(int idUsuario, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            await db.ExecuteAsync(new CommandDefinition("api.usp_Usuarios_RegistrarLoginExitoso",
                new { IdUsuario = idUsuario },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }

        public async Task<UsuarioContacto?> ObtenerContactoAsync(string identificador, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            return await db.QuerySingleOrDefaultAsync<UsuarioContacto>(new CommandDefinition(
                "api.usp_Usuarios_ContactoPorIdentificador",
                new { Identificador = identificador },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }

        public async Task EstablecerPasswordAsync(byte[] tokenHash, string proposito, string passwordHash, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            try
            {
                await db.ExecuteAsync(new CommandDefinition("api.usp_Usuarios_EstablecerPassword",
                    new
                    {
                        TokenHash = tokenHash,
                        Proposito = proposito,
                        ClaveHash = passwordHash
                    },
                    commandType: CommandType.StoredProcedure, cancellationToken: ct));
            }
            catch (SqlException ex) when (SqlErrorTranslator.EsTraducible(ex))
            {
                // Traduce el 50011 (enlace inválido o expirado) a ReglaNegocioException
                throw SqlErrorTranslator.Traducir(ex);
            }
        }

        // OBTENER HASH DE CONTRASEÑA DEL USUARIO
        public async Task<string?> ObtenerClaveAsync(int idUsuario, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            return await db.QuerySingleOrDefaultAsync<string>(new CommandDefinition(
                "api.usp_Usuarios_ObtenerClave",
                new { IdUsuario = idUsuario },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }

        // CAMBIAR CONTRASEÑA DESDE PERFIL
        public async Task CambiarMiPasswordAsync(
            int idUsuario,
            Guid idSesionActual,
            string claveHash,
            CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            await db.ExecuteAsync(new CommandDefinition(
                "api.usp_Usuarios_CambiarMiPassword",
                new
                {
                    IdUsuario = idUsuario,
                    IdSesionActual = idSesionActual,
                    ClaveHash = claveHash
                },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }
    }
}