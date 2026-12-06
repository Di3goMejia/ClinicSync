namespace ClinicSyncServer.Features.Finanzas.Responses;

public sealed class IngresoDetalleResponse
{
    public int IdIngreso { get; set; }
    public int IdPaciente { get; set; }
    public string Paciente { get; set; } = "";
    public DateTime Fecha { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Descuento { get; set; }
    public decimal Total { get; set; }
    public string MedioPago { get; set; } = "";
    public bool Activo { get; set; }
    public List<MaterialDetalleResponse> Materiales { get; set; } = [];
    public List<TratamientoIngresoResponse> Tratamientos { get; set; } = [];
}

public sealed class MaterialDetalleResponse
{
    public int IdMaterial { get; set; }
    public string Nombre { get; set; } = "";
    public decimal Cantidad { get; set; }
}

public sealed class TratamientoIngresoResponse
{
    public int IdTratamientoVisita { get; set; }
    public int IdTratamiento { get; set; }
    public string Nombre { get; set; } = "";
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }
}

public sealed class ResumenResponse
{
    public decimal TotalIngresos { get; set; }
    public decimal TotalEgresos { get; set; }
    public decimal SaldoNeto { get; set; }
    public GraficoResumenResponse? Grafico { get; set; }
}

public sealed class GraficoResumenResponse
{
    public string Periodo { get; set; } = "";
    public string Agrupacion { get; set; } = "";
    public string Desde { get; set; } = "";
    public string Hasta { get; set; } = "";
    public IReadOnlyList<string> Etiquetas { get; set; } = [];
    public IReadOnlyList<decimal> Ingresos { get; set; } = [];
    public IReadOnlyList<decimal> Egresos { get; set; } = [];
}

public sealed record PeriodoResumenResponse(
    string Etiqueta,
    decimal Ingresos,
    decimal Egresos);

public sealed class MovimientoResumenResponse
{
    public DateTime Fecha { get; set; }
    public string Concepto { get; set; } = "";
    public string MedioPago { get; set; } = "";
    public decimal Monto { get; set; }
    public string Tipo { get; set; } = "";
}
