namespace BackendDeveloperNET.Services;

public interface IUserService
{
    bool ValidateCredentials(string username, string password, out string role);
    bool Register(string username, string password, string role);
}

public class InMemoryUserService : IUserService
{
    private readonly Dictionary<string, (string Password, string Role)> _users = new()
    {
        ["admin"] = ("1234", "Admin"),
        ["user"] = ("1234", "User")
    };

    public bool ValidateCredentials(string username, string password, out string role)
    {
        role = "User";
        if (_users.TryGetValue(username, out var entry) && entry.Password == password)
        {
            role = entry.Role;
            return true;
        }
        return false;
    }

    public bool Register(string username, string password, string role)
    {
        if (_users.ContainsKey(username)) return false;
        _users[username] = (password, role);
        return true;
    }
}