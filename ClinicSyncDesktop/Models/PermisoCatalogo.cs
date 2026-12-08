namespace ClinicSyncDesktop.Models;

/// <summary>
/// 
/// </summary>
public sealed class PermisoCatalogo
{
    /// <summary>
    /// Gets or sets the codigo.
    /// </summary>
    /// <value>
    /// The codigo.
    /// </value>
    public string Codigo { get; set; } = string.Empty;
    /// <summary>
    /// Gets or sets the modulo.
    /// </summary>
    /// <value>
    /// The modulo.
    /// </value>
    public string Modulo { get; set; } = string.Empty;
    /// <summary>
    /// Gets or sets the nombre.
    /// </summary>
    /// <value>
    /// The nombre.
    /// </value>
    public string Nombre { get; set; } = string.Empty;
    /// <summary>
    /// Gets or sets the requiere.
    /// </summary>
    /// <value>
    /// The requiere.
    /// </value>
    public List<string> Requiere { get; set; } = [];
}
