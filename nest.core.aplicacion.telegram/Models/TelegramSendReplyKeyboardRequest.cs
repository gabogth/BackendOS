using System.Text.Json.Serialization;

namespace nest.core.aplicacion.telegram.Models;

public sealed record TelegramSendReplyKeyboardRequest(
    [property: JsonPropertyName("chat_id")] long ChatId,
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("reply_markup")] ReplyKeyboardMarkup ReplyMarkup);

public sealed record ReplyKeyboardMarkup(
    [property: JsonPropertyName("keyboard")] IReadOnlyList<IReadOnlyList<KeyboardButton>> Keyboard,
    [property: JsonPropertyName("resize_keyboard")] bool ResizeKeyboard = true,
    [property: JsonPropertyName("one_time_keyboard")] bool OneTimeKeyboard = false);

public sealed record KeyboardButton(
    [property: JsonPropertyName("text")] string Text);
