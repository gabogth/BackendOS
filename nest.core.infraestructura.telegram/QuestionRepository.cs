using Microsoft.Extensions.Configuration;
using nest.core.dominio.Telegram;
using System.Net.Http.Json;

namespace nest.core.infraestructura.telegram
{
    public class QuestionRepository : IQuestionRepository
    {
        private readonly HttpClient httpClient;
        private readonly IConfiguration config;
        public QuestionRepository(IConfiguration config, IHttpClientFactory clientFactory)
        {
            this.httpClient = clientFactory.CreateClient("telegramService");
            this.config = config;
        }
        public async Task AskQuestion(long chatId, string tittle, List<string> questions, CancellationToken cancellationToken)
        {
            var botToken = config["Telegram:BotToken"];
            if (string.IsNullOrWhiteSpace(botToken))
                throw new InvalidOperationException("Falta Telegram:BotToken");

            IReadOnlyList<KeyboardButton> keyboardButtons = questions.Select(q => new KeyboardButton(q)).ToList();

            var payload = new TelegramSendReplyKeyboardRequest(
                chatId,
                tittle,
                new ReplyKeyboardMarkup([keyboardButtons], true, false)
            );

            using var response = await httpClient.PostAsJsonAsync($"/bot{botToken}/sendMessage", payload, cancellationToken);
            response.EnsureSuccessStatusCode();
        }

        public async Task ShowMessage(long chatId, string tittle, CancellationToken cancellationToken)
        {
            var botToken = config["Telegram:BotToken"];
            if (string.IsNullOrWhiteSpace(botToken))
                throw new InvalidOperationException("Falta Telegram:BotToken");

            var payload = new
            {
                chat_id = chatId,
                text = tittle,
                reply_markup = new { remove_keyboard = true }
            };

            using var response = await httpClient.PostAsJsonAsync($"/bot{botToken}/sendMessage", payload, cancellationToken);
            response.EnsureSuccessStatusCode();
        }
    }
}
