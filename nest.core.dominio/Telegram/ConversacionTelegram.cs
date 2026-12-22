using nest.core.dominio.Textract;

namespace nest.core.dominio.Telegram;

public class ConversacionTelegram
{
    public ConversacionTelegram(string chatId, string sk, string ultimoSeleccionado, string proceso, long ttl)
    {
        ChatId = chatId;
        Sk = sk;
        UltimoSeleccionado = ultimoSeleccionado;
        Proceso = proceso;
        Ttl = ttl;
    }

    public string ChatId { get; set; }
    public string Sk { get; set; }
    public string UltimoSeleccionado { get; set; }
    public string Proceso { get; set; }
    public string FotoFileId { get; set; }
    public List<PreguntaDocumento> RespuestasFoto { get; set; }
    public long Ttl { get; set; }
}
