namespace MovieAppAPI.Domain.Users;

public class AuthResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public AppUser User { get; set; }

    public AuthResult() =>
        Message = string.Empty;
}