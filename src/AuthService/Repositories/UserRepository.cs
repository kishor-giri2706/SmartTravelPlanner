using AuthService.Entities;
using AuthService.Infrastructure.Database;
using AuthService.Repositories;
using Dapper;

namespace AuthService.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public UserRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<bool> ExistsByEmailAsync(string normalizedEmail)
    {
        const string sql = """
        SELECT CASE
            WHEN EXISTS
            (
                SELECT 1
                FROM dbo.Users
                WHERE NormalizedEmail = @NormalizedEmail
            )
            THEN CAST(1 AS BIT)
            ELSE CAST(0 AS BIT)
        END;
        """;

        using var connection = _connectionFactory.CreateConnection();

        return await connection.ExecuteScalarAsync<bool>(
            sql,
            new
            {
                NormalizedEmail = normalizedEmail
            });
    }

    public async Task<User?> GetByEmailAsync(string normalizedEmail)
    {
        const string sql = """
        SELECT
            Id,
            FirstName,
            LastName,
            Email,
            NormalizedEmail,
            PasswordHash,
            IsEmailVerified,
            IsActive,
            CreatedAtUtc,
            UpdatedAtUtc
        FROM dbo.Users
        WHERE NormalizedEmail = @NormalizedEmail;
        """;

        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleOrDefaultAsync<User>(
            sql,
            new
            {
                NormalizedEmail = normalizedEmail
            });
    }

    public async Task CreateAsync(User user)
    {
        const string sql = """
        INSERT INTO dbo.Users
        (
            Id,
            FirstName,
            LastName,
            Email,
            NormalizedEmail,
            PasswordHash,
            IsEmailVerified,
            IsActive,
            CreatedAtUtc,
            UpdatedAtUtc
        )
        VALUES
        (
            @Id,
            @FirstName,
            @LastName,
            @Email,
            @NormalizedEmail,
            @PasswordHash,
            @IsEmailVerified,
            @IsActive,
            @CreatedAtUtc,
            @UpdatedAtUtc
        );
        """;

        using var connection = _connectionFactory.CreateConnection();

        await connection.ExecuteAsync(sql, user);
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        const string sql = """
        SELECT Id,
               FirstName,
               LastName,
               Email,
               NormalizedEmail,
               PasswordHash,
               IsEmailVerified,
               IsActive,
               CreatedAtUtc,
               UpdatedAtUtc
        FROM dbo.Users
        WHERE Id = @Id
        """;

        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleOrDefaultAsync<User>(
            sql,
            new { Id = id });
    }
}