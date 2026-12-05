using System.ComponentModel.DataAnnotations;

namespace ClinicSyncServer.Features.Usuarios.Requests
{
    public record CambiarCorreoLoginRequest(
        int? IdUsuario,

        [Required(ErrorMessage = "El nuevo correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato de correo no es válido.")]
        string NuevoCorreo,

        [Required(ErrorMessage = "Debe confirmar con su contraseña de administrador.")]
        string PasswordAdministrador
    );
}
