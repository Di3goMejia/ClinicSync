using System.ComponentModel.DataAnnotations;

namespace ClinicSyncServer.Features.Usuarios.Requests
{
    public record CambiarNombreUsuarioRequest(
        int? IdUsuario,

        [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
        string NuevoNombreUsuario);
}
