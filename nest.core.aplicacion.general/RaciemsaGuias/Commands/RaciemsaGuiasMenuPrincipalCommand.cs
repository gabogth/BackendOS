using MediatR;

namespace nest.core.aplicacion.general.RaciemsaGuias.Commands
{
    public sealed record RaciemsaGuiasMenuPrincipalCommand(long ChatId) : IRequest<Unit>;
}
