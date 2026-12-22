using Amazon.DynamoDBv2;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using nest.core.dominio.Telegram;

namespace nest.core.infraestructura.telegram;

public static class ConfigureServices
{
    public static IServiceCollection ConfigureTelegramInfrastructure(this IServiceCollection services)
    {
        services.TryAddSingleton<IAmazonDynamoDB>(_ => new AmazonDynamoDBClient());
        services.AddTransient<IConversacionTelegramRepository, ConversacionTelegramRepository>();
        return services;
    }
}
