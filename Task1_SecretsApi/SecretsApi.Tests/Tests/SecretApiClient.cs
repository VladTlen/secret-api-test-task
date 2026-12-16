using System.Net;
using System.Net.Http.Json;

namespace SecretsApi.Tests;

/// <summary>HTTP-запросы к API для тестов.</summary>
public sealed class SecretApiClient
{
	private readonly HttpClient _http;

	public SecretApiClient(HttpClient http) => _http = http;

	public Task<HttpResponseMessage> GenerateAsync(string secret, string passphrase, string? idempotencyKey = null)
	{
		var request = new HttpRequestMessage(HttpMethod.Post, "/Secret/Generate")
		{
			Content = JsonContent.Create(new { secret, passphrase }),
		};

		if (idempotencyKey is not null)
			request.Headers.TryAddWithoutValidation("Idempotency-Key", idempotencyKey);

		return _http.SendAsync(request);
	}

	public Task<HttpResponseMessage> OpenAsync(string secretKey, string passphrase) =>
		_http.PostAsJsonAsync($"/Secret/{secretKey}", new { passphrase });

	public Task<HttpResponseMessage> GetSwaggerJsonAsync() =>
		_http.GetAsync("/swagger/v1/swagger.json");

	public Task<HttpResponseMessage> GetSwaggerUiAsync() =>
		_http.GetAsync("/swagger/index.html");
}
