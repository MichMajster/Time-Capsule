using TimeCapsule.API.Models.Entities;

namespace TimeCapsule.API.Repositories
{
    public interface IUserRepository
    {
        Task<UserEntity> GetByIdAsync(string userId);
        Task<UserEntity> GetByEmailAsync(string email);
        Task<UserEntity> CreateAsync(UserEntity user);
        Task UpdateAsync(UserEntity user);
        Task<bool> EmailExistsAsync(string email);
    }
}