using WebApiJwtLab.Models;

namespace WebApiJwtLab.Services;

public static class UserStore
{
    private static List<User> _users = new List<User>();
    private static int _nextId = 1;

    public static User? GetByEmail(string email) =>
        _users.FirstOrDefault(u => u.Email == email);

    public static bool EmailExists(string email) =>
        _users.Any(u => u.Email == email);

    public static void Add(User user)
    {
        user.Id = _nextId++;
        _users.Add(user);
    }
}