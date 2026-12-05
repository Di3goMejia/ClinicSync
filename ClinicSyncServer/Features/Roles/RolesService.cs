using ClinicSyncServer.Common;
using ClinicSyncServer.Features.Roles.Data;
using ClinicSyncServer.Features.Roles.Projections;
using ClinicSyncServer.Features.Roles.Requests;
using ClinicSyncServer.Features.Roles.Responses;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

using PermisosCatalogo = ClinicSyncServer.Common.Seguridad.Permisos;

namespace ClinicSyncServer.Features.Roles;

public sealed partial class RolesService(RolesRepository repo) : IRolesService
{
    private const string PatronNombreRol = @"^[\p{L}0-9()\- ]+$";

    public async Task<IEnumerable<RolListado>> ListarAsync(ListarRolesQuery query, CancellationToken ct = default)
    {
        return await repo.ListarAsync(query, ct);
    }

    public async Task<CrearRolResponse> CrearAsync(CrearRolRequest request, CancellationToken ct = default)
    {
        var nombre = ValidarYNormalizarNombre(request.Nombre);
        var descripcion = ValidarYNormalizarDescripcion(request.Descripcion);
        var permisos = request.Permisos?.Where(p => !string.IsNullOrWhiteSpace(p)).ToList() ?? [];
        if (permisos.Count == 0)
            throw new ReglaNegocioException("El rol debe tener al menos un permiso asignado.", 0);

        await ValidarPermisosAsync(permisos);
        var codigo = GenerarCodigo(nombre);
        var respuesta = await repo.CrearAsync(nombre, descripcion, codigo, ct);
        await repo.ReemplazarPermisosAsync(respuesta.IdRol, permisos, ct);
        return respuesta;
    }

    public async Task<RolDetalle?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        return await repo.ObtenerPorIdAsync(id, ct);
    }

    public async Task ModificarAsync(int id, ModificarRolRequest request, CancellationToken ct = default)
    {
        await ValidarNoProtegidoAsync(id, ct);
        var nombre = ValidarYNormalizarNombre(request.Nombre);
        var descripcion = ValidarYNormalizarDescripcion(request.Descripcion);
        List<string>? permisos = null;

        if (request.Permisos is not null)
        {
            permisos = request.Permisos
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Select(p => p.Trim())
                .ToList();
            if (permisos.Count == 0)
                throw new ReglaNegocioException("El rol debe tener al menos un permiso asignado.", 0);
            await ValidarPermisosAsync(permisos);
        }

        await repo.ModificarAsync(id, request with
        {
            Nombre = nombre,
            Descripcion = descripcion,
            Codigo = GenerarCodigo(nombre),
        }, ct);

        if (permisos is not null)
            await repo.ReemplazarPermisosAsync(id, permisos, ct);
    }

    private static string ValidarYNormalizarNombre(string nombre)
    {
        var limpio = nombre.Trim();
        if (limpio.Length < 2 || limpio.Length > 50)
            throw new ReglaNegocioException("El nombre del rol debe tener entre 2 y 50 caracteres.", 0);

        if (!Regex.IsMatch(limpio, PatronNombreRol))
            throw new ReglaNegocioException("El nombre del rol solo puede contener letras, números, guiones, paréntesis y espacios.", 0);

        if (limpio.All(c => char.IsDigit(c) || char.IsWhiteSpace(c)))
            throw new ReglaNegocioException("El nombre del rol no puede componerse solo de números.", 0);

        return limpio;
    }

    private static string? ValidarYNormalizarDescripcion(string? descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            return null;

        var limpia = descripcion.Trim();
        if (limpia.Length > 200)
            throw new ReglaNegocioException("La descripción no puede superar los 200 caracteres.", 0);

        return limpia;
    }

    private static Task ValidarPermisosAsync(IEnumerable<string> codigos)
    {
        var seleccionados = codigos.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var permitidos = PermisosCatalogo.Todos.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var desconocidos = seleccionados.Where(c => !permitidos.Contains(c)).ToList();
        
        if (desconocidos.Count > 0)
            throw new ReglaNegocioException(
                $"Los permisos no son válidos: {string.Join(", ", desconocidos)}.", 0);

        foreach (var permiso in seleccionados)
        {
            var requeridos = PermisosCatalogo.ObtenerDependencias(permiso);
            var faltantes = requeridos.Where(r => !seleccionados.Contains(r)).ToList();
            if (faltantes.Count > 0)
            {
                throw new ReglaNegocioException(
                    $"El permiso '{permiso}' requiere también los siguientes permisos: {string.Join(", ", faltantes)}.", 0);
            }
        }

        return Task.CompletedTask;
    }

    public async Task CambiarEstadoAsync(int id, CambiarEstadoRolRequest request, CancellationToken ct = default)
    {
        await ValidarNoProtegidoAsync(id, ct);
        if (await repo.ContarUsuariosAsync(id, ct) > 0)
            throw new InvalidOperationException("No se puede cambiar el estado de un rol que tiene usuarios asignados.");
        await repo.CambiarEstadoAsync(id, request.Activo!.Value, ct);
    }

    private async Task ValidarNoProtegidoAsync(int id, CancellationToken ct)
    {
        if (await repo.EsProtegidoAsync(id, ct))
            throw new InvalidOperationException("El rol está protegido y no puede modificarse.");
    }

    private static string GenerarCodigo(string nombre)
    {
        var normalizado = nombre.Trim().Normalize(NormalizationForm.FormD);
        var caracteres = normalizado
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            .ToArray();

        var codigo = new string(caracteres).Normalize(NormalizationForm.FormC).ToLowerInvariant();
        codigo = string.Join('-', codigo.Split(
            new[] { ' ', '\t', '\r', '\n', '_', '-', '.', ',', '/', '\\' },
            StringSplitOptions.RemoveEmptyEntries));
        return codigo.Trim('-');
    }
}
