using AuthService.Entities;

namespace AuthService.Infrastructure.Security;

public interface IJwtTokenGenerator
{
    string GenerateAccessToken(User user);
}