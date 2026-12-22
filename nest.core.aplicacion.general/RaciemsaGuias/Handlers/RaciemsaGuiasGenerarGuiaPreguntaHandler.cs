using MediatR;
using nest.core.aplicacion.general.RaciemsaGuias.Commands;
using nest.core.dominio.Telegram;
using nest.core.infraestructura.telegram;

namespace nest.core.aplicacion.general.RaciemsaGuias.Handlers;

public sealed class RaciemsaGuiasGenerarGuiaPreguntaHandler(
    IConversacionTelegramRepository conversaciones,
    IQuestionRepository mensajes) : IRequestHandler<RaciemsaGuiasGenerarGuiaPreguntaCommand, Unit>
{
    public async Task<Unit> Handle(RaciemsaGuiasGenerarGuiaPreguntaCommand request, CancellationToken cancellationToken)
    {
        await conversaciones.GuardarAsync(new ConversacionTelegram(request.ChatId.ToString(), request.ChatId.ToString(), "Generar guía", "GUIAS", DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds()), cancellationToken);
        await mensajes.ShowMessage(request.ChatId, "Toma la foto de la guia, trata de que salga con la mejor calidad posible, y centrada.", cancellationToken);
        return Unit.Value;
    }
}
