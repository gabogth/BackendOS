#nullable enable annotations

namespace nest.core.dominio.Telegram;

public interface IConversacionTelegramRepository
{
    Task GuardarAsync(ConversacionTelegram conversacion, CancellationToken ct = default);
    Task<ConversacionTelegram?> ObtenerAsync(long chatId, string sk, CancellationToken ct = default);
    Task<ConversacionTelegram?> ObtenerPorChatIdAsync(long chatId, CancellationToken ct = default);
    Task EliminarAsync(long chatId, string sk, CancellationToken ct = default);
    Task EliminarPorChatIdAsync(long chatId, CancellationToken ct = default);
}
