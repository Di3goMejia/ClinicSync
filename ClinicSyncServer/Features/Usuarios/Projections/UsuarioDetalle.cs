namespace ClinicSyncServer.Features.Usuarios.Projections
{
    public class UsuarioDetalle
    {
        public int IdUsuario { get; set; }
        public int IdEmpleado { get; set; }
        public string Identidad { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public DateOnly FechaNacimiento { get; set; }
        public char Genero { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string? CorreoContacto { get; set; }
        public string? ImagenPerfil { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string CorreoLogin { get; set; } = string.Empty;
        public int IdRol { get; set; }
        public string Estado { get; set; } = "PENDIENTE";
        public DateTime FechaRegistro { get; set; }
    }
}
