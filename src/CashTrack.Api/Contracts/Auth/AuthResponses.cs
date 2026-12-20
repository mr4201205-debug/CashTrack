namespace CashTrack.Api.Contracts.Auth;

// Records (read only data) are a compact way to write immutable response objects --
// avoids writing getters, properties and constructors. 
public record RegisterResponse(Guid UserId, string Email);

public record LoginResponse(Guid UserId, string Email); //temporary - should return token