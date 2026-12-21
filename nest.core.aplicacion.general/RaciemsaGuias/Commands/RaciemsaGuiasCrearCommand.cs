using MediatR;
using nest.core.dominio.General.Telegram;

namespace nest.core.aplicacion.general.RaciemsaGuias.Commands
{
    public sealed record RaciemsaGuiasCrearCommand(
        string Guia
    ) : IRequest<TelegramResponse>;
}
