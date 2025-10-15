using Domain.Entities;

namespace Application.Common.Interfaces
{
    public interface IIdentityService
    {


        // Update the interface to match
        Task<string> CreateUserAsync(string email, string password, string firstName, string lastName, UserRole role);
        Task<bool> ValidateUserAsync(string email, string password);
        Task<User?> GetUserByEmailAsync(string email);
        string GenerateToken(User user);
    }
}