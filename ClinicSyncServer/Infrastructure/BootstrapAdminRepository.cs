using System.Data;
using ClinicSyncServer.Common.Data;
using ClinicSyncServer.Common.Seguridad;
using ClinicSyncServer.Features.Roles.Projections;
using ClinicSyncServer.Features.Usuarios.Requests;
using ClinicSyncServer.Features.Usuarios.Responses;
using Dapper;
using Microsoft.Data.SqlClient;

namespace ClinicSyncServer.Infrastructure;

internal sealed class BootstrapAdminRepository(SqlConnectionFactory factory)
{
    public async Task<ResultadoBootstrap> CrearAdministradorAsync(
        CrearUsuarioRequest solicitud,
        byte[] tokenHash,
        string passwordHash,
        CancellationToken ct = default)
    {
        await using var db = factory.Crear();
        await db.OpenAsync(ct);
        await using var transaccion = await db.BeginTransactionAsync(ct);

        try
        {
            var rol = (await db.QueryAsync<RolListado>(new CommandDefinition(
                "api.usp_Roles_Listar",
                new { Nombre = (string?)null, Activo = (bool?)null },
                transaction: transaccion,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct)))
                .FirstOrDefault(r =>
                    string.Equals(r.Codigo, "ADMINISTRADOR", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(r.Nombre, "Administrador", StringComparison.OrdinalIgnoreCase));

            bool rolCreado = false;
            if (rol is null)
            {
                var creado = await db.QuerySingleAsync<CrearRolResultado>(new CommandDefinition(
                    "api.usp_Roles_Crear",
                    new
                    {
                        Nombre = "Administrador",
                        Codigo = "ADMINISTRADOR",
                        Descripcion = "Acceso administrativo inicial de ClinicSync."
                    },
                    transaction: transaccion,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct));

                rol = new RolListado
                {
                    IdRol = creado.IdRol,
                    Codigo = creado.Codigo
                };
                rolCreado = true;
            }

            var usuariosDelRol = await db.QueryAsync<int>(new CommandDefinition(
                "api.usp_Roles_ListarUsuarios",
                new { Id = rol.IdRol },
                transaction: transaccion,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));

            if (usuariosDelRol.Any())
                throw new InvalidOperationException(
                    "El rol administrador ya tiene usuarios. El bootstrap se cancela para evitar duplicados.");

            if (!rol.Activo)
            {
                await db.ExecuteAsync(new CommandDefinition(
                    "api.usp_Roles_CambiarEstado",
                    new { IdRol = rol.IdRol, Activo = true },
                    transaction: transaccion,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct));
            }

            var permisos = new DataTable();
            permisos.Columns.Add("Codigo", typeof(string));
            foreach (var codigo in Permisos.Todos)
                permisos.Rows.Add(codigo);

            var parametrosPermisos = new DynamicParameters();
            parametrosPermisos.Add("IdRol", rol.IdRol);
            parametrosPermisos.Add(
                "CodigosPermisos",
                permisos.AsTableValuedParameter("dbo.CodigosPermiso"));

            await db.ExecuteAsync(new CommandDefinition(
                "api.usp_Roles_ReemplazarPermisos",
                parametrosPermisos,
                transaction: transaccion,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));

            var usuarioExistente = await db.QuerySingleOrDefaultAsync<object>(new CommandDefinition(
                "api.usp_Usuarios_ObtenerParaLogin",
                new { Identificador = solicitud.NombreUsuario },
                transaction: transaccion,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));

            if (usuarioExistente is not null)
                throw new InvalidOperationException("Ya existe un usuario con ese nombre de usuario.");

            usuarioExistente = await db.QuerySingleOrDefaultAsync<object>(new CommandDefinition(
                "api.usp_Usuarios_ObtenerParaLogin",
                new { Identificador = solicitud.CorreoLogin },
                transaction: transaccion,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));

            if (usuarioExistente is not null)
                throw new InvalidOperationException("Ya existe un usuario con ese correo de acceso.");

            var creadoUsuario = await db.QuerySingleAsync<CrearUsuarioResponse>(new CommandDefinition(
                "api.usp_Usuarios_Crear",
                new
                {
                    solicitud.Identidad,
                    solicitud.Nombres,
                    solicitud.Apellidos,
                    solicitud.FechaNacimiento,
                    solicitud.Genero,
                    solicitud.Telefono,
                    IdRol = rol.IdRol,
                    solicitud.NombreUsuario,
                    solicitud.CorreoLogin,
                    solicitud.CorreoContacto,
                    TokenHash = tokenHash,
                    Expira = DateTime.UtcNow.AddMinutes(10)
                },
                transaction: transaccion,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));

            await db.ExecuteAsync(new CommandDefinition(
                "api.usp_Usuarios_EstablecerPassword",
                new
                {
                    TokenHash = tokenHash,
                    Proposito = "PRIMER_LOGIN",
                    ClaveHash = passwordHash
                },
                transaction: transaccion,
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));

            await transaccion.CommitAsync(ct);
            return new ResultadoBootstrap(creadoUsuario.IdUsuario, rol.IdRol, rolCreado);
        }
        catch
        {
            await transaccion.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private sealed class CrearRolResultado
    {
        public int IdRol { get; set; }
        public string Codigo { get; set; } = string.Empty;
    }
}

internal sealed record ResultadoBootstrap(int IdUsuario, int IdRol, bool RolCreado);
