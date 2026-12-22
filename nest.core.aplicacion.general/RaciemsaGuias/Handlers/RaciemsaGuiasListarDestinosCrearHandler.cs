using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using nest.core.aplicacion.general.RaciemsaGuias.Commands;
using nest.core.dominio.Telegram;
using System.Text;
using System.Text.Json;

namespace nest.core.aplicacion.general.Sexos.Handlers
{
    public class RaciemsaGuiasListarDestinosCrearHandler : IRequestHandler<RaciemsaGuiasListarDestinosCrearCommand, Unit>
    {
        private readonly ILogger<RaciemsaGuiasListarDestinosCrearHandler> logger;
        private readonly HttpClient httpClient;
        private readonly IConfiguration configuration;
        private readonly IQuestionRepository questionRepository;
        private readonly IConversacionTelegramRepository conversacionTelegramRepository;

        public RaciemsaGuiasListarDestinosCrearHandler(
            ILogger<RaciemsaGuiasListarDestinosCrearHandler> logger, 
            IHttpClientFactory httpClientFactory, 
            IConfiguration configuration,
            IQuestionRepository questionRepository,
            IConversacionTelegramRepository conversacionTelegramRepository)
        {
            this.logger = logger;
            this.httpClient = httpClientFactory.CreateClient("googleForms");
            this.configuration = configuration;
            this.questionRepository = questionRepository;
            this.conversacionTelegramRepository = conversacionTelegramRepository;
        }

        public async Task<Unit> Handle(RaciemsaGuiasListarDestinosCrearCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await conversacionTelegramRepository.GuardarAsync(new ConversacionTelegram(request.ChatId.ToString(), request.ChatId.ToString(), "Solicitar turno", "TURNOS", DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds()), cancellationToken);
                var response = await httpClient.GetAsync(this.configuration["RaciemsaGuias:LocalesForm"]);
                var responseString = await response.Content.ReadAsStringAsync();
                //var opciones = ExtraerOpciones(responseString, 411177078);
                var opciones = ExtraerOpciones(responseString, 1621173053);
                if (opciones == null)
                    opciones = new List<string>();
                opciones.Add("Cancelar");
                await this.questionRepository.AskQuestion(request.ChatId, "Selecciona un destino:", opciones, cancellationToken);
                return Unit.Value;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw;
            }
        }

        public static List<string> ExtraerOpciones(string html, long entryId)
        {
            const string marker = "var FB_PUBLIC_LOAD_DATA_";

            int index = html.IndexOf(marker, StringComparison.Ordinal);

            if (index < 0)
                throw new InvalidOperationException("No se encontró FB_PUBLIC_LOAD_DATA_.");

            int equals = html.IndexOf('=', index + marker.Length);

            if (equals < 0)
                throw new InvalidOperationException("Formato de formulario inválido.");

            var bytes = Encoding.UTF8.GetBytes(html[(equals + 1)..].TrimStart());

            var reader = new Utf8JsonReader(bytes);

            using var document = JsonDocument.ParseValue(ref reader);

            // Preguntas del formulario
            var preguntas = document.RootElement[1][1];

            foreach (var pregunta in preguntas.EnumerateArray())
            {
                if (pregunta.ValueKind != JsonValueKind.Array ||
                    pregunta.GetArrayLength() <= 4 ||
                    pregunta[4].ValueKind != JsonValueKind.Array)
                    continue;

                foreach (var entrada in pregunta[4].EnumerateArray())
                {
                    if (entrada.ValueKind != JsonValueKind.Array ||
                        entrada.GetArrayLength() < 2 ||
                        entrada[0].ValueKind != JsonValueKind.Number ||
                        !entrada[0].TryGetInt64(out long id) ||
                        id != entryId ||
                        entrada[1].ValueKind != JsonValueKind.Array)
                        continue;

                    var opciones = new List<string>();

                    foreach (var opcion in entrada[1].EnumerateArray())
                    {
                        if (opcion.ValueKind == JsonValueKind.Array &&
                            opcion.GetArrayLength() > 0 &&
                            opcion[0].ValueKind == JsonValueKind.String)
                        {
                            opciones.Add(opcion[0].GetString()!);
                        }
                    }

                    return opciones;
                }
            }

            throw new KeyNotFoundException($"No se encontró entry.{entryId}.");
        }
    }
}
