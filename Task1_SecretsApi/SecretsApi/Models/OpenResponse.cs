using System.Text.Json.Serialization;

namespace SecretsApi.Models;

public sealed record OpenResponse([property: JsonPropertyName("secret")] string Secret);
