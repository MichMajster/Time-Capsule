public class CapsuleResponse
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Content { get; set; } // Null jeśli nie można odszyfrować
    public DateTime UnlockDate { get; set; }
    public DateTime CreatedDate { get; set; }
    public bool IsUnlocked { get; set; }
    public string AccessLevel { get; set; }
    public int DaysUntilUnlock { get; set; }
    public bool CanViewContent { get; set; }
    public string AuthorId { get; set; }
    public string AuthorDisplayName { get; set; }
    public int ViewCount { get; set; }
}