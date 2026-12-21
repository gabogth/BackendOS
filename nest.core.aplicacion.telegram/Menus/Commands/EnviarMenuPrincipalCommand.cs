using MediatR;

namespace nest.core.aplicacion.telegram.Menus.Commands;

public sealed record EnviarMenuPrincipalCommand(long ChatId) : IRequest<Unit>;
