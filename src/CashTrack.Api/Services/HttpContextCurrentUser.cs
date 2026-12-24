using System.Security.Claims;
using CashTrack.Core.Abstractions;

namespace CashTrack.Api.Services;

// Implements ICurrentUser by reading the logged-in user's ID from the cookie's claims.

public class HttpContextCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;

    public HttpContextCurrentUser(IHttpContextAccessor accessor) => _accessor = accessor; //Without IHttpContextAccessor,
                                                                                          //HttpContextCurrentUser can't read the
                                                                                          //logged-in user's ID from the request, and
                                                                                          //CashTrackDbContext wouldn't know which
                                                                                          //user's rows to show or hide.

    public Guid? UserId
    {
        get
        {
            //Grab the logged-in User's ID and convert it into GUID; return null if no one logged in. 
            var value = _accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : null;
        }
    }
}