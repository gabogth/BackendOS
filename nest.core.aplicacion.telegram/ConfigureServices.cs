using Microsoft.Extensions.DependencyInjection;
using nest.core.aplicacion.telegram.Menus.Commands;
using nest.core.aplicacion.telegram.Services;

namespace nest.core.aplicacion.telegram;

public static class ConfigureServices
{
    public static IServiceCollection ConfigureTelegram(this IServiceCollection services)
    {
        services.AddHttpClient("telegramService", client =>
        {
            client.BaseAddress = new Uri("https://api.telegram.org/");
        });
        services.AddTransient<ITelegramMenuService, TelegramMenuService>();
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(EnviarMenuPrincipalCommand).Assembly));
        return services;
    }
}
