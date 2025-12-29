using Livreiros.InputModels;
using Livreiros.Models;

namespace Livreiros.Helpers;

public static class StoreExtensions
{
    public static StoreOutputModel? ToOutputModel(List<StoreModel> store)
    {
        foreach (var item in store)
        {
            return new StoreOutputModel
            {
                Name = item.Name,
                TypeOfStore = item.TypeOfStore,
                Address = item.Address,
                ImageUrl = item.ImageUrl,
                TypeOfBooks = item.TypeOfBooks,
                FromDate = item.FromDate,
                ToDate = item.ToDate,
                FromTime = item.FromTime,
                ToTime = item.ToTime
            };
        }
        
        return null;
    }
}