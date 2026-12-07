namespace ClinicSyncDesktop.Models
{
    public class PacienteOpcion
    {
        public int IdPaciente { get; set; }
        public string Nombres { get; set; } = "";
        public string Apellidos { get; set; } = "";
        public bool Activo { get; set; }

        public string NombreCompleto => $"{Nombres} {Apellidos}".Trim();
    }
}