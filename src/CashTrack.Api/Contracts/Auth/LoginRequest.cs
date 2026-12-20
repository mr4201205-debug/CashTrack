using System.ComponentModel.DataAnnotations;

namespace CashTrack.Api.Contracts.Auth;

public class LoginRequest
{
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = "";

    // No minimum here on purpose. Validating strength at login tells attackers about the rules.
    [Required, StringLength(128)]
    public string Password { get; set; } = "";
}