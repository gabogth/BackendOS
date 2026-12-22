using MediatR;
using Microsoft.Extensions.Configuration;
using nest.core.aplicacion.general.RaciemsaGuias.Commands;
using nest.core.dominio.Telegram;
using nest.core.infraestructura.telegram;

namespace nest.core.aplicacion.general.RaciemsaGuias.Handlers
{
    public class RaciemsaGuiasMenuPrincipalHandler : IRequestHandler<RaciemsaGuiasMenuPrincipalCommand, Unit>
    {
        private readonly IQuestionRepository service;
        private readonly IConversacionTelegramRepository conversacionTelegramRepository;
        public RaciemsaGuiasMenuPrincipalHandler(IConfiguration config, IHttpClientFactory clientFactory, IQuestionRepository service, IConversacionTelegramRepository conversacionTelegramRepository)
        {
            this.service = service;
            this.conversacionTelegramRepository = conversacionTelegramRepository;
        }
        public async Task<Unit> Handle(RaciemsaGuiasMenuPrincipalCommand request, CancellationToken cancellationToken)
        {
            await conversacionTelegramRepository.EliminarAsync(request.ChatId, request.ChatId.ToString());
            await this.service.AskQuestion(
                request.ChatId,
                "¿Qué deseas hacer?",
                new List<string> { "Solicitar turno", "Generar guía", "Cancelar" },
                cancellationToken
            );
            return Unit.Value;
        }
    }
}
