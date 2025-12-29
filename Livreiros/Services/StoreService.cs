using System.Collections;
using System.Text.Json;
using Livreiros.Data;
using Livreiros.Helpers;
using Livreiros.InputModels;
using Livreiros.Models;
using Microsoft.EntityFrameworkCore;

namespace Livreiros.Services;

public class StoreService :  IStoreService
{
    private readonly StoreDbContext _storeDbContext;
    private readonly IConfiguration _configuration;
    private readonly IFileService _fileService;
    private readonly ILogger<StoreService> _logger;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public StoreService(StoreDbContext storeDbContext, IConfiguration configuration, IFileService fileService, ILogger<StoreService> logger, IHttpContextAccessor httpContextAccessor)
    {
        _storeDbContext = storeDbContext;
        _configuration = configuration;
        _fileService = fileService;
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<string> CreateStore(StoreInputModel inputModel)
    {
        var storeImg = _fileService.UploadBase64Image(inputModel.StoreImage);
        
        
        var store = new StoreModel
        {
            Id =  Guid.NewGuid(),
            Name = inputModel.Name,
            TypeOfStore = inputModel.TypeOfStore,
            State = inputModel.State,
            City = inputModel.City,
            Address = inputModel.Address,
            TypeOfBooks = inputModel.TypeOfBooks,
            ImageUrl = storeImg,
            IsAlwaysAvailable = inputModel.IsAlwaysAvailable,
            FromDate = inputModel.FromDate,
            ToDate = inputModel.ToDate,
            FromTime = inputModel.FromTime,
            ToTime = inputModel.ToTime,
        };

        _storeDbContext.Stores.Add(store);
        
        var tokenId = Guid.NewGuid();
        var secretPart = TokenHelpers.GenerateSecretPart(24);
        var serverHmacKey = _configuration["Tokens:ServerHmacKey"]!;

        var secretBytes = TokenHelpers.Base64UrlDecode(secretPart);
        var tokenHash = TokenHelpers.ComputeHmacSha256Hex(serverHmacKey, secretBytes);
        
        var tokenEntity = new TokenModel()
        {
            TokenId = tokenId,
            StoreId = store.Id,
            TokenHash = tokenHash,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
            SingleUse = false,
            IsActive = true,
            UseCount = 0
        };
        
        // _logger.LogInformation(JsonSerializer.Serialize(tokenEntity));
        _logger.LogInformation("Store.Id in memory: {storeId}", store.Id);
        _logger.LogInformation("Token.StoreId in memory: {tokenStoreId}", tokenEntity.StoreId);

        
        _storeDbContext.Tokens.Add(tokenEntity);
        await _storeDbContext.SaveChangesAsync();
        
        return $"{tokenId:N}.{secretPart}";
    }

    public async Task<IResult> UpdateStore(StoreUpdateInputModel inputModel, Guid storeId)
    {
        // string? token = null;
        // var request = _httpContextAccessor.HttpContext?.Request;
        //
        // if (request.Headers.TryGetValue("Authorization", out var auth) && auth.ToString().StartsWith("Bearer "))
        //     token = auth.ToString().Substring("Bearer ".Length).Trim();
        // else if (request.Query.TryGetValue("token", out var t))
        //     token = t.ToString();
        
        var request = _httpContextAccessor.HttpContext?.Request;
        var authHeader = request?.Headers["Authorization"].ToString();

        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
            return Results.Unauthorized();

        var token = authHeader.Substring("Bearer ".Length).Trim();

        if (string.IsNullOrEmpty(token)) return Results.Unauthorized();
        
        var serverKey = _configuration["Tokens:ServerHmacKey"]!;
        var (ok, tokenEntity, reason) = await ValidateToken(token, storeId, serverKey, _storeDbContext);
        if (!ok) return Results.Forbid();
        
        var store = await _storeDbContext.Stores.FindAsync(storeId);
        if (store == null) return Results.NotFound();

        var storeName = store.Name;
        UpdateIfNotNull(ref storeName, inputModel.Name);
        var storeTypeOfBooks = store.TypeOfBooks;
        UpdateIfNotNull(ref storeTypeOfBooks, inputModel.TypeOfBooks);
        var storeFromDate = store.FromDate;
        UpdateIfNotNull(ref storeFromDate, inputModel.FromDate);
        var storeToDate = store.ToDate;
        UpdateIfNotNull(ref storeToDate, inputModel.ToDate);
        var storeFromTime = store.FromTime;
        UpdateIfNotNull(ref storeFromTime, inputModel.FromTime);
        var storeToTime = store.ToTime;
        UpdateIfNotNull(ref storeToTime, inputModel.ToTime);

        if (!string.IsNullOrWhiteSpace(inputModel.StoreImage))
        {
            var newImage = _fileService.UploadBase64Image(inputModel.StoreImage);
            store.ImageUrl = newImage;
        }

        tokenEntity!.UseCount++;
        tokenEntity.LastUsedAtUtc = DateTime.UtcNow;
        
        if(tokenEntity.SingleUse) tokenEntity.IsActive = false;
        
        await _storeDbContext.SaveChangesAsync();
        
        return Results.Ok(store);
    }

    public async Task<List<StoreOutputModel>> GetStore(string city)
    {
        return await _storeDbContext.Stores
            .Where(s => s.City == city)
            .Select(s => new StoreOutputModel
            {
                Name = s.Name,
                TypeOfStore = s.TypeOfStore,
                Address = s.Address,
                State = s.State,
                City = s.City,
                ImageUrl = s.ImageUrl ?? "",
                TypeOfBooks = s.TypeOfBooks,
                IsAlwaysAvailable = s.IsAlwaysAvailable,
                FromDate = s.FromDate,
                ToDate = s.ToDate,
                FromTime = s.FromTime,
                ToTime = s.ToTime 
            })
            .ToListAsync();
        
    }

    private static async Task<(bool isOk, TokenModel? token, string? reason)> ValidateToken(string token, Guid storeId, string serverKey, StoreDbContext context)
    {
        var parts = token.Split('.', 2);
        if (parts.Length != 2) return (false, null, "Invalid format");
        
        if(!Guid.TryParse(parts[0], out Guid tokenId)) return (false, null, "Invalid token");

        var secretPart = parts[1];
        var secretBytes = TokenHelpers.Base64UrlDecode(secretPart);
        
        var entity = await context.Tokens.Where(t => t.TokenId == tokenId).FirstOrDefaultAsync();
        if (entity == null) return (false, null, "Token not found");
        
        if(!entity.IsActive) return (false, null, "Revoked");
        if(entity.ExpiresAtUtc < DateTime.UtcNow) return (false, entity, "Expired");
        if(entity.StoreId != storeId) return (false, entity, "Invalid store");
        
        var computed = TokenHelpers.ComputeHmacSha256Hex(serverKey, secretBytes);
        if(!TokenHelpers.FixedTimeEquals(computed, entity.TokenHash))  return (false, entity, "Invalid");
        
        return (true, entity, null);
    }
    
    private static void UpdateIfNotNull<T>(ref T target, T? newValue)
    {
        if (newValue is not null && !EqualityComparer<T>.Default.Equals(target, newValue))
            target = newValue;
    }
}

