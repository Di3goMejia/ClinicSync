using ClinicSyncServer.Common.Abstracciones;

namespace ClinicSyncServer.Infrastructure.Email
{
    public class NoOpEmailSender : IEmailSender
    {
        public Task EnviarRestablecimientoAsync(
            string correo, string codigo, CancellationToken ct = default)
            => Task.CompletedTask;

        public Task EnviarReactivacionAsync(
            string correo, string nombre, CancellationToken ct = default)
            => Task.CompletedTask;

        public Task EnviarDesactivacionAsync(
            string correo, string nombre, CancellationToken ct = default)
            => Task.CompletedTask;

        public Task EnviarActivacionAsync(
            string correo, string nombre, string token, CancellationToken ct = default)
            => Task.CompletedTask;

        public Task EnviarCambioCorreoLoginAsync(
            string correoAntiguo, string correoNuevo, string nombre, CancellationToken ct = default)
            => Task.CompletedTask;

        public Task EnviarCambioNombreUsuarioAsync(
            string correo, string usuarioAntiguo, string usuarioNuevo, string nombre, CancellationToken ct = default)
            => Task.CompletedTask;
    }

}

