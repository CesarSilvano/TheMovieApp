namespace MovieAppAPI.Domain.Users;

public class OperationResult
{
    public bool Success { get; set; }
    public string Message { get; set; }

    public OperationResult() =>
        Message = string.Empty;
}