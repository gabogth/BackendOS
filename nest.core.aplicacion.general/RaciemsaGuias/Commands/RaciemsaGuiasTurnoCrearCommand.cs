using MediatR;
using nest.core.dominio.General.Telegram;

namespace nest.core.aplicacion.general.RaciemsaGuias.Commands
{
    public sealed record RaciemsaGuiasTurnoCrearCommand(
        string Destino
    ) : IRequest<Unit>;
}
