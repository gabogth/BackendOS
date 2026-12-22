using Amazon.DynamoDBv2;
using Amazon.Textract;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using nest.core.dominio.Telegram;
using nest.core.dominio.Textract;

namespace nest.core.infraestructura.telegram;

public static class ConfigureServices
{
    public static IServiceCollection ConfigureTelegramInfrastructure(this IServiceCollection services)
    {
        services.TryAddSingleton<IAmazonDynamoDB>(_ => new AmazonDynamoDBClient());
        services.TryAddSingleton<IAmazonTextract>(_ => new AmazonTextractClient());
        services.AddTransient<ITextractRepository, TextractRepository>();
        services.AddTransient<ITelegramFotoRepository, TelegramFotoRepository>();
        services.AddTransient<IConversacionTelegramRepository, ConversacionTelegramRepository>();
        return services;
    }
}
