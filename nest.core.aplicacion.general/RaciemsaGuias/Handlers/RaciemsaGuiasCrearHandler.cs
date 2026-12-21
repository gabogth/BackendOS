using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using nest.core.aplicacion.general.RaciemsaGuias.Commands;
using nest.core.dominio.General.Telegram;

namespace nest.core.aplicacion.general.Sexos.Handlers
{
    public class RaciemsaGuiasCrearHandler : IRequestHandler<RaciemsaGuiasCrearCommand, TelegramResponse>
    {
        private readonly ILogger<RaciemsaGuiasCrearHandler> logger;

        public RaciemsaGuiasCrearHandler(ILogger<RaciemsaGuiasCrearHandler> logger)
        {
            this.logger = logger;
        }

        public async Task<TelegramResponse> Handle(RaciemsaGuiasCrearCommand request, CancellationToken cancellationToken)
        {
            try
            {
                Console.WriteLine($"RECIVED: {request.Guia}");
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
    }
}
