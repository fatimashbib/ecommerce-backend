using Application.Common.Dtos;
using Application.Common.Interfaces;
using Application.Common.Models;
using Domain.Entities;
using MediatR;

namespace Application.Auth.Commands
{
    public record LoginCommand : IRequest<Result<AuthResponseDto>>
    {
        public string Email { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
    }

    public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponseDto>>
    {
        private readonly IIdentityService _identityService;

        public LoginCommandHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public async Task<Result<AuthResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var isValid = await _identityService.ValidateUserAsync(request.Email, request.Password);
            if (!isValid)
            {
                return Result<AuthResponseDto>.Failure("Invalid credentials");
            }

            var user = await _identityService.GetUserByEmailAsync(request.Email);
            if (user == null || !user.IsActive)
            {
                return Result<AuthResponseDto>.Failure("User not found or inactive");
            }

            var token = _identityService.GenerateToken(user);

            return Result<AuthResponseDto>.Success(new AuthResponseDto
            {
                Token = token,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role.ToString(),
                ExpiresAt = DateTime.UtcNow.AddHours(24)
            });
        }
    }
}