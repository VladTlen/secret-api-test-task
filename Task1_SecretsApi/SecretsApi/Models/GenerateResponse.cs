using System.Text.Json.Serialization;

namespace SecretsApi.Models;

public sealed record GenerateResponse([property: JsonPropertyName("secret_key")] string SecretKey);
