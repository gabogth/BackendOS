using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using nest.core.aplicacion.general.RaciemsaGuias.Commands;
using nest.core.dominio.Telegram;
using nest.core.infraestructura.telegram;

namespace nest.core.aplicacion.general.RaciemsaGuias.Handlers
{
    public class RaciemsaGuiasTurnoCrearHandler : IRequestHandler<RaciemsaGuiasTurnoCrearCommand, Unit>
    {
        private readonly ILogger<RaciemsaGuiasTurnoCrearHandler> logger;
        private readonly HttpClient httpClient;
        private readonly IConfiguration configuration;
        private readonly IConversacionTelegramRepository conversacionTelegramRepository;
        private readonly IQuestionRepository service;

        public RaciemsaGuiasTurnoCrearHandler(ILogger<RaciemsaGuiasTurnoCrearHandler> logger, IHttpClientFactory httpClientFactory, IConfiguration configuration, IConversacionTelegramRepository conversacionTelegramRepository, IQuestionRepository service)
        {
            this.logger = logger;
            this.httpClient = httpClientFactory.CreateClient("googleForms");
            this.configuration = configuration;
            this.conversacionTelegramRepository = conversacionTelegramRepository;
            this.service = service;
        }

        public async Task<Unit> Handle(RaciemsaGuiasTurnoCrearCommand request, CancellationToken cancellationToken)
        {
            try
            {
                //var payload = new Dictionary<string, string>
                //{
                //    { "entry.2002420053", "franmil.ventas@gmail.com" },
                //    { "entry.903564054", "20614664771" },
                //    { "entry.1801519183", "FRANMIL.E.I.R.L." },
                //    { "entry.1707488741", "FRANCISCO PERCY RODRIGUEZ HUARACHA" },
                //    { "entry.1824401421", "H29302624" },
                //    { "entry.2047630595", "ATA-776" },
                //    { "entry.2105021315", "M5B-983" },
                //    { "entry.198230132", "750/18" },
                //    { "entry.287534949", "943732813" },
                //    { "entry.1299576088", "943732813" },
                //    { "entry.411177078", request.Destino }
                //};

                var payload = new Dictionary<string, string>
                {
                    { "entry.387995247", "franmil.ventas@gmail.com" },
                    { "entry.2143072209", "20614664771" },
                    { "entry.1797796404", "FRANMIL.E.I.R.L." },
                    { "entry.400006522", "FRANCISCO PERCY RODRIGUEZ HUARACHA" },
                    { "entry.279013573", "H29302624" },
                    { "entry.623417098", "ATA-776" },
                    { "entry.1559655934", "M5B-983" },
                    { "entry.1873618068", "750/18" },
                    { "entry.2098751803", "943732813" },
                    { "entry.1148867129", "943732813" },
                    { "entry.1621173053", request.Destino }
                };

                using var content = new FormUrlEncodedContent(payload);
                using var response = await httpClient.PostAsync(this.configuration["RaciemsaGuias:LocalesFormResponse"], content, cancellationToken);
                response.EnsureSuccessStatusCode();
                await this.service.ShowMessage(
                    request.ChatId,
                    "El turno ha sido creado exitosamente. Para ver tu turno revisa el correo de franmil.ventas@gmail.com",
                    cancellationToken
                );
                await conversacionTelegramRepository.EliminarAsync(request.ChatId, request.ChatId.ToString());
                return Unit.Value;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw;
            }
        }
    }
}
