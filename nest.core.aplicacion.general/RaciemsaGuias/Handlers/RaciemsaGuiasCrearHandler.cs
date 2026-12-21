using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using nest.core.aplicacion.general.RaciemsaGuias.Commands;
using nest.core.dominio.General.Telegram;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace nest.core.aplicacion.general.Sexos.Handlers
{
    public class RaciemsaGuiasCrearHandler : IRequestHandler<RaciemsaGuiasCrearCommand, TelegramResponse>
    {
        private readonly ILogger<RaciemsaGuiasCrearHandler> logger;
        private readonly HttpClient httpClient;

        public RaciemsaGuiasCrearHandler(ILogger<RaciemsaGuiasCrearHandler> logger, IHttpClientFactory httpClientFactory)
        {
            this.logger = logger;
            this.httpClient = httpClientFactory.CreateClient("googleForms");
        }

        public async Task<TelegramResponse> Handle(RaciemsaGuiasCrearCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Console.WriteLine($"RECIVED: {request.Guia}");

                var response = await httpClient.GetAsync("/forms/d/e/1FAIpQLSennVD7jK6xRyHGBvnPu1IqJWT5t9ekeHgcrV2djWKdYVlAMQ/viewform");
                var responseString = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"RESPONSE STRING: {responseString}");
                List<string> opciones = ExtraerOpciones(responseString, 411177078);
                return new TelegramResponse
                {
                    Result = "HOLA",
                    Status = request.Guia
                };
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
