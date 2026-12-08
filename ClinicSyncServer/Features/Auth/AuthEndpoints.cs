
using ClinicSyncServer.Features.Auth.Data;
using ClinicSyncServer.Features.Auth.Factores;
using ClinicSyncServer.Features.Auth.Requests;
using ClinicSyncServer.Features.Auth.Responses;
using ClinicSyncServer.Features.Permisos;
using ClinicSyncServer.Features.Usuarios;
using ClinicSyncServer.Features.Usuarios.Requests;
using ClinicSyncServer.Infrastructure.Auth;
using System.Security.Claims;

namespace ClinicSyncServer.Features.Auth
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this WebApplication app)
        {

            var publico = app.MapGroup("/api/auth")
                .AllowAnonymous()
                .RequireRateLimiting("auth");

            publico.MapPost("/login", async (
                LoginRequest req,
                HttpContext ctx,
                IAuthService auth,
                CancellationToken ct) =>
            {
                return Results.Ok(
                    await auth.LoginAsync(req, DatosDe(ctx), ct));
            });

            publico.MapPost("/2fa", async (
                VerificarSegundoFactorRequest req,
                HttpContext ctx,
                IAuthService auth,
                CancellationToken ct) =>
            {
                return Results.Ok(
                    await auth.VerificarSegundoFactorAsync(
                        req, DatosDe(ctx), ct));
            });

            publico.MapPost("/refresh", async (
                RefreshRequest req,
                IAuthService auth,
                CancellationToken ct) =>
            {
                return Results.Ok(
                    await auth.RenovarAsync(req.RefreshToken, ct));
            });

            publico.MapPost("/validar-token", async (
                ValidarTokenRequest req,
                IAuthService auth,
                CancellationToken ct) =>
            {
                await auth.ValidarTokenActivacionAsync(
                    req.Token, ct);

                return Results.Ok();
            });

            publico.MapPost("/validar-activacion", async (
                ValidarTokenRequest req,
                IAuthService auth,
                CancellationToken ct) =>
            {
                await auth.ValidarTokenActivacionAsync(
                    req.Token, ct);

                return Results.Ok();
            });

            publico.MapPost("/activar", async (
                ActivarCuentaRequest req,
                IAuthService auth) =>
            {
                await auth.ActivarCuentaAsync(
                    req.Token,
                    req.NuevaPassword,
                    req.ConfirmarPassword);

                return Results.NoContent();
            });

            publico.MapPost("/olvide-contrasena", async (
                OlvideContrasenaRequest req,
                IAuthService auth,
                CancellationToken ct) =>
            {
                await auth.SolicitarRestablecimientoAsync(
                    req.Identificador, ct);

                return Results.Accepted();
            });

            publico.MapPost("/validar-codigo-recuperacion", async (
                ValidarCodigoRecuperacionRequest req,
                IAuthService auth,
                CancellationToken ct) =>
            {
                await auth.ValidarCodigoRecuperacionAsync(
                    req.Identificador,
                    req.Codigo,
                    ct);

                return Results.Ok();
            });

            publico.MapPost("/restablecer", async (
                RestablecerContrasenaRequest req,
                IAuthService auth) =>
            {
                await auth.RestablecerContrasenaAsync(
                    req.Identificador,
                    req.Codigo,
                    req.NuevaPassword,
                    req.ConfirmarPassword);

                return Results.NoContent();
            });


            app.MapPost("/api/auth/2fa/facial", async (
                ClaimsPrincipal usuario,
                RegistrarCredencialFacialRequest req,
                RegistroCredencialFacialService registro,
                CancellationToken ct) =>
            {
                if (!int.TryParse(
                    usuario.FindFirstValue("sub"),
                    out int idUsuario))
                {
                    return Results.Unauthorized();
                }

                await registro.RegistrarAsync(
                    idUsuario,
                    req.Muestras,
                    ct);

                return Results.Ok(new
                {
                    Mensaje = "Credencial facial registrada correctamente."
                });
            })
            .RequireAuthorization();

            app.MapDelete("/api/auth/2fa/facial", async (
                ClaimsPrincipal usuario,
                Metodos2FARepository metodos2FA,
                CancellationToken ct) =>
            {
                if (!int.TryParse(
                    usuario.FindFirstValue("sub"),
                    out int idUsuario))
                {
                    return Results.Unauthorized();
                }

                bool desactivado = await metodos2FA.DesactivarAsync(
                    idUsuario,
                    ct);

                if (!desactivado)
                {
                    return Results.NotFound(new
                    {
                        Mensaje = "No existe un método facial activo para este usuario."
                    });
                }

                return Results.Ok(new
                {
                    Mensaje = "Reconocimiento facial desactivado correctamente."
                });
            })
            .RequireAuthorization();

            app.MapGet("/api/auth/2fa/estado", async (
                ClaimsPrincipal usuario,
                Metodos2FARepository metodos2FA,
                CancellationToken ct) =>
            {
                if (!int.TryParse(
                    usuario.FindFirstValue("sub"),
                    out int idUsuario))
                {
                    return Results.Unauthorized();
                }

                bool configurado =
                    await metodos2FA.TieneMetodoActivoAsync(
                        idUsuario,
                        ct);

                return Results.Ok(new
                {
                    Configurado = configurado
                });
            })
            .RequireAuthorization();

            app.MapGet("/api/auth/me", async (
                ClaimsPrincipal usuario,
                IUsuariosService usuarios,
                IPermisosService permisos,
                CancellationToken ct) =>
            {
                var idTexto =
                    usuario.FindFirstValue("sub");

                if (!int.TryParse(
                    idTexto,
                    out var idUsuario))
                {
                    return Results.Unauthorized();
                }

                var perfilPermisos =
                    await permisos.ObtenerPorUsuarioAsync(
                        idUsuario,
                        ct);

                if (perfilPermisos is null)
                    return Results.Unauthorized();

                var detalle =
                    await usuarios.ObtenerAsync(
                        idUsuario,
                        idUsuario,
                        false,
                        ct);

                if (detalle is null)
                    return Results.NotFound();

                var tieneFinanzas =
                    perfilPermisos.Rol.Equals(
                        "ADMINISTRADOR",
                        StringComparison.OrdinalIgnoreCase);

                var respuesta = new PerfilActualResponse(
                    detalle.NombreUsuario,
                    perfilPermisos.Rol,
                    tieneFinanzas,
                    detalle.IdEmpleado,
                    $"{detalle.Nombres} {detalle.Apellidos}".Trim(),
                    detalle.Identidad,
                    detalle.Nombres,
                    detalle.Apellidos,
                    detalle.FechaNacimiento,
                    detalle.Genero,
                    detalle.Telefono,
                    detalle.CorreoContacto,
                    detalle.ImagenPerfil
                );

                return Results.Ok(respuesta);
            })
            .RequireAuthorization();

            app.MapPut("/api/auth/me/datos", async (
                ClaimsPrincipal usuario,
                ModificarUsuarioRequest req,
                IUsuariosService usuarios,
                CancellationToken ct) =>
            {

                if (!int.TryParse(
                    usuario.FindFirstValue("sub"),
                    out int idUsuario))
                {
                    return Results.Unauthorized();
                }

                var solicitud = req with
                {
                    IdUsuario = idUsuario
                };

                await usuarios.ModificarAsync(
                    solicitud,
                    idUsuario,
                    false,
                    ct);

                return Results.NoContent();
            })
            .RequireAuthorization();

            app.MapPut("/api/auth/me/contrasena", async (
                ClaimsPrincipal usuario,
                CambiarMiContrasenaRequest req,
                IAuthService auth,
                ILogger<AuthService> logger) =>
            {
                string idSolicitud = Guid.NewGuid().ToString("N")[..8];

                logger.LogInformation(
                    "CAMBIO CONTRASEÑA: inicio de solicitud {IdSolicitud}",
                    idSolicitud);

                if (!int.TryParse(
                    usuario.FindFirstValue("sub"),
                    out int idUsuario))
                {
                    return Results.Unauthorized();
                }

                if (!Guid.TryParse(
                    usuario.FindFirstValue("sid"),
                    out Guid idSesion))
                {
                    return Results.Unauthorized();
                }

                try
                {
                    await auth.CambiarMiContrasenaAsync(
                        idUsuario,
                        idSesion,
                        req.ContrasenaActual,
                        req.NuevaContrasena,
                        req.ConfirmarContrasena);

                    logger.LogInformation(
                        "CAMBIO CONTRASEÑA: solicitud {IdSolicitud} completada",
                        idSolicitud);

                    return Results.NoContent();
                }
                catch (Exception ex)
                {
                    logger.LogError(
                        ex,
                        "CAMBIO CONTRASEÑA: solicitud {IdSolicitud} falló",
                        idSolicitud);

                    throw;
                }

            })
            .RequireAuthorization();

            app.MapPut("/api/auth/me/correo", async (
                ClaimsPrincipal usuario,
                ClinicSyncServer.Features.Auth.Requests.CambiarMiCorreoRequest req,
                IUsuariosService usuarios,
                CancellationToken ct) =>
            {
                if (!int.TryParse(usuario.FindFirstValue("sub"), out int idUsuario))
                    return Results.Unauthorized();

                await usuarios.CambiarMiCorreoAsync(idUsuario, req, ct);
                return Results.NoContent();
            })
            .RequireAuthorization();

            app.MapPost("/api/auth/me/imagen", async (
                ClaimsPrincipal usuario,
                IFormFile archivo,
                IUsuariosService usuarios,
                CancellationToken ct) =>
            {
                if (!int.TryParse(
                    usuario.FindFirstValue("sub"),
                    out int idUsuario))
                {
                    return Results.Unauthorized();
                }

                await usuarios.SubirImagenPerfilAsync(
                    idUsuario,
                    archivo,
                    ct);

                return Results.NoContent();
            })
            .Accepts<IFormFile>("multipart/form-data")
            .DisableAntiforgery()
            .RequireAuthorization();

            app.MapGet("/api/auth/me/imagen", async (
                ClaimsPrincipal usuario,
                IUsuariosService usuarios,
                CancellationToken ct) =>
            {
                if (!int.TryParse(
                    usuario.FindFirstValue("sub"),
                    out int idUsuario))
                {
                    return Results.Unauthorized();
                }

                var imagen =
                    await usuarios.ObtenerImagenPerfilAsync(
                        idUsuario,
                        ct);

                if (imagen is null)
                    return Results.NotFound();

                return Results.File(
                    imagen.Stream,
                    imagen.TipoContenido);
            })
            .RequireAuthorization();

            app.MapDelete("/api/auth/me/imagen", async (
                ClaimsPrincipal usuario,
                IUsuariosService usuarios,
                CancellationToken ct) =>
            {
                if (!int.TryParse(
                    usuario.FindFirstValue("sub"),
                    out int idUsuario))
                {
                    return Results.Unauthorized();
                }

                await usuarios.EliminarImagenPerfilAsync(
                    idUsuario,
                    ct);

                return Results.NoContent();
            })
            .RequireAuthorization();

            app.MapPost("/api/auth/logout", async (
                ClaimsPrincipal usuario,
                IAuthService auth) =>
            {
                var sidTexto =
                    usuario.FindFirstValue("sid");

                if (!Guid.TryParse(
                    sidTexto,
                    out var sid))
                {
                    return Results.Unauthorized();
                }

                await auth.CerrarSesionAsync(sid);

                return Results.NoContent();
            })
            .RequireAuthorization();
        }

        private static DatosCliente DatosDe(
            HttpContext ctx) => new(
                ctx.Connection.RemoteIpAddress?.ToString(),
                ctx.Request.Headers["X-Equipo"]
                    .FirstOrDefault()
                    ?? "Desconocido");
    }
}
