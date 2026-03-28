using Azure;
using Azure.Data.Tables;
using TimeCapsule.API.Helpers;
using TimeCapsule.API.Models.Entities;

namespace TimeCapsule.API.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly TableClient _tableClient;
        private readonly AzureStorageHelper _storageHelper;

        public UserRepository(AzureStorageHelper storageHelper)
        {
            _storageHelper = storageHelper;
            _tableClient = _storageHelper.GetUsersTable();
            _tableClient.CreateIfNotExistsAsync().Wait();
        }

        public async Task<UserEntity> GetByIdAsync(string userId)
        {
            try
            {
                var response = await _tableClient.GetEntityAsync<UserEntity>("users", userId);
                return response.Value;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }

        public async Task<UserEntity> GetByEmailAsync(string email)
        {
            var query = _tableClient.QueryAsync<UserEntity>(
                filter: $"Email eq '{email}'"
            );

            await foreach (var user in query)
            {
                return user;
            }

            return null;
        }

        public async Task<UserEntity> CreateAsync(UserEntity user)
        {
            // Ustaw domyślną wartość jeśli nie ustawiono
            if (user.LastLoginAt == DateTimeOffset.MinValue ||
                user.LastLoginAt.Year < 1601)
            {
                user.LastLoginAt = DateTimeOffset.UtcNow;
            }

            user.PartitionKey = "users";
            user.RowKey = user.RowKey ?? Guid.NewGuid().ToString();

            await _tableClient.AddEntityAsync(user);
            return user;
        }

        public async Task UpdateAsync(UserEntity user)
        {
            await _tableClient.UpdateEntityAsync(user, ETag.All, TableUpdateMode.Replace);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            var user = await GetByEmailAsync(email);
            return user != null;
        }
    }
}