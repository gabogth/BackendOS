namespace nest.core.dominio.Telegram;

public interface ITelegramFotoRepository
{
    Task<byte[]> ObtenerAsync(string fileId, CancellationToken ct = default);
}
