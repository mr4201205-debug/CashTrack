using Microsoft.AspNetCore.Identity;

namespace CashTrack.Infrastructure.Identity;

// IdentityUser<Guid> automatically makes a user table called AspNetUsers which creates Id (Guid), Email, Username, PasswordHash,
// and lockout fields.

public class ApplicationUser : IdentityUser<Guid>
{
}