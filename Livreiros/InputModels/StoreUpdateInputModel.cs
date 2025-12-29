namespace Livreiros.InputModels;

public class StoreUpdateInputModel
{
    public string Name { get; set; } = string.Empty;
    public IList<string> TypeOfBooks { get; set; } = new List<string>();
    public string StoreImage { get; set; } = string.Empty;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public DateTime FromTime { get; set; }
    public DateTime ToTime { get; set; }
}