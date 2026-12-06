using ClinicSyncServer.Features.Finanzas.Data;

namespace ClinicSyncServer.Features.Finanzas;

public static class FinanzasModule
{
    public static IServiceCollection AddFinanzas(this IServiceCollection services)
    {
        services.AddScoped<FinanzasRepository>();
        services.AddScoped<IFinanzasService, FinanzasService>();
        return services;
    }

    public static WebApplication MapFinanzasModule(this WebApplication app)
    {
        app.MapFinanzasEndpoints();
        return app;
    }
}
