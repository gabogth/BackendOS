using MediatR;
using nest.core.aplicacion.general.RaciemsaGuias.Commands;
using nest.core.dominio.Telegram;
using nest.core.dominio.Textract;

namespace nest.core.aplicacion.general.RaciemsaGuias.Handlers;

public sealed class RaciemsaGuiasFotoRecibidaHandler(
    IQuestionRepository mensajes,
    ITelegramFotoRepository fotos,
    ITextractRepository textract) : IRequestHandler<RaciemsaGuiasFotoRecibidaCommand, Unit>
{
    public async Task<Unit> Handle(RaciemsaGuiasFotoRecibidaCommand request, CancellationToken cancellationToken)
    {
        byte[] imagen = await fotos.ObtenerAsync(request.FileId, cancellationToken);
        var preguntas = new List<PreguntaDocumento>
        {
            new("placa", "What is the vehicle license plate?"),
            new("conductor", "What is the driver's name?"),
            new("documento_conductor", "What is the driver's identification number?")
        };
        List<PreguntaDocumento> respuestas = await textract.ConsultarAsync(imagen, preguntas, cancellationToken);
        await mensajes.ShowMessage(request.ChatId, "Foto procesada.", cancellationToken);
        return Unit.Value;
    }
}
