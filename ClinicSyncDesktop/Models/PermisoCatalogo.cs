namespace ClinicSyncDesktop.Models;

public sealed class PermisoCatalogo
{
    public string Codigo { get; set; } = string.Empty;
    public string Modulo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public List<string> Requiere { get; set; } = [];
}
