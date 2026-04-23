namespace MovieAppAPI.Domain.List;

public class ListOperationResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public MovieList List { get; set; }

    public ListOperationResult() => 
        Message = string.Empty;
}