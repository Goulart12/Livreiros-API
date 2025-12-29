using System.Text.Json.Serialization;

namespace Livreiros.Models;

public class TokenModel
{
    [JsonPropertyName("id")]
    public Guid TokenId { get; set; } 
    public string TokenHash { get; set; } = default!;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public bool IsActive { get; set; }
    public bool SingleUse { get; set; }
    public DateTime? LastUsedAtUtc { get; set; }
    public int UseCount { get; set; }
    [JsonPropertyName("storeId")] 
    public Guid StoreId { get; set; }
    public StoreModel Store { get; set; } = default!;
}