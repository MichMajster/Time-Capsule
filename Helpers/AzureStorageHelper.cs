using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Microsoft.Extensions.Configuration;

namespace TimeCapsule.API.Helpers
{
    public class AzureStorageHelper
    {
        private readonly IConfiguration _configuration;

        public AzureStorageHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public TableServiceClient GetTableServiceClient()
        {
            var connectionString = _configuration["AzureStorage:ConnectionString"];
            return new TableServiceClient(connectionString);
        }

        public TableClient GetTimeCapsulesTable()
        {
            var tableService = GetTableServiceClient();
            var tableName = _configuration["AzureStorage:TableName"];
            return tableService.GetTableClient(tableName);
        }

        public TableClient GetUsersTable()
        {
            var tableService = GetTableServiceClient();
            return tableService.GetTableClient("Users");
        }

        public BlobServiceClient GetBlobServiceClient()
        {
            var connectionString = _configuration["AzureStorage:ConnectionString"];
            return new BlobServiceClient(connectionString);
        }

        public BlobContainerClient GetFilesContainer()
        {
            var blobService = GetBlobServiceClient();
            var containerName = _configuration["AzureStorage:BlobContainerName"];
            return blobService.GetBlobContainerClient(containerName);
        }

        public QueueClient GetUnlockQueue()
        {
            var connectionString = _configuration["AzureStorage:ConnectionString"];
            var queueName = _configuration["AzureStorage:QueueName"];
            return new QueueClient(connectionString, queueName);
        }

        public TableClient GetCapsuleFilesTable()
        {
            return new TableClient(
                _configuration["AzureStorage:ConnectionString"],
                "TimeCapsules"); // Nazwa tabeli
        }
    }
}