using Amazon.Textract;
using Amazon.Textract.Model;
using nest.core.dominio.Textract;
using TextractQuery = Amazon.Textract.Model.Query;

namespace nest.core.infraestructura.telegram;

public sealed class TextractRepository(IAmazonTextract textract) : ITextractRepository
{
    public async Task<List<PreguntaDocumento>> ConsultarAsync(
        byte[] imagen, IReadOnlyList<PreguntaDocumento> preguntas, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(imagen);
        ArgumentNullException.ThrowIfNull(preguntas);
        if (imagen.Length == 0 || imagen.Length > 5 * 1024 * 1024)
            throw new ArgumentException("La imagen debe contener entre 1 byte y 5 MB.", nameof(imagen));

        var resultado = preguntas.Select(p => p with { Respuesta = null }).ToList();
        if (resultado.Any(p => string.IsNullOrWhiteSpace(p.Pregunta)))
            throw new ArgumentException("Cada pregunta debe tener texto.", nameof(preguntas));

        // AnalyzeDocument admite hasta 15 consultas por página en operaciones síncronas.
        for (int inicio = 0; inicio < resultado.Count; inicio += 15)
        {
            int cantidad = Math.Min(15, resultado.Count - inicio);
            var consultas = Enumerable.Range(0, cantidad).Select(i => new TextractQuery
            {
                Text = resultado[inicio + i].Pregunta,
                Alias = $"q{i}"
            }).ToList();

            using var bytes = new MemoryStream(imagen, writable: false);
            var response = await textract.AnalyzeDocumentAsync(new AnalyzeDocumentRequest
            {
                Document = new Document { Bytes = bytes },
                FeatureTypes = ["QUERIES"],
                QueriesConfig = new QueriesConfig { Queries = consultas }
            }, ct);

            var blocks = response.Blocks ?? new List<Block>();
            var porId = blocks.Where(b => !string.IsNullOrEmpty(b.Id)).ToDictionary(b => b.Id);
            foreach (var pregunta in blocks.Where(b => b.BlockType?.Value == "QUERY" && b.Query?.Alias is not null))
            {
                var alias = pregunta.Query.Alias;
                int indice = consultas.FindIndex(q => q.Alias == alias);
                if (indice < 0 || pregunta.Relationships is null)
                    continue;

                var mejor = pregunta.Relationships
                    .Where(r => r.Type?.Value == "ANSWER" && r.Ids is not null)
                    .SelectMany(r => r.Ids)
                    .Where(porId.ContainsKey)
                    .Select(id => porId[id])
                    .Where(b => b.BlockType?.Value == "QUERY_RESULT" && !string.IsNullOrWhiteSpace(b.Text))
                    .OrderByDescending(b => b.Confidence ?? 0)
                    .FirstOrDefault();

                resultado[inicio + indice] = resultado[inicio + indice] with { Respuesta = mejor?.Text };
            }
        }

        return resultado;
    }
}
