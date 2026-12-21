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

        [HttpGet("{guia}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> RecibirDesdeTelegram([FromRoute] string guia, CancellationToken ct)
        {
            var command = new RaciemsaGuiasTurnoCrearCommand(guia);
            await sender.Send(command, ct);

            // Telegram requiere HTTP 200 para confirmar recepción
            return Ok();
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

            // Enviar el menú principal cuando el usuario inicia el bot.
            if (texto.Equals("hola", StringComparison.OrdinalIgnoreCase))
            {
                if (message.Chat is not null)
                    await sender.Send(new RaciemsaGuiasMenuPrincipalCommand(message.Chat.Id), ct);
                return Ok();
            }

            if (texto.Equals("Solicitar turno", StringComparison.OrdinalIgnoreCase))
            {
                if (message.Chat is not null)
                    await sender.Send(new RaciemsaGuiasListarDestinosCrearCommand(message.Chat.Id), ct);
                return Ok();
            }

            // 3. Ejecutar tu Command existente mediante MediatR
            //var command = new RaciemsaGuiasCrearCommand(texto);
            //await sender.Send(command, ct);

            Console.WriteLine($"RECIVED: {texto}");

            // Telegram requiere HTTP 200 para confirmar recepción
            return Ok();
        }

    }
}
