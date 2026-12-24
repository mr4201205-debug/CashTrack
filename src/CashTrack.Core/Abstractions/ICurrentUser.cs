namespace CashTrack.Core.Abstractions;

// Tells the rest of the app who is making the current request.
// Core defines the interface; the Api project implements it using the HTTP context.
// A background job has no HTTP request, so it supplies an implementation with no user.
public interface ICurrentUser
{
    // Null when nobody is logged in.
    Guid? UserId { get; }
}