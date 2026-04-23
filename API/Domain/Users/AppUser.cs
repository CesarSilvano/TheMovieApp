namespace MovieAppAPI.Domain.Users;

public class AppUser
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public DateTime CreatedAt { get; set; }

    public AppUser()
    {
        Name = string.Empty;
        Email = string.Empty;
        Password = string.Empty;
        CreatedAt = DateTime.Now;
    }
}