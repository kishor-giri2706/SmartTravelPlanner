using AuthService.Entities;
using AuthService.Exceptions;
using AuthService.Infrastructure.Security;
using AuthService.Repositories;
using FluentValidation;
using Microsoft.AspNetCore.Identity;

namespace AuthService.Features.Auth.Register;

public class RegisterHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IValidator<RegisterRequest> _validator;

    public RegisterHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IValidator<RegisterRequest> validator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _validator = validator;
    }

    public async Task<RegisterResponse> HandleAsync(
    RegisterRequest request,
    CancellationToken cancellationToken = default)
    {
        var validationResult =
            await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var normalizedEmail = request.Email
            .Trim()
            .ToUpperInvariant();

        var emailExists = await _userRepository.ExistsByEmailAsync(normalizedEmail);

        if (emailExists)
        {
            throw new ConflictException("A user with this email already exists.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim(),
            NormalizedEmail = normalizedEmail,

            PasswordHash =
                _passwordHasher.Hash(request.Password),

            IsEmailVerified = false,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = null
        };

        await _userRepository.CreateAsync(user);

        return new RegisterResponse
        {
            UserId = user.Id,
            Email = user.Email,
            Message = "Registration successful."
        };
    }
}