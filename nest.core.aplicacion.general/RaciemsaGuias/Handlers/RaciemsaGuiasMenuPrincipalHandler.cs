using MediatR;
using Microsoft.Extensions.Configuration;
using nest.core.aplicacion.general.RaciemsaGuias.Commands;
using nest.core.dominio.Telegram;

namespace nest.core.aplicacion.general.RaciemsaGuias.Handlers
{
    public class RaciemsaGuiasMenuPrincipalHandler : IRequestHandler<RaciemsaGuiasMenuPrincipalCommand, Unit>
    {
        private readonly IQuestionRepository service;
        public RaciemsaGuiasMenuPrincipalHandler(IConfiguration config, IHttpClientFactory clientFactory, IQuestionRepository service)
        {
            this.service = service;
        }
        public async Task<Unit> Handle(RaciemsaGuiasMenuPrincipalCommand request, CancellationToken cancellationToken)
        {
            await this.service.AskQuestion(
                request.ChatId,
                "¿Qué deseas hacer?",
                new List<string> { "Solicitar turno", "Generar guía" },
                cancellationToken
            );
            return Unit.Value;
        }
    }
}
