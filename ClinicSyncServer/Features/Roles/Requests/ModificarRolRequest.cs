using System.ComponentModel.DataAnnotations;

namespace ClinicSyncServer.Features.Roles.Requests;

public sealed record ModificarRolRequest(
    [property: Required(ErrorMessage = "El nombre es obligatorio.")]
    [property: StringLength(50, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 50 caracteres.")]
    string Nombre,

    [property: StringLength(200, ErrorMessage = "La descripción no puede superar los 200 caracteres.")]
    string? Descripcion,

    IReadOnlyList<string>? Permisos = null)
{
    public string Codigo { get; init; } = string.Empty;
}
