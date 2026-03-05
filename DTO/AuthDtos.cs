namespace ForumApi.DTO;

public record RegisterRequest(string Email, string Password, string Name);
public record LoginRequest(string Email, string Password);
public record MeResponse(string Id, string Email, string Name, string Role);