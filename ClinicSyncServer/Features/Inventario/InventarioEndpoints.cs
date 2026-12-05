using System.Security.Claims;
using ClinicSyncServer.Common.Abstracciones;
using ClinicSyncServer.Features.Inventario.Requests;
using ClinicSyncServer.Features.Inventario.Responses;
using Microsoft.AspNetCore.Mvc;

using PermisosSeguridad = ClinicSyncServer.Common.Seguridad.Permisos;

namespace ClinicSyncServer.Features.Inventario
{
    public static class InventarioEndpoints
    {
        public static void MapInventarioEndpoints(this WebApplication app)
        {
            // Fuerza la reevaluación del código migrado tras retirar referencias al servicio local.
            var materiales = app
                .MapGroup("/api/inventario/materiales")
                .RequireAuthorization();

            // LISTAR MATERIALES
            materiales.MapGet(
                "/",
                async (
                    [AsParameters] ListarMaterialesQuery query,
                    IInventarioService svc,
                    CancellationToken ct) =>
                {
                    return Results.Ok(
                        await svc.ListarAsync(query, ct));
                })
                .WithName("ListarMateriales")
                .RequireAuthorization(
                    PermisosSeguridad.InventarioLeer);

            // OBTENER MATERIAL POR ID
            materiales.MapGet(
                "/{id:int}",
                async (
                    int id,
                    IInventarioService svc,
                    CancellationToken ct) =>
                {
                    if (id <= 0)
                        return Results.BadRequest();

                    var material =
                        await svc.ObtenerPorIdAsync(id, ct);

                    return material is null
                        ? Results.NotFound()
                        : Results.Ok(material);
                })
                .WithName("ObtenerMaterial")
                .RequireAuthorization(
                    PermisosSeguridad.InventarioLeer);

            // REGISTRAR MATERIAL
            materiales.MapPost(
                "/",
                async (
                    [FromBody] RegistrarMaterialRequest req,
                    ClaimsPrincipal usuario,
                    IInventarioService svc,
                    CancellationToken ct) =>
                {
                    if (!int.TryParse(
                        usuario.FindFirstValue("sub"),
                        out int idUsuario))
                    {
                        return Results.Unauthorized();
                    }

                    var id = await svc.InsertarAsync(
                        req,
                        idUsuario,
                        ct);

                    return Results.Created(
                        $"/api/inventario/materiales/{id}",
                        new RegistrarMaterialResponse(id));
                })
                .WithName("CrearMaterial")
                .RequireAuthorization(
                    PermisosSeguridad.InventarioCrear);

            // MODIFICAR MATERIAL
            materiales.MapPut(
                "/{id:int}",
                async (
                    int id,
                    [FromBody] MaterialRequest req,
                    ClaimsPrincipal usuario,
                    IInventarioService svc,
                    CancellationToken ct) =>
                {
                    if (id <= 0)
                        return Results.BadRequest();

                    if (!int.TryParse(
                        usuario.FindFirstValue("sub"),
                        out int idUsuario))
                    {
                        return Results.Unauthorized();
                    }

                    var material =
                        await svc.ModificarAsync(
                            id,
                            req,
                            idUsuario,
                            ct);

                    return material is null
                        ? Results.NotFound()
                        : Results.Ok(material);
                })
                .WithName("ModificarMaterial")
                .RequireAuthorization(
                    PermisosSeguridad.InventarioModificar);

            // CAMBIAR ESTADO DEL MATERIAL
            materiales.MapPatch(
                "/{id:int}/estado",
                async (
                    int id,
                    [FromBody] CambiarEstadoMaterialRequest req,
                    IInventarioService svc,
                    CancellationToken ct) =>
                {
                    if (id <= 0)
                        return Results.BadRequest();

                    var cambiado =
                        await svc.CambiarEstadoAsync(
                            id,
                            req.Activo,
                            ct);

                    return cambiado
                        ? Results.NoContent()
                        : Results.NotFound();
                })
                .WithName("CambiarEstadoMaterial")
                .RequireAuthorization(
                    PermisosSeguridad.InventarioEstado);

            // SUBIR IMAGEN DE MATERIAL
            materiales.MapPost(
                "/imagenes",
                async (
                    HttpRequest request,
                    IStorageService almacenamiento,
                    CancellationToken ct) =>
                {
                    try
                    {
                        if (!request.HasFormContentType)
                        {
                            return Results.BadRequest(new
                            {
                                Detail =
                                    "La solicitud debe utilizar multipart/form-data."
                            });
                        }

                        var formulario =
                            await request.ReadFormAsync(ct);

                        var archivo =
                            formulario.Files.GetFile("archivo");

                        if (archivo is null || archivo.Length == 0)
                        {
                            return Results.BadRequest(new
                            {
                                Detail =
                                    "No se recibió ningún archivo. " +
                                    "El campo esperado es 'archivo'."
                            });
                        }

                        if (archivo.Length > 5 * 1024 * 1024)
                        {
                            return Results.BadRequest(new
                            {
                                Detail = "La imagen no puede superar los 5 MB."
                            });
                        }

                        await using var entrada = archivo.OpenReadStream();
                        byte[] firma = new byte[12];
                        int leidos = await entrada.ReadAsync(
                            firma.AsMemory(0, firma.Length), ct);

                        string? extension = ObtenerExtension(firma, leidos);
                        if (extension is null)
                        {
                            return Results.BadRequest(new
                            {
                                Detail =
                                    "El archivo debe ser una imagen PNG, JPEG o WebP válida."
                            });
                        }

                        string nombre = $"{Guid.NewGuid():N}{extension}";
                        string clave = $"materiales/{nombre}";
                        entrada.Position = 0;

                        await almacenamiento.SubirAsync(
                            clave,
                            entrada,
                            ObtenerTipoContenido(extension),
                            ct);

                        return Results.Ok(new
                        {
                            Imagen = $"/api/inventario/materiales/imagenes/{nombre}"
                        });
                    }
                    catch (ArgumentException ex)
                    {
                        return Results.BadRequest(new
                        {
                            Detail = ex.Message
                        });
                    }
                })
                .Accepts<IFormFile>("multipart/form-data")
                .DisableAntiforgery()
                .WithName("SubirImagenMaterial")
                .RequireAuthorization(
                    PermisosSeguridad.InventarioCrear);

            // OBTENER IMAGEN DE MATERIAL
            materiales.MapGet(
                "/imagenes/{nombreArchivo}",
                async (
                    string nombreArchivo,
                    IStorageService almacenamiento,
                    HttpResponse response,
                    CancellationToken ct) =>
                {
                    string nombreSeguro = Path.GetFileName(nombreArchivo);
                    string extension = Path.GetExtension(nombreSeguro)
                        .ToLowerInvariant();

                    if (nombreSeguro != nombreArchivo ||
                        !Guid.TryParseExact(
                            Path.GetFileNameWithoutExtension(nombreSeguro),
                            "N",
                            out _) ||
                        extension is not ".jpg" and not ".png" and not ".webp")
                    {
                        return Results.BadRequest();
                    }

                    ContenidoAlmacenado? contenido =
                        await almacenamiento.AbrirAsync(
                            $"materiales/{nombreSeguro}",
                            ct);

                    if (contenido is null)
                        return Results.NotFound();

                    response.OnCompleted(() =>
                    {
                        contenido.Propietario.Dispose();
                        return Task.CompletedTask;
                    });

                    return Results.Stream(
                        contenido.Stream,
                        contenido.TipoContenido,
                        enableRangeProcessing: true);
                })
                .WithName("ObtenerImagenMaterial")
                .RequireAuthorization(
                    PermisosSeguridad.InventarioLeer);
        }

        private static string? ObtenerExtension(byte[] firma, int longitud)
        {
            if (longitud >= 3 && firma[0] == 0xFF &&
                firma[1] == 0xD8 && firma[2] == 0xFF)
                return ".jpg";

            if (longitud >= 8 && firma[0] == 0x89 && firma[1] == 0x50 &&
                firma[2] == 0x4E && firma[3] == 0x47 &&
                firma[4] == 0x0D && firma[5] == 0x0A &&
                firma[6] == 0x1A && firma[7] == 0x0A)
                return ".png";

            if (longitud >= 12 && firma[0] == 0x52 && firma[1] == 0x49 &&
                firma[2] == 0x46 && firma[3] == 0x46 &&
                firma[8] == 0x57 && firma[9] == 0x45 &&
                firma[10] == 0x42 && firma[11] == 0x50)
                return ".webp";

            return null;
        }

        private static string ObtenerTipoContenido(string extension) =>
            extension switch
            {
                ".jpg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };
    }
}
