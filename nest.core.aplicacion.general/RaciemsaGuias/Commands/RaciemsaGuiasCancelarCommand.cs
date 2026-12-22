using MediatR;

namespace nest.core.aplicacion.general.RaciemsaGuias.Commands;

public sealed record RaciemsaGuiasCancelarCommand(long ChatId) : IRequest<Unit>;
