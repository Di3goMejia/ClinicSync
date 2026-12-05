using ClinicSyncServer.Features.Permisos.Data;
using ClinicSyncServer.Features.Permisos.Projections;

using PermisosCatalogoSeguridad = ClinicSyncServer.Common.Seguridad.Permisos;

namespace ClinicSyncServer.Features.Permisos
{
    public class PermisosService(PermisosRepository permisos) : IPermisosService
    {
        public Task<PermisosUsuario?> ObtenerPorUsuarioAsync(int idUsuario, CancellationToken ct = default) =>
            permisos.ObtenerPorUsuarioAsync(idUsuario, ct);

        public async Task<IEnumerable<PermisoCatalogo>> ListarAsync(CancellationToken ct = default)
        {
            var lista = await permisos.ListarAsync(ct);
            return lista.Select(p => p with
            {
                Requiere = PermisosCatalogoSeguridad.ObtenerDependencias(p.Codigo)
            });
        }
    }
}
