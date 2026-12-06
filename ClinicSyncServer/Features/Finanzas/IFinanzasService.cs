using ClinicSyncServer.Features.Finanzas.Requests;
using ClinicSyncServer.Features.Finanzas.Responses;

namespace ClinicSyncServer.Features.Finanzas;

public interface IFinanzasService
{
    Task<IEnumerable<dynamic>> ObtenerTratamientosDisponiblesAsync(int idPaciente, DateTime fecha, CancellationToken ct = default);
    Task<IEnumerable<dynamic>> ListarMaterialesAsync(CancellationToken ct = default);
    Task<IEnumerable<dynamic>> ListarIngresosAsync(CancellationToken ct = default);
    Task<int> CrearIngresoAsync(CrearIngresoRequest request, int idUsuario, CancellationToken ct = default);
    Task<IEnumerable<TratamientoIngresoResponse>> ListarTratamientosCatalogoAsync(CancellationToken ct = default);
    Task<IngresoDetalleResponse?> ObtenerIngresoAsync(int idIngreso, CancellationToken ct = default);
    Task ActualizarIngresoAsync(int idIngreso, EditarIngresoRequest request, int idUsuario, CancellationToken ct = default);
    Task<ResumenResponse> ObtenerGraficoAsync(Periodo periodo, DateOnly? desde, DateOnly? hasta, CancellationToken ct = default);
    Task<IEnumerable<MovimientoResumenResponse>> ObtenerResumenAsync(Periodo periodo, DateOnly? desde, DateOnly? hasta, CancellationToken ct = default);
}
