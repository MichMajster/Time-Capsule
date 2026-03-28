using Azure;
using Azure.Data.Tables;
using TimeCapsule.API.Helpers;
using TimeCapsule.API.Models.Entities;

namespace TimeCapsule.API.Repositories
{
    public class TimeCapsuleRepository : ITimeCapsuleRepository
    {
        private readonly AzureStorageHelper _storageHelper;
        private readonly TableClient _tableClient;

        public TimeCapsuleRepository(AzureStorageHelper storageHelper)
        {
            _storageHelper = storageHelper;
            _tableClient = _storageHelper.GetTimeCapsulesTable();
            _tableClient.CreateIfNotExistsAsync().Wait();
        }

        public async Task<TimeCapsuleEntity> CreateAsync(TimeCapsuleEntity capsule)
        {
            capsule.PartitionKey = capsule.PartitionKey ?? "default";
            capsule.RowKey = capsule.RowKey ?? Guid.NewGuid().ToString();
            await _tableClient.AddEntityAsync(capsule);
            return capsule;
        }

        public async Task<TimeCapsuleEntity> GetByIdAsync(string userId, string capsuleId)
        {
            try
            {
                var response = await _tableClient.GetEntityAsync<TimeCapsuleEntity>(
                    partitionKey: userId,
                    rowKey: capsuleId
                );
                return response.Value;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }

        public async Task<IEnumerable<TimeCapsuleEntity>> GetAllByUserAsync(string userId)
        {
            var query = _tableClient.QueryAsync<TimeCapsuleEntity>(
                filter: $"PartitionKey eq '{userId}'"
            );

            var capsules = new List<TimeCapsuleEntity>();
            await foreach (var capsule in query)
            {
                capsules.Add(capsule);
            }
            return capsules;
        }

        public async Task<IEnumerable<TimeCapsuleEntity>> GetUnlockedCapsulesAsync()
        {
            var query = _tableClient.QueryAsync<TimeCapsuleEntity>(
                filter: $"IsUnlocked eq true"
            );

            var capsules = new List<TimeCapsuleEntity>();
            await foreach (var capsule in query)
            {
                capsules.Add(capsule);
            }
            return capsules;
        }

        public async Task UpdateAsync(TimeCapsuleEntity capsule)
        {
            await _tableClient.UpdateEntityAsync(capsule, ETag.All, TableUpdateMode.Replace);
        }

        public async Task DeleteAsync(string userId, string capsuleId)
        {
            await _tableClient.DeleteEntityAsync(userId, capsuleId);
        }

        public async Task<bool> ExistsAsync(string userId, string capsuleId)
        {
            var capsule = await GetByIdAsync(userId, capsuleId);
            return capsule != null;
        }
    }
}