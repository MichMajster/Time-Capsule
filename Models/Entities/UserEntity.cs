using Azure.Data.Tables;

namespace TimeCapsule.API.Models.Entities
{
    public class UserEntity : ITableEntity
    {
        //wymagane przez Azure Table
        public string PartitionKey { get; set; } = "users";
        public string RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public Azure.ETag ETag { get; set; }

        //właściwości
        public string Id => RowKey;
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string DisplayName { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset LastLoginAt { get; set; } = DateTimeOffset.MinValue;

        public bool IsActive { get; set; } = true;

        public UserEntity()
        {
            RowKey = Guid.NewGuid().ToString();
            CreatedAt = DateTimeOffset.UtcNow;
        }

        public UserEntity(string email) : this()
        {
            Email = email;
        }
    }
}