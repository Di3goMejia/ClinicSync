using System.Data;
using System.Text.Json;
using ClinicSyncServer.Common.Data;
using ClinicSyncServer.Features.Finanzas.Requests;
using ClinicSyncServer.Features.Finanzas.Responses;
using Dapper;

namespace ClinicSyncServer.Features.Finanzas.Data;

public sealed class FinanzasRepository(SqlConnectionFactory factory)
{
    public async Task<IEnumerable<dynamic>> ObtenerTratamientosDisponiblesAsync(int idPaciente, DateTime fecha, CancellationToken ct)
        => await QueryAsync("api.usp_Finanzas_TratamientosDisponibles", new { IdPaciente = idPaciente, Fecha = fecha.Date }, ct);

    public async Task<IEnumerable<dynamic>> ListarMaterialesAsync(CancellationToken ct)
        => await QueryAsync("api.usp_Finanzas_Materiales", null, ct);

    public async Task<IEnumerable<dynamic>> ListarIngresosAsync(CancellationToken ct)
        => await QueryAsync("api.usp_Finanzas_Ingresos_Listar", null, ct);

    public async Task<int> CrearIngresoAsync(CrearIngresoRequest request, int idUsuario, CancellationToken ct)
    {
        await using var db = factory.Crear();
        await db.OpenAsync(ct);
        return await db.ExecuteScalarAsync<int>(new CommandDefinition(
            "api.usp_Finanzas_Ingreso_CrearDesdeVisita",
            new
            {
                request.IdPaciente,
                request.Fecha,
                request.MedioPago,
                request.Descuento,
                IdUsuario = idUsuario,
                TratamientosJson = JsonSerializer.Serialize(request.IdsTratamientosVisita),
                MaterialesJson = JsonSerializer.Serialize(request.Materiales)
            }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }

    public async Task<IEnumerable<TratamientoIngresoResponse>> ListarTratamientosCatalogoAsync(CancellationToken ct)
    {
        await using var db = factory.Crear();
        await db.OpenAsync(ct);

        var tratamientos = await db.QueryAsync<Tratamientos.Tratamiento>(
            new CommandDefinition(
                "api.usp_Tratamientos_Listar",
                new { Activo = true },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct
            )
        );

        return tratamientos.Select(
            tr => new TratamientoIngresoResponse()
            {
                IdTratamiento = tr.IdTratamiento,
                Nombre = tr.Nombre,
                Precio = tr.Precio,
                Cantidad = 1
            }
        );;
    }

    public async Task<IngresoDetalleResponse?> ObtenerIngresoAsync(int idIngreso, CancellationToken ct)
    {
        await using var db = factory.Crear();
        await db.OpenAsync(ct);

        using var resultado = await db.QueryMultipleAsync(
            new CommandDefinition(
                "api.usp_Finanzas_Ingreso_Obtener", 
                new { IdIngreso = idIngreso },
                commandType: CommandType.StoredProcedure, 
                cancellationToken: ct
            )
        );
        
        var ingreso = await resultado.ReadFirstOrDefaultAsync<IngresoDetalleResponse>();
        if (ingreso is null) 
            return null;
        
        ingreso.Tratamientos = 
            (await resultado.ReadAsync<TratamientoIngresoResponse>()).ToList();
        ingreso.Materiales = 
            (await resultado.ReadAsync<MaterialDetalleResponse>()).ToList();
        
        return ingreso;
    }

    public async Task ActualizarIngresoAsync(int idIngreso, EditarIngresoRequest request, int idUsuario, CancellationToken ct)
    {
        await using var db = factory.Crear();
        await db.OpenAsync(ct);

        var esIngresoDeVisita = await db.ExecuteScalarAsync<int>(
            new CommandDefinition(
                "api.usp_Finanzas_Ingresos_EsIngresoDeVisita",
                new { IdIngreso = idIngreso },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct
            )
        );
        
        var procedimiento = esIngresoDeVisita == 1
            ? "api.usp_Finanzas_Ingreso_EditarDesdeVisita"
            : "api.usp_Finanzas_Ingreso_Editar";
        
        await db.ExecuteAsync(
            new CommandDefinition(
                procedimiento, 
                new {
                    IdIngreso = idIngreso, 
                    request.IdPaciente, 
                    request.Fecha, 
                    request.MedioPago,
                    request.Descuento, 
                    request.Activo, 
                    IdUsuario = idUsuario,
                    TratamientosJson = 
                        JsonSerializer.Serialize(request.IdsTratamientos),
                    MaterialesJson = 
                        request.Materiales is null ? null : JsonSerializer.Serialize(request.Materiales)
                }, 
                commandType: CommandType.StoredProcedure, 
                cancellationToken: ct
            )
        );
    }

    public async Task<IEnumerable<PeriodoResumenResponse>> ObtenerResumenPorPeriodoAsync(DateOnly? desde, DateOnly hasta, Agrupacion agrupacion, CancellationToken ct)
        => await QueryAsync<PeriodoResumenResponse>("api.usp_Finanzas_ResumenPorPeriodo", new { Desde = desde, Hasta = hasta, Agrupacion = agrupacion.ToString().ToUpperInvariant() }, ct);

    public async Task<IEnumerable<MovimientoResumenResponse>> ObtenerResumenMovimientoAsync(DateOnly? desde, DateOnly hasta, CancellationToken ct)
        => await QueryAsync<MovimientoResumenResponse>("api.usp_Finanzas_ResumenMovimiento", new { Desde = desde, Hasta = hasta }, ct);

    private async Task<IEnumerable<dynamic>> QueryAsync(string procedure, object? parameters, CancellationToken ct)
    {
        await using var db = factory.Crear();
        await db.OpenAsync(ct);

        return await db.QueryAsync(
            new CommandDefinition(
                procedure, 
                parameters, 
                commandType: CommandType.StoredProcedure, 
                cancellationToken: ct
            )
        );
    }

    private async Task<IEnumerable<T>> QueryAsync<T>(string procedure, object parameters, CancellationToken ct)
    {
        await using var db = factory.Crear();
        await db.OpenAsync(ct);

        return await db.QueryAsync<T>(
            new CommandDefinition(
                procedure, 
                parameters, 
                commandType: CommandType.StoredProcedure, 
                cancellationToken: ct
            )
        );
    }
}
