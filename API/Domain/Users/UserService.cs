namespace MovieAppAPI.Domain.Users;

public class UserService : IUserService
{
    private readonly List<AppUser> _users;
    private AppUser? _currentUser;
    private int _nextId;

    public bool IsAuthenticated { get { return _currentUser != null; } }

    public UserService()
    {
        _users = [];
        _nextId = 1;
    }

    public AppUser GetCurrentUser() =>
        _currentUser;

    public AuthResult Register(string name, string email, string password, string confirmPassword)
    {
        AuthResult result = new();

        name = (name ?? string.Empty).Trim();
        email = (email ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            result.Success = false;
            result.Message = "Informe o nome.";
            return result;
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            result.Success = false;
            result.Message = "Informe o e-mail.";
            return result;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            result.Success = false;
            result.Message = "Informe a senha.";
            return result;
        }

        if (password.Length < 6)
        {
            result.Success = false;
            result.Message = "A senha deve ter pelo menos 6 caracteres.";
            return result;
        }

        if (password != confirmPassword)
        {
            result.Success = false;
            result.Message = "A confirmação de senha não confere.";
            return result;
        }

        AppUser existingUser = _users.FirstOrDefault(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase));

        if (existingUser != null)
        {
            result.Success = false;
            result.Message = "Já existe um usuário cadastrado com este e-mail.";
            return result;
        }

        AppUser user = new()
        {
            Id = _nextId++,
            Name = name,
            Email = email,
            Password = password,
            CreatedAt = DateTime.Now
        };

        _users.Add(user);
        _currentUser = user;

        result.Success = true;
        result.Message = "Cadastro realizado com sucesso.";
        result.User = user;

        return result;
    }

    public AuthResult Login(string email, string password)
    {
        AuthResult result = new AuthResult();

        email = (email ?? string.Empty).Trim();

        AppUser user = _users.FirstOrDefault(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase) && u.Password == password);

        if (user == null)
        {
            result.Success = false;
            result.Message = "E-mail ou senha inválidos.";
            return result;
        }

        _currentUser = user;
        
        result.Success = true;
        result.Message = "Login realizado com sucesso.";
        result.User = user;
        return result;
    }

    public OperationResult UpdateProfile(int userId, string name, string email, string password, string confirmPassword)
    {
        OperationResult result = new();
        AppUser user = _users.FirstOrDefault(u => u.Id == userId);

        if (user == null)
        {
            result.Success = false;
            result.Message = "Usuário não encontrado.";
            return result;
        }

        name = (name ?? string.Empty).Trim();
        email = (email ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            result.Success = false;
            result.Message = "Informe o nome.";
            return result;
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            result.Success = false;
            result.Message = "Informe o e-mail.";
            return result;
        }

        AppUser duplicate = _users.FirstOrDefault(u => u.Id != userId && string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase));

        if (duplicate != null)
        {
            result.Success = false;
            result.Message = "Já existe outro usuário com este e-mail.";
            return result;
        }

        user.Name = name;
        user.Email = email;

        bool wantsToChangePassword = !string.IsNullOrWhiteSpace(password) || !string.IsNullOrWhiteSpace(confirmPassword);

        if (wantsToChangePassword)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                result.Success = false;
                result.Message = "Informe a nova senha.";
                return result;
            }

            if (password.Length < 6)
            {
                result.Success = false;
                result.Message = "A nova senha deve ter pelo menos 6 caracteres.";
                return result;
            }

            if (password != confirmPassword)
            {
                result.Success = false;
                result.Message = "A confirmação da nova senha não confere.";
                return result;
            }

            user.Password = password;
        }

        if (_currentUser != null && _currentUser.Id == user.Id)
            _currentUser = user;

        result.Success = true;
        result.Message = "Perfil atualizado com sucesso.";
        return result;
    }

    public void Logout() =>
        _currentUser = null;
}