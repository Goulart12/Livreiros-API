using System.Text.Json.Serialization;
using Livreiros.Models.Enums;

namespace Livreiros.Models;

public class StoreModel
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public TypeOfStore TypeOfStore { get; set; }
    public string State { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public IList<string> TypeOfBooks { get; set; } = new List<string>();
    public bool? IsAlwaysAvailable { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public DateTime FromTime { get; set; }
    public DateTime ToTime { get; set; }
    public ICollection<TokenModel> EditTokens { get; set; } = new List<TokenModel>();
}