using System.ComponentModel.DataAnnotations;

namespace ClinicSyncServer.Features.Auth.Requests
{
    public record CambiarMiCorreoRequest(
        [Required(ErrorMessage = "El nuevo correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato del correo es inválido.")]
        string NuevoCorreo,

        [Required(ErrorMessage = "Debe ingresar su contraseña actual.")]
        string ContrasenaActual
    );
}
