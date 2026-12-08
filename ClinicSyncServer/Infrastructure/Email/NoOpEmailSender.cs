using ClinicSyncServer.Common.Abstracciones;

namespace ClinicSyncServer.Infrastructure.Email
{
    public class NoOpEmailSender : IEmailSender
    {
        public Task EnviarActivacionAsync(
            string correo,
            string nombre,
            string token,
            CancellationToken ct = default)
        {
            return Task.CompletedTask;
        }

        public Task EnviarDesactivacionAsync(
            string correo,
            string nombre,
            CancellationToken ct = default) => Task.CompletedTask;

        public Task EnviarReactivacionAsync(string correo, string nombre, CancellationToken ct = default) => Task.CompletedTask;

        public Task EnviarRestablecimientoAsync(
            string correo,
            string token,
            CancellationToken ct = default)
        {
            return Task.CompletedTask;
        }
    }
}

