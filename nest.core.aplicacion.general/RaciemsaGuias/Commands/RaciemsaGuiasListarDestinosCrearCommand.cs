using MediatR;

namespace nest.core.aplicacion.general.RaciemsaGuias.Commands
{
    public sealed record RaciemsaGuiasListarDestinosCrearCommand(
        long ChatId
    ) : IRequest<Unit>;
}
