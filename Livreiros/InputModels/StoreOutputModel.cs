using Livreiros.Models.Enums;

namespace Livreiros.InputModels;

public class StoreOutputModel
{
    public string Name { get; set; } = string.Empty;
    public TypeOfStore TypeOfStore { get; set; }
    public string Address { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public IList<string> TypeOfBooks { get; set; } = new List<string>();
    public bool? IsAlwaysAvailable { get; set; } = false;
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public DateTime FromTime { get; set; }
    public DateTime ToTime { get; set; }
}