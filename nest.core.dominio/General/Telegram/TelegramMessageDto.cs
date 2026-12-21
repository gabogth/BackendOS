using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace nest.core.dominio.General.Telegram
{
    public sealed record TelegramMessageDto(
        [property: JsonPropertyName("message_id")] long MessageId,
        [property: JsonPropertyName("chat")] TelegramChatDto? Chat,
        [property: JsonPropertyName("text")] string? Text
    );
}
