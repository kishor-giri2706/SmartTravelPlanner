using AuthService.Entities;

namespace AuthService.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task CreateAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);

        Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);

        Task RevokeAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
