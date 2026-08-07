using AuthService.Entities;

namespace AuthService.Repositories;

public interface IUserRepository
{
    Task<bool> ExistsByEmailAsync(string normalizedEmail);

    Task<User?> GetByEmailAsync(string normalizedEmail);

    Task CreateAsync(User user);
}