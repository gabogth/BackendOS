namespace nest.core.aplicacion.telegram.Services;

public interface ITelegramMenuService
{
    Task EnviarMenuPrincipalAsync(long chatId, CancellationToken ct = default);
}
