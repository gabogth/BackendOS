using MediatR;

namespace nest.core.aplicacion.general.RaciemsaGuias.Commands;

public sealed record RaciemsaGuiasFotoRecibidaCommand(long ChatId, string FileId) : IRequest<Unit>;
