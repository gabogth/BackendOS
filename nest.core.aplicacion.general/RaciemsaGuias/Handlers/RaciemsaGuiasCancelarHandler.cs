using MediatR;
using nest.core.aplicacion.general.RaciemsaGuias.Commands;
using nest.core.dominio.Telegram;

namespace nest.core.aplicacion.general.RaciemsaGuias.Handlers;

public sealed class RaciemsaGuiasCancelarHandler(
    IConversacionTelegramRepository conversaciones,
    IQuestionRepository mensajes) : IRequestHandler<RaciemsaGuiasCancelarCommand, Unit>
{
    public async Task<Unit> Handle(RaciemsaGuiasCancelarCommand request, CancellationToken cancellationToken)
    {
        await conversaciones.EliminarAsync(request.ChatId, request.ChatId.ToString(), cancellationToken);
        await mensajes.ShowMessage(request.ChatId, "Proceso cancelado", cancellationToken);
        return Unit.Value;
    }
}
