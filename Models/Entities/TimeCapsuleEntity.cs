using Azure;
using Azure.Data.Tables;

public class TimeCapsuleEntity : ITableEntity
{
    public string PartitionKey { get; set; } // = UserId
    public string RowKey { get; set; }       // = CapsuleId
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string EncryptedContent { get; set; } // Zaszyfrowana treść
    public DateTime UnlockDate { get; set; }
    public DateTime CreatedDate { get; set; }
    public bool IsUnlocked { get; set; }
    public string AccessLevel { get; set; }
    public int ViewCount { get; set; }
    public string AuthorId { get; set; }
    public string AuthorDisplayName { get; set; }
}