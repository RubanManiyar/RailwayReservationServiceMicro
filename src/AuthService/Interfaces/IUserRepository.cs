using AuthService.Entities;
namespace AuthService.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task AddUserAsync(User user);
    Task SaveChangesAsync(); 
}