using Microsoft.AspNetCore.Mvc;
using SecretsApi.Models;
using SecretsApi.Services;

namespace SecretsApi.Controllers;

[ApiController]
[Route("Secret")]
public sealed class SecretsController : ControllerBase
{
	// 128 символов хватает для UUID и base64url; защита от огромного заголовка
	public const int MaxIdempotencyKeyLength = 128;

	private readonly SecretService _service;

	public SecretsController(SecretService service) => _service = service;

	// Кодовая фраза принимается только в теле POST: query-строка попадает
	// в логи сервера, историю браузера и Referer
	/// <summary>POST /Secret/Generate, создать секрет и получить secret_key</summary>
	[HttpPost("Generate")]
	public IActionResult Generate(
		[FromBody] GenerateRequest request,
		[FromHeader(Name = "Idempotency-Key")] string? idempotencyKey)
	{
		if (string.IsNullOrWhiteSpace(request.Secret))
			return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Секрет не может быть пустым.");

		if (string.IsNullOrWhiteSpace(request.Passphrase))
			return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Кодовая фраза не может быть пустой.");

		if (idempotencyKey is { Length: > MaxIdempotencyKeyLength })
			return Problem(statusCode: StatusCodes.Status400BadRequest,
				title: $"Заголовок Idempotency-Key длиннее {MaxIdempotencyKeyLength} символов.");

		return _service.Generate(request.Secret!, request.Passphrase!, idempotencyKey);
	}

	/// <summary>POST /Secret/{secret_key}, прочитать секрет (ровно один раз)</summary>
	[HttpPost("{secretKey}")]
	public IActionResult Open(string secretKey, [FromBody] OpenRequest request) =>
		_service.Open(secretKey, request.Passphrase!);
}
