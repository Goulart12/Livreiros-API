using Livreiros.Helpers;
using Livreiros.InputModels;
using Livreiros.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Livreiros.Controllers;

public class StoreController : ControllerBase
{
    private readonly IStoreService _storeService;

    public StoreController(IStoreService storeService)
    {
        _storeService = storeService;
    }

    [HttpPost]
    [Route("/store/create")]
    public async Task<IActionResult> CreateStore([FromBody] StoreInputModel inputModel)
    {
        var result = await _storeService.CreateStore(inputModel);

        return Ok(result);
    }

    [HttpPatch]
    [Route("/store/{storeId:guid}")]
    public async Task<IActionResult> UpdateStore([FromBody] StoreUpdateInputModel inputModel, Guid storeId)
    {
        var result = await _storeService.UpdateStore(inputModel, storeId);
        
        return Ok(result);
    }

    [HttpGet]
    [Route("/store")]
    public async Task<IActionResult> GetStore([FromQuery] string city)
    {
        var result =  await _storeService.GetStore(city);
        
        return Ok(result);
    }
}