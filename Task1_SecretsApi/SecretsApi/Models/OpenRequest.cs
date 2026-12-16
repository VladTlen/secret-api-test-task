using System.ComponentModel.DataAnnotations;

namespace SecretsApi.Models;

public sealed class OpenRequest
{
	[Required]
	[MaxLength(GenerateRequest.MaxPassphraseLength)]
	public string? Passphrase { get; init; }
}
