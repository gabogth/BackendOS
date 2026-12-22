using MediatR;
using Microsoft.AspNetCore.Mvc;
using nest.core.aplicacion.general.RaciemsaGuias.Commands;
using nest.core.dominio.General.Telegram;
using nest.core.security.Extensions;

namespace nest.core.security.Controllers.General
{
    [ApiController]
    [ApiExplorerSettings(GroupName = ConfigureEndpoints.EndpointsEnum.TELEGRAM)]
    [Route($"{ConfigureEndpoints.EndpointsEnum.TELEGRAM}/[controller]")]
    public class TelegramController : ControllerBase
    {
        private readonly ISender sender;
        private readonly IConfiguration configuration;
        public TelegramController(ISender sender, IConfiguration configuration)
        {
            this.sender = sender;
            this.configuration = configuration;
        }

        [HttpPost("telegram-webhook")]
        [ProducesResponseType(200)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> RecibirDesdeTelegram([FromBody] TelegramUpdateDto update, CancellationToken ct)
        {
            var expectedSecret = configuration["Telegram:WebhookSecret"];
            if (!string.IsNullOrWhiteSpace(expectedSecret))
            {
                var receivedSecret = Request.Headers["X-Telegram-Bot-Api-Secret-Token"].FirstOrDefault();
                if (!string.Equals(expectedSecret, receivedSecret, StringComparison.Ordinal))
                    return Unauthorized();
            }
            var message = update.Message ?? update.EditedMessage;
            var texto = message?.Text?.Trim();

            if (message is null || string.IsNullOrWhiteSpace(texto))
                return Ok();
            if (texto.Equals("hola", StringComparison.OrdinalIgnoreCase))
            {
                if (message.Chat is not null)
                    await sender.Send(new RaciemsaGuiasMenuPrincipalCommand(message.Chat.Id), ct);
                return Ok();
            } 
            else if (texto.Equals("Solicitar turno", StringComparison.OrdinalIgnoreCase))
            {
                if (message.Chat is not null)
                    await sender.Send(new RaciemsaGuiasListarDestinosCrearCommand(message.Chat.Id), ct);
                return Ok();
            }
            else if (texto.Equals("Cancelar", StringComparison.OrdinalIgnoreCase))
            {
                if (message.Chat is not null)
                    await sender.Send(new RaciemsaGuiasCancelarCommand(message.Chat.Id), ct);
                return Ok();
            }
            else if (texto.Equals("Generar guía", StringComparison.OrdinalIgnoreCase))
            {
                if (message.Chat is not null)
                    await sender.Send(new RaciemsaGuiasGenerarGuiaPreguntaCommand(message.Chat.Id), ct);
                return Ok();
            }
            else
            {
                RaciemsaGuiasDatosChatCommand command = new RaciemsaGuiasDatosChatCommand(message.Chat.Id);
                var response = await sender.Send(command, ct);
                if (response != null)
                {
                    if (response.UltimoSeleccionado.Equals("Solicitar turno", StringComparison.OrdinalIgnoreCase) &&
                        response.Proceso.Equals("TURNOS", StringComparison.OrdinalIgnoreCase))
                    {
                        await sender.Send(new RaciemsaGuiasTurnoCrearCommand(message.Chat.Id, texto), ct);
                        return Ok();
                    }
                    else if (response.UltimoSeleccionado.Equals("Generar guía", StringComparison.OrdinalIgnoreCase) &&
                        response.Proceso.Equals("GUIAS", StringComparison.OrdinalIgnoreCase))
                    {
                        await sender.Send(new RaciemsaGuiasTurnoCrearCommand(message.Chat.Id, texto), ct);
                        return Ok();
                    }
                }
            }

            
            Console.WriteLine($"RECIVED: {texto}");
            return Ok();
        }

    }
}
