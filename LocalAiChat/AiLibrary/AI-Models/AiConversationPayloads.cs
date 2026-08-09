using System.Text.Json.Serialization;

namespace LocalAi.Client.Models;

// 1. Represents an individual message in the conversation
public record ChatRequestMessage(
    [property: JsonPropertyName("role")] string Role,
    [property: JsonPropertyName("content")] string Content
);

// 2. Represents the complete payload sent to the API
public record ChatRequest(
    [property: JsonPropertyName("model")] string Model,
    [property: JsonPropertyName("messages")] IReadOnlyList<ChatRequestMessage> Messages,
    [property: JsonPropertyName("temperature")] double? Temperature = null
);