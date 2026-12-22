#nullable enable annotations

using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using nest.core.dominio.Telegram;
using nest.core.dominio.Textract;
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
        if (!string.IsNullOrWhiteSpace(conversacion.FotoFileId))
            item["foto_file_id"] = new AttributeValue { S = conversacion.FotoFileId };
        if (conversacion.RespuestasFoto is not null)
            item["respuestas_foto"] = new AttributeValue
            {
                L = conversacion.RespuestasFoto.Select(PreguntaAtributo).ToList()
            };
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

        return DesdeItem(item, ttl);
    }

    public async Task EliminarAsync(long chatId, string sk, CancellationToken ct = default)
    {
        await dynamo.DeleteItemAsync(new DeleteItemRequest
        {
            TableName = tableName,
            Key = Clave(chatId.ToString(CultureInfo.InvariantCulture), sk)
        }, ct);
    }

    public async Task EliminarPorChatIdAsync(long chatId, CancellationToken ct = default)
    {
        var id = chatId.ToString(CultureInfo.InvariantCulture);
        var request = new QueryRequest
        {
            TableName = tableName,
            KeyConditionExpression = "#id = :id",
            ProjectionExpression = "#id, #sk",
            ExpressionAttributeNames = new Dictionary<string, string> { ["#id"] = "id", ["#sk"] = "sk" },
            ExpressionAttributeValues = new Dictionary<string, AttributeValue> { [":id"] = new() { S = id } },
            ConsistentRead = true
        };
        var claves = new List<Dictionary<string, AttributeValue>>();
        do
        {
            var response = await dynamo.QueryAsync(request, ct);
            if (response.Items is not null)
                foreach (var item in response.Items)
                    claves.Add(Clave(item["id"].S, item["sk"].S));
            request.ExclusiveStartKey = response.LastEvaluatedKey;
        }
        while (request.ExclusiveStartKey is not null && request.ExclusiveStartKey.Count > 0);

        foreach (var clave in claves)
            await dynamo.DeleteItemAsync(new DeleteItemRequest { TableName = tableName, Key = clave }, ct);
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
                        masReciente = DesdeItem(item, ttl);
                    }
                }
            }

            request.ExclusiveStartKey = response.LastEvaluatedKey;
        }
        while (request.ExclusiveStartKey is not null && request.ExclusiveStartKey.Count > 0);

        return masReciente;
    }

    private static ConversacionTelegram DesdeItem(Dictionary<string, AttributeValue> item, long ttl)
    {
        return new ConversacionTelegram(item["id"].S, item["sk"].S,
            item["ultimo_seleccionado"].S, item["proceso"].S, ttl)
        {
            FotoFileId = item.TryGetValue("foto_file_id", out var foto) ? foto.S : null,
            RespuestasFoto = item.TryGetValue("respuestas_foto", out var respuestas) && respuestas.L is not null
                ? respuestas.L.Select(r => new PreguntaDocumento(r.M["pregunta_id"].S, r.M["pregunta"].S,
                    r.M.TryGetValue("respuesta", out var respuesta) ? respuesta.S : null)).ToList()
                : null
        };
    }

    private static AttributeValue PreguntaAtributo(PreguntaDocumento pregunta)
    {
        var mapa = new Dictionary<string, AttributeValue>
        {
            ["pregunta_id"] = new() { S = pregunta.PreguntaId },
            ["pregunta"] = new() { S = pregunta.Pregunta }
        };
        if (pregunta.Respuesta is not null)
            mapa["respuesta"] = new AttributeValue { S = pregunta.Respuesta };
        return new AttributeValue { M = mapa };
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
