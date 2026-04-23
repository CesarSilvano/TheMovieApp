namespace MovieAppAPI.Domain.Users;

public interface IUserService
{
    bool IsAuthenticated { get; }
    AppUser GetCurrentUser();
    AuthResult Register(string name, string email, string password, string confirmPassword);
    AuthResult Login(string email, string password);
    OperationResult UpdateProfile(int userId, string name, string email, string password, string confirmPassword);
    void Logout();
}