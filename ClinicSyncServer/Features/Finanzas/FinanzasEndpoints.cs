
using System.Security.Claims;
using ClinicSyncServer.Features.Finanzas.Requests;
using Microsoft.AspNetCore.Mvc;
using PermisosSeguridad = ClinicSyncServer.Common.Seguridad.Permisos;

namespace ClinicSyncServer.Features.Finanzas;

public static class FinanzasEndpoints
{
    public static void MapFinanzasEndpoints(this WebApplication app)
    {
        var grupo = app.MapGroup("/api/finanzas").RequireAuthorization();

        grupo.MapGet("/tratamientos-disponibles", async (
            int idPaciente,
            DateTime fecha,
            IFinanzasService service,
            CancellationToken ct)
            => Results.Ok(await service.ObtenerTratamientosDisponiblesAsync(idPaciente, fecha, ct)))
            .RequireAuthorization(PermisosSeguridad.IngresosCrear);

        grupo.MapGet("/materiales", async (
            IFinanzasService service,
            CancellationToken ct)
            => Results.Ok(await service.ListarMaterialesAsync(ct)))
            .RequireAuthorization(PermisosSeguridad.IngresosCrear);

        grupo.MapGet("/ingresos", async (
            IFinanzasService service,
            CancellationToken ct)
            => Results.Ok(await service.ListarIngresosAsync(ct)))
            .RequireAuthorization(PermisosSeguridad.IngresosLeer);

        grupo.MapPost("/ingresos", async (
            CrearIngresoRequest request,
            ClaimsPrincipal usuario,
            IFinanzasService service,
            CancellationToken ct) =>
        {
            if (!int.TryParse(usuario.FindFirstValue("sub"), out var idUsuario))
                return Results.Unauthorized();

            if (request.IdPaciente <= 0 ||
                request.Fecha > DateTime.Now ||
                request.Descuento < 0 ||
                request.IdsTratamientosVisita is null ||
                request.IdsTratamientosVisita.Count == 0 ||
                request.IdsTratamientosVisita.Any(id => id <= 0) ||
                request.IdsTratamientosVisita.Distinct().Count() != request.IdsTratamientosVisita.Count ||
                request.Materiales is null)
                return Results.BadRequest("Los datos del ingreso son inválidos.");

            var idIngreso = await service.CrearIngresoAsync(request, idUsuario, ct);

            return Results.Created(
                $"/api/finanzas/ingresos/{idIngreso}",
                new { IdIngreso = idIngreso });
        }).RequireAuthorization(PermisosSeguridad.IngresosCrear);

        grupo.MapGet("/tratamientos-catalogo", async (
            IFinanzasService service,
            CancellationToken ct)
            => Results.Ok(await service.ListarTratamientosCatalogoAsync(ct)))
            .RequireAuthorization(PermisosSeguridad.IngresosCrear);

        grupo.MapGet("/ingresos/{idIngreso:int}", async (
            int idIngreso,
            IFinanzasService service,
            CancellationToken ct) =>
        {
            var ingreso = await service.ObtenerIngresoAsync(idIngreso, ct);

            return ingreso is null
                ? Results.NotFound(new { mensaje = "Ingreso no encontrado." })
                : Results.Ok(ingreso);
        }).RequireAuthorization(PermisosSeguridad.IngresosLeer);

        grupo.MapPut("/ingresos/{idIngreso:int}", async (
            int idIngreso,
            EditarIngresoRequest request,
            ClaimsPrincipal usuario,
            IFinanzasService service,
            ILogger<Program> logger,
            CancellationToken ct) =>
        {
            if (!int.TryParse(usuario.FindFirstValue("sub"), out var idUsuario))
                return Results.Unauthorized();

            if (idIngreso <= 0 ||
                request.IdPaciente <= 0 ||
                request.IdsTratamientos is null ||
                request.IdsTratamientos.Count == 0 ||
                request.IdsTratamientos.Any(x => x <= 0) ||
                request.IdsTratamientos.Distinct().Count() != request.IdsTratamientos.Count ||
                request.Descuento < 0 ||
                request.Fecha > DateTime.Now ||
                (request.MedioPago != "Efectivo" && request.MedioPago != "Transferencia"))
                return Results.BadRequest(new { mensaje = "Revise los datos del formulario." });

            try
            {
                await service.ActualizarIngresoAsync(idIngreso, request, idUsuario, ct);

                return Results.Ok(new
                {
                    mensaje = "Ingreso actualizado correctamente."
                });
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
                when ((ex.Number >= 51200 && ex.Number <= 51299) ||
                      (ex.Number >= 51401 && ex.Number <= 51416))
            {
                return Results.BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Error al actualizar el ingreso {IdIngreso}",
                    idIngreso);

                return Results.Problem(
                    title: "No se pudo actualizar el ingreso.",
                    statusCode: 500);
            }
        }).RequireAuthorization(PermisosSeguridad.IngresosModificar);

        grupo.MapGet("/graficos", async (
            [FromQuery] Periodo periodo,
            [FromQuery] DateOnly? desde,
            [FromQuery] DateOnly? hasta,
            IFinanzasService service,
            CancellationToken ct)
            => Results.Ok(await service.ObtenerGraficoAsync(periodo, desde, hasta, ct)))
            .RequireAuthorization(PermisosSeguridad.IngresosLeer);

        grupo.MapGet("/resumen", async (
            [FromQuery] Periodo periodo,
            [FromQuery] DateOnly? desde,
            [FromQuery] DateOnly? hasta,
            IFinanzasService service,
            CancellationToken ct)
            => Results.Ok(await service.ObtenerResumenAsync(periodo, desde, hasta, ct)))
            .RequireAuthorization(PermisosSeguridad.IngresosLeer);
    }
}
