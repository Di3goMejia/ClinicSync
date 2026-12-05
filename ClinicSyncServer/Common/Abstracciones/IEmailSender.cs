namespace ClinicSyncServer.Common.Abstracciones
{
    /// <summary>
    /// IEmailSender define la interfaz de la clase encargada de enviar los correos 
    /// transaccionales (activar/desactivar cuenta, primer login, etc.)
    /// </summary>
    public interface IEmailSender
    {
        public Task EnviarActivacionAsync(string correo, string nombre, string token, CancellationToken ct = default);
        public Task EnviarRestablecimientoAsync(string correo, string token, CancellationToken ct = default);
        public Task EnviarDesactivacionAsync(string correo, string nombre, CancellationToken ct = default);
        public Task EnviarReactivacionAsync(string correo, string nombre, CancellationToken ct = default);
        public Task EnviarCambioCorreoLoginAsync(string correoAntiguo, string correoNuevo, string nombre, CancellationToken ct = default);
        public Task EnviarCambioNombreUsuarioAsync(string correo, string usuarioAntiguo, string usuarioNuevo, string nombre, CancellationToken ct = default);
    }
}
