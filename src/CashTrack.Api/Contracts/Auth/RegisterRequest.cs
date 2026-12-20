using System.ComponentModel.DataAnnotations;

namespace CashTrack.Api.Contracts.Auth;

public class RegisterRequest
{
    // [ApiController] checks these attributes automatically and returns a 400 error
    // response with the problems listed, before the code runs.
    [Required, EmailAddress, StringLength(254)] //max length 254 charcaters
    public string Email { get; set; } = "";

    // The maximum stops attackers from sending giant passwords to burn CPU.
    [Required, StringLength(128, MinimumLength = 12)]
    public string Password { get; set; } = "";
}