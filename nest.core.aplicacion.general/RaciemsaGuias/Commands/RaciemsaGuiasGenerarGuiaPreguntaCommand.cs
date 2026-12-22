using MediatR;

namespace nest.core.aplicacion.general.RaciemsaGuias.Commands;

public sealed record RaciemsaGuiasGenerarGuiaPreguntaCommand(long ChatId) : IRequest<Unit>;
