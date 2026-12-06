namespace ClinicSyncServer.Features.Finanzas.Requests;

public sealed record MaterialConsumoRequest(
    int IdMaterial,
    string Nombre,
    decimal Cantidad);

public sealed record CrearIngresoRequest(
    int IdPaciente,
    DateTime Fecha,
    List<int> IdsTratamientosVisita,
    decimal Descuento,
    string MedioPago,
    List<MaterialConsumoRequest> Materiales);

public sealed record EditarIngresoRequest(
    int IdPaciente,
    DateTime Fecha,
    decimal Descuento,
    string MedioPago,
    bool Activo,
    List<int> IdsTratamientos,
    List<MaterialConsumoRequest>? Materiales = null);
