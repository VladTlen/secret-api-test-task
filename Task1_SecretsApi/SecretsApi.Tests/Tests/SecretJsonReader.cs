using System.Text.Json;

namespace SecretsApi.Tests;

/// <summary>Чтение полей из JSON-ответов API.</summary>
public static class SecretJsonReader
{
	public static async Task<string?> ReadSecretKeyAsync(HttpResponseMessage response)
	{
		using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
		return json.RootElement.GetProperty("secret_key").GetString();
	}

	public static async Task<string?> ReadSecretAsync(HttpResponseMessage response)
	{
		using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
		return json.RootElement.GetProperty("secret").GetString();
	}
}
