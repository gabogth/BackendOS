using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using nest.core.aplicacion.general.RaciemsaGuias.Commands;

namespace nest.core.aplicacion.general.RaciemsaGuias.Handlers
{
    public class RaciemsaGuiasTurnoCrearHandler : IRequestHandler<RaciemsaGuiasTurnoCrearCommand, Unit>
    {
        private readonly ILogger<RaciemsaGuiasTurnoCrearHandler> logger;
        private readonly HttpClient httpClient;
        private readonly IConfiguration configuration;

        public RaciemsaGuiasTurnoCrearHandler(ILogger<RaciemsaGuiasTurnoCrearHandler> logger, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            this.logger = logger;
            this.httpClient = httpClientFactory.CreateClient("googleForms");
            this.configuration = configuration;
        }

        public async Task<Unit> Handle(RaciemsaGuiasTurnoCrearCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var payload = new Dictionary<string, string>
                {
                    { "entry.2002420053", "franmil.ventas@gmail.com" },
                    { "entry.903564054", "20614664771" },
                    { "entry.1801519183", "FRANMIL.E.I.R.L." },
                    { "entry.1707488741", "FRANCISCO PERCY RODRIGUEZ HUARACHA" },
                    { "entry.1824401421", "H29302624" },
                    { "entry.2047630595", "ATA-776" },
                    { "entry.2105021315", "M5B-983" },
                    { "entry.198230132", "750/18" },
                    { "entry.287534949", "943732813" },
                    { "entry.1299576088", "943732813" },
                    { "entry.411177078", request.Destino }
                };

                using var content = new FormUrlEncodedContent(payload);
                using var response = await httpClient.PostAsync(this.configuration["RaciemsaGuias:LocalesFormResponse"], content, cancellationToken);
                response.EnsureSuccessStatusCode();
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
