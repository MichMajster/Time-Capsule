using TimeCapsule.API.Models.Entities;

namespace TimeCapsule.API.Repositories
{
    public interface ITimeCapsuleRepository
    {
        Task<TimeCapsuleEntity> GetByIdAsync(string userId, string capsuleId);
        Task<TimeCapsuleEntity> CreateAsync(TimeCapsuleEntity capsule);
        Task<IEnumerable<TimeCapsuleEntity>> GetAllByUserAsync(string userId);
        Task<IEnumerable<TimeCapsuleEntity>> GetUnlockedCapsulesAsync();
        Task UpdateAsync(TimeCapsuleEntity capsule);
        Task DeleteAsync(string userId, string capsuleId);
        Task<bool> ExistsAsync(string userId, string capsuleId);
    }
}