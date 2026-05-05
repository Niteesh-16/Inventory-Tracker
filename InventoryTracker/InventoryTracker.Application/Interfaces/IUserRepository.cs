using InventoryTracker.Domain.Entities;


namespace InventoryTracker.Application.Interfaces
{
    public interface IUserRepository
    {

        Task AddAsync(User user);
        Task<User?> GetByUsernameAsync(string username);
        Task SaveAsync();

    }
}
