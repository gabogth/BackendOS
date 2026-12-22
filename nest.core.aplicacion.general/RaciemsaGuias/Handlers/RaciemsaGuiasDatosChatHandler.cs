using MediatR;
using nest.core.aplicacion.general.RaciemsaGuias.Commands;
using nest.core.dominio.Telegram;

namespace nest.core.aplicacion.general.Sexos.Handlers;

public sealed class RaciemsaGuiasDatosChatHandler(IConversacionTelegramRepository conversation)
    : IRequestHandler<RaciemsaGuiasDatosChatCommand, ConversacionTelegram?>
{
    public Task<ConversacionTelegram?> Handle(RaciemsaGuiasDatosChatCommand request, CancellationToken cancellationToken)
    {
        return conversation.ObtenerPorChatIdAsync(request.ChatId, cancellationToken);
    }
}
