using System.Security.Cryptography;
using ClinicSyncServer.Common;
using ClinicSyncServer.Common.Seguridad;
using ClinicSyncServer.Features.Auth;
using ClinicSyncServer.Features.Permisos;
using ClinicSyncServer.Features.Sesiones;
using ClinicSyncServer.Features.Usuarios;
using ClinicSyncServer.Features.Roles;
using ClinicSyncServer.Features.Tratamientos;
using ClinicSyncServer.Features.Inventario;
using ClinicSyncServer.Features.Pacientes;
using ClinicSyncServer.Features.Expedientes;
using ClinicSyncServer.Features.Egresos;
using ClinicSyncServer.Features.Finanzas;
using ClinicSyncServer.Infrastructure;
using ClinicSyncServer.Infrastructure.Auth;
using ClinicSyncServer.Features.Agenda;
using ClinicSyncServer.Features.Notificaciones;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.RateLimiting;
using System.Globalization;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

if (args.Any(arg => string.Equals(
        arg,
        "--bootstrap-admin",
        StringComparison.OrdinalIgnoreCase)))
{
    Environment.Exit(await BootstrapAdminCli.EjecutarAsync(builder.Configuration));
}

builder.Services.AddAntiforgery();

// Limita el consumo por dirección IP para proteger la instancia y la base de datos.
builder.Services.AddRateLimiter(opciones =>
{
    opciones.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    opciones.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetFixedWindowLimiter(
            ObtenerClaveCliente(context),
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 120,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    opciones.AddPolicy("auth", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            $"auth:{ObtenerClaveCliente(context)}",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    opciones.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.Headers.RetryAfter = "60";
        await Results.Json(
            new
            {
                title = "Límite de solicitudes excedido.",
                status = StatusCodes.Status429TooManyRequests,
                detail = "Espere un momento antes de volver a intentarlo."
            },
            statusCode: StatusCodes.Status429TooManyRequests)
            .ExecuteAsync(context.HttpContext);
    };
});

/* Servicios */

// Errores estandarizados
builder.Services.AddProblemDetails(opciones =>
{
    opciones.CustomizeProblemDetails = ctx =>
    {
        ctx.ProblemDetails.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier;

        if (ctx.ProblemDetails is HttpValidationProblemDetails)
            ctx.ProblemDetails.Title = "Datos no válidos.";
    };
});

// Validación de parámetros de Minimal API
builder.Services.AddValidation();

builder.Services
    .AddInfraestructura(builder.Configuration)  // ConnectionOptions, SqlConnectionFactory, hasher, correo, Dapper
    .AddJwtAuth(builder.Configuration)          // JwtOptions, ITokenService, autenticación Bearer
    .AddPoliticasPermisos()                     // FallbackPolicy + una política por permiso
    .AddPermisos()
    .AddSesiones()
    .AddAuth()
    .AddUsuarios()
    .AddRoles()
    .AddTratamientos()
    .AddInventario()
    .AddPacientes()
    .AddExpedientes()
    .AddEgresos()
    .AddFinanzas()
    .AddNotificaciones()
    .AddAgenda();

builder.Services.Configure< Microsoft.AspNetCore.Http.Features.FormOptions>(
    opciones =>
    {
        // 10 MB más un margen adicional para la descripción.
        opciones.MultipartBodyLengthLimit =
            10 * 1024 * 1024 + 64 * 1024;
    });

var app = builder.Build();

/* Pipeline */

// Captura de errores.
app.UseMiddleware<ExceptionMiddleware>();

// Cultura para los mensajes de validación
var culturas = new[] { new CultureInfo("es-HN"), new CultureInfo("es") };
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("es-HN"),
    SupportedCultures = culturas,
    SupportedUICultures = culturas
});

app.UseHttpsRedirection();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

/* Endpoints */
app.MapAuth();
app.MapPermisos();
app.MapUsuarios();
app.MapRoles();
app.MapTratamientos();
app.MapInventario();
app.MapPacientesModule();
app.MapFinanzasModule();
app.MapExpedientesModule();
app.MapEgresosModule();
app.MapAgendaModule();
app.MapNotificacionesModule();
app.Run();

static string ObtenerClaveCliente(HttpContext context) =>
    context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

