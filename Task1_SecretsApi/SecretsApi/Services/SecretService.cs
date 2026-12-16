using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using SecretsApi.Models;

namespace SecretsApi.Services;

/// <summary>
/// Хранит секреты в памяти процесса и отдаёт каждый ровно один раз
/// Кодовая фраза хранится только в виде SHA-256-хеша со случайной солью
/// </summary>
public sealed class SecretService
{
	// Чтение и удаление под одним замком: секрет не отдаётся дважды
	private readonly object _gate = new();
	private readonly object _idempotencyLock = new();

	private readonly ConcurrentDictionary<string, StoredSecret> _secrets = new();
	private readonly ConcurrentDictionary<string, byte> _consumed = new();
	private readonly Dictionary<string, IdempotencyRecord> _idempotency = new();

	/// <summary>Создаёт секрет; повтор с тем же Idempotency-Key вернёт тот же secret_key</summary>
	public IActionResult Generate(string secret, string passphrase, string? idempotencyKey)
	{
		if (idempotencyKey is null)
			return new OkObjectResult(new GenerateResponse(Create(secret, passphrase)));

		var requestHash = HashRequest(secret, passphrase);
		lock (_idempotencyLock)
		{
			if (_idempotency.TryGetValue(idempotencyKey, out var existing))
			{
				return existing.RequestHash == requestHash
					? new OkObjectResult(new GenerateResponse(existing.SecretKey))
					: Problem(StatusCodes.Status409Conflict,
						"Этот Idempotency-Key уже использовался с другим телом запроса");
			}

			var secretKey = Create(secret, passphrase);
			_idempotency[idempotencyKey] = new IdempotencyRecord(requestHash, secretKey);
			return new OkObjectResult(new GenerateResponse(secretKey));
		}
	}

	/// <summary>Отдаёт секрет ровно один раз; повторные попытки получают 410</summary>
	public IActionResult Open(string secretKey, string passphrase)
	{
		if (!SecretKey.IsValid(secretKey))
			return Problem(StatusCodes.Status404NotFound, "Секрет не найден");

		lock (_gate)
		{
			if (_consumed.ContainsKey(secretKey))
				return Problem(StatusCodes.Status410Gone, "Секрет уже был прочитан");

			if (!_secrets.TryGetValue(secretKey, out var stored))
				return Problem(StatusCodes.Status404NotFound, "Секрет не найден");

			// Неверная фраза: секрет не сгорает
			if (!VerifyPassphrase(passphrase, stored))
				return Problem(StatusCodes.Status401Unauthorized, "Неверная кодовая фраза");

			// Удаляем до ответа: повторно прочитать уже нельзя
			_secrets.TryRemove(secretKey, out _);
			_consumed.TryAdd(secretKey, 0);
			return new OkObjectResult(new OpenResponse(stored.Secret));
		}
	}

	private string Create(string secret, string passphrase)
	{
		var secretKey = SecretKey.Generate();
		var salt = RandomNumberGenerator.GetBytes(16);
		var passphraseHash = ComputePassphraseHash(passphrase, salt);
		_secrets[secretKey] = new StoredSecret(secret, Convert.ToHexString(salt), passphraseHash);
		return secretKey;
	}

	private static bool VerifyPassphrase(string passphrase, StoredSecret stored) =>
		ComputePassphraseHash(passphrase, Convert.FromHexString(stored.PassphraseSalt)) == stored.PassphraseHash;

	private static string ComputePassphraseHash(string passphrase, byte[] salt)
	{
		var passphraseBytes = Encoding.UTF8.GetBytes(passphrase);
		var input = new byte[salt.Length + passphraseBytes.Length];
		salt.CopyTo(input, 0);
		passphraseBytes.CopyTo(input, salt.Length);
		return Convert.ToHexString(SHA256.HashData(input));
	}

	private static string HashRequest(string secret, string passphrase) =>
		Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(secret + "\n" + passphrase)));

	private static IActionResult Problem(int statusCode, string title) =>
		new ObjectResult(new ProblemDetails { Status = statusCode, Title = title }) { StatusCode = statusCode };

	private sealed record StoredSecret(string Secret, string PassphraseSalt, string PassphraseHash);
	private sealed record IdempotencyRecord(string RequestHash, string SecretKey);
}
