using ClinicSyncServer.Features.Notificaciones.Data;

namespace ClinicSyncServer.Features.Notificaciones;

public static class NotificacionesModule
{
    public static IServiceCollection AddNotificaciones(this IServiceCollection services)
    {
        services.AddScoped<NotificacionesRepository>();
        services.AddScoped<INotificacionesService, NotificacionesService>();
        return services;
    }

    public static WebApplication MapNotificacionesModule(this WebApplication app)
    {
        app.MapNotificacionesEndpoints();
        return app;
    }
}
