using System.Text.Json.Serialization;

namespace NexusInventory.Infrastructure.ExternalServices.Ollama;

internal record OllamaMessage(
    [property: JsonPropertyName("role")]    string Role,
    [property: JsonPropertyName("content")] string Content
);

internal record OllamaChatRequest(
    [property: JsonPropertyName("model")]    string Model,
    [property: JsonPropertyName("messages")] List<OllamaMessage> Messages,
    [property: JsonPropertyName("stream")]   bool Stream = true
);

internal record OllamaChatResponse(
    [property: JsonPropertyName("message")] OllamaMessage Message
);
