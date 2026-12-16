using System.Security.Cryptography;
using Microsoft.AspNetCore.WebUtilities;

namespace SecretsApi.Services;

/// <summary>Генерация и проверка secret_key (Base64Url из 32 случайных байт)</summary>
public static class SecretKey
{
	private const int ByteLength = 32; // 32 случайных байта = 256 бит; угадать такой ключ практически невозможно

	public const int Length = 43; // 32 байта в Base64Url без паддинга дают ровно 43 символа

	public static string Generate() =>
		WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(ByteLength));

	public static bool IsValid(string? value) =>
		value is { Length: Length } &&
		value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');
}
