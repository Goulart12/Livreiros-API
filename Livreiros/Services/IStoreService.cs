using Livreiros.InputModels;
using Livreiros.Models;

namespace Livreiros.Services;

public interface IStoreService
{
    Task<string> CreateStore(StoreInputModel inputModel);
    Task<IResult> UpdateStore(StoreUpdateInputModel inputModel, Guid storeId);
    Task<List<StoreOutputModel>> GetStore(string city);
}