using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace SecretsApi.Tests;

public sealed class SecretsApiTests : IClassFixture<WebApplicationFactory<Program>>
{
	private const string Phrase = "кодовая фраза";

	private readonly SecretApiClient _api;

	public SecretsApiTests(WebApplicationFactory<Program> factory) =>
		_api = new SecretApiClient(factory.CreateClient());

	[Fact(DisplayName = "Секрет выдаётся только один раз")]
	public async Task Secret_IsReturnedExactlyOnce()
	{
		var key = await CreateSecretAsync("просто секрет");

		var first = await _api.OpenAsync(key, Phrase);
		Assert.Equal(HttpStatusCode.OK, first.StatusCode);
		Assert.Equal("просто секрет", await SecretJsonReader.ReadSecretAsync(first));

		var second = await _api.OpenAsync(key, Phrase);
		Assert.Equal(HttpStatusCode.Gone, second.StatusCode);

		var third = await _api.OpenAsync(key, Phrase);
		Assert.Equal(HttpStatusCode.Gone, third.StatusCode);
	}

	[Fact(DisplayName = "Неверная кодовая фраза не сжигает секрет")]
	public async Task WrongPassphrase_DoesNotBurnSecret()
	{
		var key = await CreateSecretAsync("секрет");

		var wrong = await _api.OpenAsync(key, "неверная фраза");
		Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);

		var right = await _api.OpenAsync(key, Phrase);
		Assert.Equal(HttpStatusCode.OK, right.StatusCode);
		Assert.Equal("секрет", await SecretJsonReader.ReadSecretAsync(right));
	}

	[Fact(DisplayName = "Повторное создание с тем же Idempotency-Key безопасно")]
	public async Task Generate_IsIdempotent_ForSameKeyAndBody()
	{
		var idempotencyKey = "key-" + Guid.NewGuid().ToString("N");

		var first = await _api.GenerateAsync("данные", Phrase, idempotencyKey);
		Assert.Equal(HttpStatusCode.OK, first.StatusCode);
		var firstKey = await SecretJsonReader.ReadSecretKeyAsync(first);

		var second = await _api.GenerateAsync("данные", Phrase, idempotencyKey);
		Assert.Equal(HttpStatusCode.OK, second.StatusCode);
		Assert.Equal(firstKey, await SecretJsonReader.ReadSecretKeyAsync(second));

		var third = await _api.GenerateAsync("другие данные", Phrase, idempotencyKey);
		Assert.Equal(HttpStatusCode.Conflict, third.StatusCode);
	}

	[Fact(DisplayName = "Неизвестный secret_key отклоняется")]
	public async Task UnknownSecretKey_ReturnsNotFound()
	{
		var response = await _api.OpenAsync(
			"AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA", Phrase);
		Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
	}

	[Fact(DisplayName = "Пустые поля отклоняются")]
	public async Task Generate_RejectsEmptySecretOrPassphrase()
	{
		var noSecret = await _api.GenerateAsync("", Phrase);
		Assert.Equal(HttpStatusCode.BadRequest, noSecret.StatusCode);

		var noPhrase = await _api.GenerateAsync("секрет", "");
		Assert.Equal(HttpStatusCode.BadRequest, noPhrase.StatusCode);
	}

	[Fact(DisplayName = "Параллельное чтение отдаёт секрет один раз")]
	public async Task ConcurrentReads_ReturnSecretExactlyOnce()
	{
		var key = await CreateSecretAsync("общий секрет");

		var tasks = Enumerable.Range(0, 20)
			.Select(_ => _api.OpenAsync(key, Phrase))
			.ToArray();
		var responses = await Task.WhenAll(tasks);

		Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
		Assert.All(
			responses.Where(r => r.StatusCode != HttpStatusCode.OK),
			r => Assert.True(r.StatusCode is HttpStatusCode.Gone or HttpStatusCode.NotFound));
	}

	[Fact(DisplayName = "Swagger UI доступен")]
	public async Task Swagger_IsAvailable()
	{
		var document = await _api.GetSwaggerJsonAsync();
		Assert.Equal(HttpStatusCode.OK, document.StatusCode);

		var body = await document.Content.ReadAsStringAsync();
		Assert.Contains("/Secret/Generate", body);
		Assert.Contains("/Secret/{secretKey}", body);

		var ui = await _api.GetSwaggerUiAsync();
		Assert.Equal(HttpStatusCode.OK, ui.StatusCode);
	}

	private async Task<string> CreateSecretAsync(string secret)
	{
		var response = await _api.GenerateAsync(secret, Phrase);
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);

		var key = await SecretJsonReader.ReadSecretKeyAsync(response);
		Assert.NotNull(key);
		return key!;
	}
}
