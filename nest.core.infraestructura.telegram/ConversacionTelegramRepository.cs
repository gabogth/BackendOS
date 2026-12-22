#nullable enable annotations

using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using nest.core.dominio.Telegram;
using System.Globalization;

namespace nest.core.infraestructura.telegram;

public sealed class ConversacionTelegramRepository : IConversacionTelegramRepository
{
    private readonly IAmazonDynamoDB dynamo;
    private readonly string tableName;

    public ConversacionTelegramRepository(IAmazonDynamoDB dynamo)
    {
        this.dynamo = dynamo;
        tableName = Environment.GetEnvironmentVariable("RACIEMSA_TELEGRAM_CONVERSATION_TABLE_NAME")
            ?? throw new InvalidOperationException("Falta RACIEMSA_TELEGRAM_CONVERSATION_TABLE_NAME");
    }

    public async Task GuardarAsync(ConversacionTelegram conversacion, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(conversacion);
        ArgumentNullException.ThrowIfNull(conversacion.UltimoSeleccionado);
        ArgumentNullException.ThrowIfNull(conversacion.Proceso);
        conversacion.Ttl = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds();

        var item = Clave(conversacion.ChatId, conversacion.Sk);
        item["ultimo_seleccionado"] = new AttributeValue { S = conversacion.UltimoSeleccionado };
        item["proceso"] = new AttributeValue { S = conversacion.Proceso };
        item["ttl"] = new AttributeValue { N = conversacion.Ttl.ToString(CultureInfo.InvariantCulture) };

        await dynamo.PutItemAsync(new PutItemRequest { TableName = tableName, Item = item }, ct);
    }

    public async Task<ConversacionTelegram?> ObtenerAsync(long chatId, string sk, CancellationToken ct = default)
    {
        var response = await dynamo.GetItemAsync(new GetItemRequest
        {
            TableName = tableName,
            Key = Clave(chatId.ToString(CultureInfo.InvariantCulture), sk),
            ConsistentRead = true
        }, ct);

        var item = response.Item;
        if (item is null || item.Count == 0)
            return null;

        long ttl = long.Parse(item["ttl"].N, CultureInfo.InvariantCulture);
        // DynamoDB elimina los elementos vencidos de forma asíncrona.
        if (ttl <= DateTimeOffset.UtcNow.ToUnixTimeSeconds())
            return null;

        return new ConversacionTelegram(item["id"].S, item["sk"].S, item["ultimo_seleccionado"].S, item["proceso"].S, ttl);
    }

    public async Task EliminarAsync(long chatId, string sk, CancellationToken ct = default)
    {
        await dynamo.DeleteItemAsync(new DeleteItemRequest
        {
            TableName = tableName,
            Key = Clave(chatId.ToString(CultureInfo.InvariantCulture), sk)
        }, ct);
    }

    public async Task<ConversacionTelegram?> ObtenerPorChatIdAsync(long chatId, CancellationToken ct = default)
    {
        var request = new QueryRequest
        {
            TableName = tableName,
            KeyConditionExpression = "#id = :id",
            ExpressionAttributeNames = new Dictionary<string, string> { ["#id"] = "id" },
            ExpressionAttributeValues = new Dictionary<string, AttributeValue>
            {
                [":id"] = new AttributeValue { S = chatId.ToString(CultureInfo.InvariantCulture) }
            },
            ConsistentRead = true
        };

        ConversacionTelegram? masReciente = null;
        long ahora = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        do
        {
            var response = await dynamo.QueryAsync(request, ct);
            if (response.Items is not null)
            {
                foreach (var item in response.Items)
                {
                    long ttl = long.Parse(item["ttl"].N, CultureInfo.InvariantCulture);
                    if (ttl <= ahora)
                        continue;

                    string sk = item["sk"].S;
                    if (masReciente is null || ttl > masReciente.Ttl ||
                        (ttl == masReciente.Ttl && string.CompareOrdinal(sk, masReciente.Sk) > 0))
                    {
                        masReciente = new ConversacionTelegram(
                            item["id"].S, sk, item["ultimo_seleccionado"].S, item["proceso"].S, ttl);
                    }
                }
            }

            request.ExclusiveStartKey = response.LastEvaluatedKey;
        }
        while (request.ExclusiveStartKey is not null && request.ExclusiveStartKey.Count > 0);

        return masReciente;
    }

    private static Dictionary<string, AttributeValue> Clave(string id, string sk)
    {
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(sk))
            throw new ArgumentException("id y sk son obligatorios.");

        return new()
        {
            ["id"] = new AttributeValue { S = id },
            ["sk"] = new AttributeValue { S = sk }
        };
    }
}
