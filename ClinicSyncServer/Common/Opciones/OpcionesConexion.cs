namespace ClinicSyncServer.Common.Opciones
{
    public class OpcionesConexion
    {
        public string Clinica { get; set; } = string.Empty;
        public int MaxPoolSize { get; set; } = 20;
        public int ConnectTimeoutSeconds { get; set; } = 15;
    }
}
