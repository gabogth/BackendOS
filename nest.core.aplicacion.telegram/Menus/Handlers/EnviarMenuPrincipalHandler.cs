using MediatR;
using nest.core.aplicacion.telegram.Menus.Commands;
using nest.core.aplicacion.telegram.Services;

namespace nest.core.aplicacion.telegram.Menus.Handlers;

public sealed class EnviarMenuPrincipalHandler(ITelegramMenuService service)
    : IRequestHandler<EnviarMenuPrincipalCommand, Unit>
{
    public async Task<Unit> Handle(EnviarMenuPrincipalCommand request, CancellationToken cancellationToken)
    {
        await service.EnviarMenuPrincipalAsync(request.ChatId, cancellationToken);
        return Unit.Value;
    }
}
