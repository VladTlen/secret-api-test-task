using System.ComponentModel.DataAnnotations;

namespace SecretsApi.Models;

public sealed class GenerateRequest
{
	public const int MaxSecretLength = 100_000;// Защита от слишком больших запросов; обычные секреты сильно меньше

	public const int MaxPassphraseLength = 1_024;// Общий лимит кодовой фразы для создания и чтения

	[Required]
	[MaxLength(MaxSecretLength)]
	public string? Secret { get; init; }

	[Required]
	[MaxLength(MaxPassphraseLength)]
	public string? Passphrase { get; init; }
}
