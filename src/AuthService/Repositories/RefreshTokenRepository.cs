using AuthService.Entities;
using AuthService.Infrastructure.Database;
using Dapper;

namespace AuthService.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private IDbConnectionFactory _connectionFactory;

        public RefreshTokenRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public async Task CreateAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
        {
            const string sql = """
            INSERT INTO dbo.RefreshTokens
            (
                Id,
                UserId,
                TokenHash,
                ExpiresAtUtc,
                CreatedAtUtc,
                RevokedAtUtc
            )
            VALUES
            (
                @Id,
                @UserId,
                @TokenHash,
                @ExpiresAtUtc,
                @CreatedAtUtc,
                @RevokedAtUtc
            );
            """;

            using var connection = _connectionFactory.CreateConnection();

            var command = new CommandDefinition(
                sql,
                refreshToken,
                cancellationToken: cancellationToken);

            await connection.ExecuteAsync(command);
        }

        public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
        {
            const string sql = """
            SELECT
                Id,
                UserId,
                TokenHash,
                ExpiresAtUtc,
                CreatedAtUtc,
                RevokedAtUtc
            FROM dbo.RefreshTokens
            WHERE TokenHash = @TokenHash;
            """;

            using var connection = _connectionFactory.CreateConnection();

            var command = new CommandDefinition(
                sql,
                new
                {
                    TokenHash = tokenHash
                },
                cancellationToken: cancellationToken);

            return await connection.QuerySingleOrDefaultAsync<RefreshToken>(command);
        }

        public async Task RevokeAsync(Guid id, CancellationToken cancellationToken = default)
        {
            const string sql = """
            UPDATE dbo.RefreshTokens
            SET RevokedAtUtc = @RevokedAtUtc
            WHERE Id = @Id;
            """;

            using var connection = _connectionFactory.CreateConnection();

            var command = new CommandDefinition(
                sql,
                new
                {
                    Id = id,
                    RevokedAtUtc = DateTime.UtcNow
                },
                cancellationToken: cancellationToken);

            await connection.ExecuteAsync(command);
        }
    }
}
