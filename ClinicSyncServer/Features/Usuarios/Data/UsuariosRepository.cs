using ClinicSyncServer.Common.Data;
using ClinicSyncServer.Features.Auth.Projections;
using ClinicSyncServer.Features.Usuarios.Projections;
using ClinicSyncServer.Features.Usuarios.Requests;
using ClinicSyncServer.Features.Usuarios.Responses;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ClinicSyncServer.Features.Usuarios.Data
{
    public class UsuariosRepository(SqlConnectionFactory factory)
    {
        public async Task<UsuarioAuth?> ObtenerParaLoginAsync(string identificador, CancellationToken ct = default)
        {
            await using var db = factory.Crear();
            await db.OpenAsync(ct);

            return await db.QuerySingleOrDefaultAsync<UsuarioAuth>(new CommandDefinition(
                "api.usp_Usuarios_ObtenerParaLogin",
                new { Identificador = identificador },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }

        public async Task<string?> ObtenerClavePasswordAsync(int idUsuario, CancellationToken ct = default)
        {
            await using var db = factory.Crear();
            await db.OpenAsync(ct);

            return await db.QuerySingleOrDefaultAsync<string>(new CommandDefinition(
                "api.usp_Usuarios_ObtenerClave",
                new { IdUsuario = idUsuario },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }

        public async Task<string?> ObtenerImagenPerfilAsync(int idUsuario, CancellationToken ct = default)
        {
            await using var db = factory.Crear();
            await db.OpenAsync(ct);

            return await db.QuerySingleOrDefaultAsync<string>(new CommandDefinition(
                "api.usp_Usuarios_ObtenerImagen",
                new { IdUsuario = idUsuario },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }

        public async Task RegistrarLoginExitosoAsync(int idUsuario, CancellationToken ct = default)
        {
            await using var db = factory.Crear();
            await db.OpenAsync(ct);

            await db.ExecuteAsync(new CommandDefinition(
                "api.usp_Usuarios_RegistrarLoginExitoso",
                new { IdUsuario = idUsuario},
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }

        public async Task EstablecerPasswordAsync(byte[] tokenHash, string tipo, string clave, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            await db.ExecuteAsync(new CommandDefinition("api.usp_Usuarios_EstablecerPassword",
                new { TokenHash = tokenHash, Proposito = tipo, ClaveHash = clave },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }

        public async Task<CrearUsuarioResponse> CrearConEmpleadoAsync(CrearUsuarioRequest req, byte[] tokenHash, DateTime expira, CancellationToken ct = default)
        {
            await using var db = factory.Crear();
            await db.OpenAsync(ct);

            try
            {
                return await db.QuerySingleAsync<CrearUsuarioResponse>(new CommandDefinition(
                    "api.usp_Usuarios_Crear",
                    new
                    {
                        req.Identidad,
                        req.Nombres,
                        req.Apellidos,
                        req.FechaNacimiento,
                        req.Genero,
                        req.Telefono,
                        req.IdRol,
                        req.NombreUsuario,
                        req.CorreoLogin,
                        req.CorreoContacto,
                        TokenHash = tokenHash,
                        Expira = expira
                    },
                    commandType: CommandType.StoredProcedure, cancellationToken: ct));
            }
            catch (SqlException ex) when (SqlErrorTranslator.EsTraducible(ex))
            {
                throw SqlErrorTranslator.Traducir(ex);
            }
        }

        public async Task<IEnumerable<UsuarioListado>> ListarAsync(CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            return await db.QueryAsync<UsuarioListado>(new CommandDefinition(
                "api.usp_Usuarios_Listar",
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }

        public async Task<UsuarioDetalle?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            return await db.QuerySingleOrDefaultAsync<UsuarioDetalle>(new CommandDefinition(
                "api.usp_Usuarios_ObtenerPorId",
                new { Id = id },
                commandType: CommandType.StoredProcedure, cancellationToken: ct));
        }

        public async Task ModificarAsync(ModificarUsuarioRequest req, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            try
            {
                await db.ExecuteAsync(new CommandDefinition(
                    "api.usp_Usuarios_Modificar",
                    req,
                    commandType: CommandType.StoredProcedure, cancellationToken: ct));
            }
            catch (SqlException ex) when (SqlErrorTranslator.EsTraducible(ex))
            {
                throw SqlErrorTranslator.Traducir(ex);
            }
        }


        public async Task ModificarRolAsync(ModificarRolUsuarioRequest req, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            try
            {
                await db.ExecuteAsync(new CommandDefinition(
                    "api.usp_Usuarios_CambiarRol",
                    req,
                    commandType: CommandType.StoredProcedure, cancellationToken: ct));
            }
            catch (SqlException ex) when (SqlErrorTranslator.EsTraducible(ex))
            {
                throw SqlErrorTranslator.Traducir(ex);
            }
        }

        public async Task CambiarNombreUsuarioAsync(CambiarNombreUsuarioRequest req, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            try
            {
                await db.ExecuteAsync(new CommandDefinition(
                    "api.usp_Usuarios_CambiarNombreUsuario",
                    new { req.IdUsuario, NombreUsuario = req.NuevoNombreUsuario },
                    commandType: CommandType.StoredProcedure, cancellationToken: ct));
            }
            catch (SqlException ex) when (SqlErrorTranslator.EsTraducible(ex))
            {
                throw SqlErrorTranslator.Traducir(ex);
            }
        }

        public async Task CambiarCorreoLoginAsync(CambiarCorreoLoginRequest req, CancellationToken ct = default)
        {
            await using SqlConnection db = factory.Crear();
            await db.OpenAsync(ct);

            try
            {
                await db.ExecuteAsync(new CommandDefinition(
                    "api.usp_Usuarios_CambiarCorreoLogin",
                    new { req.IdUsuario, CorreoLogin = req.NuevoCorreo },
                    commandType: CommandType.StoredProcedure, cancellationToken: ct));
            }
            catch (SqlException ex) when (SqlErrorTranslator.EsTraducible(ex))
            {
                throw SqlErrorTranslator.Traducir(ex);
            }
        }

        public async Task CambiarImagenPerfilAsync(int idUsuario, string clave, CancellationToken ct = default)
        {
            await using var db = factory.Crear();
            await db.OpenAsync(ct);

            var filas = await db.ExecuteAsync(
                new CommandDefinition(
                    "api.usp_Usuarios_CambiarImagen",
                    new { IdUsuario = idUsuario, Imagen = clave },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct
                )
            );

            if (filas == 0)
                throw new KeyNotFoundException("El usuario no existe.");
        }

        public async Task CambiarEstadoAsync(int idUsuario, bool activo, CancellationToken ct = default)
        {
            await using var db = factory.Crear();
            await db.OpenAsync(ct);


            var filas = await db.ExecuteAsync(
                new CommandDefinition(
                    "api.usp_Usuarios_CambiarEstado",
                    new { IdUsuario = idUsuario, Activo = activo },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct
                )
            );

            if (filas == 0)
                throw new KeyNotFoundException("El usuario no existe.");
        }

        public async Task EliminarImagenPerfilAsync(
            int idUsuario,
            CancellationToken ct = default)
        {
            await using var db = factory.Crear();
            await db.OpenAsync(ct);

            await db.ExecuteAsync(
                new CommandDefinition(
                    "api.usp_Usuarios_EliminarImagen",
                    new { IdUsuario = idUsuario },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct
                )
            );
        }
    }
}
