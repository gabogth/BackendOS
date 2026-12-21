using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using nest.core.aplicacion.telegram.Models;

namespace nest.core.aplicacion.telegram.Services;

public class TelegramMenuService : ITelegramMenuService
{
    private readonly HttpClient httpClient;
    private readonly IConfiguration config;
    public TelegramMenuService(IConfiguration config, IHttpClientFactory clientFactory)
    {
        this.httpClient = clientFactory.CreateClient("telegramService");
        this.config = config;
    }
    public async Task EnviarMenuPrincipalAsync(long chatId, CancellationToken ct = default)
    {
        var botToken = config["Telegram:BotToken"];
        if (string.IsNullOrWhiteSpace(botToken))
            throw new InvalidOperationException("Falta Telegram:BotToken");

        var payload = new TelegramSendReplyKeyboardRequest(
            chatId,
            "¿Qué deseas hacer?",
            new ReplyKeyboardMarkup(
            [
                [new KeyboardButton("Solicitar turno")],
                [new KeyboardButton("Generar guía")]
            ]));

        using var response = await httpClient.PostAsJsonAsync($"/bot{botToken}/sendMessage", payload, ct);
        response.EnsureSuccessStatusCode();
    }
}
