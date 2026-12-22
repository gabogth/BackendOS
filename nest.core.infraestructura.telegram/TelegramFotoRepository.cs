using Microsoft.Extensions.Configuration;
using nest.core.dominio.Telegram;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace nest.core.infraestructura.telegram;

public sealed class TelegramFotoRepository(IHttpClientFactory clients, IConfiguration config) : ITelegramFotoRepository
{
    public async Task<byte[]> ObtenerAsync(string fileId, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileId);
        var token = config["Telegram:BotToken"];
        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidOperationException("Falta Telegram:BotToken");

        using var client = clients.CreateClient("telegramService");
        var file = await client.GetFromJsonAsync<RespuestaArchivo>(
            $"/bot{token}/getFile?file_id={Uri.EscapeDataString(fileId)}", ct);
        if (file?.Ok != true || string.IsNullOrWhiteSpace(file.Result?.FilePath))
            throw new InvalidOperationException("Telegram no devolvió la ruta de la foto.");

        return await client.GetByteArrayAsync($"/file/bot{token}/{file.Result.FilePath}", ct);
    }

    private sealed record RespuestaArchivo(
        [property: JsonPropertyName("ok")] bool Ok,
        [property: JsonPropertyName("result")] Archivo Result);

    private sealed record Archivo([property: JsonPropertyName("file_path")] string FilePath);
}
