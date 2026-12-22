using MediatR;
using nest.core.dominio.Telegram;

namespace nest.core.aplicacion.general.RaciemsaGuias.Commands
{
    public sealed record RaciemsaGuiasDatosChatCommand(
        long ChatId
    ) : IRequest<ConversacionTelegram?>;
}
