using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace nest.core.dominio.General.Telegram
{
    public sealed record TelegramChatDto(
        [property: JsonPropertyName("id")] long Id
    );
}
