using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace nest.core.dominio.General.Telegram
{
    public sealed record TelegramMessageDto(
        [property: JsonPropertyName("message_id")] long MessageId,
        [property: JsonPropertyName("chat")] TelegramChatDto? Chat,
        [property: JsonPropertyName("text")] string? Text,
        [property: JsonPropertyName("photo")] TelegramPhotoDto[]? Photo = null
    );

    public sealed record TelegramPhotoDto(
        [property: JsonPropertyName("file_id")] string FileId,
        [property: JsonPropertyName("file_unique_id")] string FileUniqueId,
        [property: JsonPropertyName("width")] int Width,
        [property: JsonPropertyName("height")] int Height
    );
}
