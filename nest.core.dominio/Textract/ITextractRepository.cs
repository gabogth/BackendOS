namespace nest.core.dominio.Textract;

public interface ITextractRepository
{
    Task<List<PreguntaDocumento>> ConsultarAsync(
        byte[] imagen, IReadOnlyList<PreguntaDocumento> preguntas, CancellationToken ct = default);
}
