using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace nest.core.dominio.General.Telegram
{
    public sealed record TelegramUpdateDto(
        [property: JsonPropertyName("update_id")] long UpdateId,
        [property: JsonPropertyName("message")] TelegramMessageDto? Message,
        [property: JsonPropertyName("edited_message")] TelegramMessageDto? EditedMessage
    );
}
