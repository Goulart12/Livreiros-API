using Livreiros.Models;
using Microsoft.EntityFrameworkCore;

namespace Livreiros.Data;

public class StoreDbContext : DbContext
{
    public DbSet<StoreModel> Stores { get; set; }
    public DbSet<TokenModel> Tokens { get; set; }
    
    public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // StoreModel -> Container Stores
        modelBuilder.Entity<StoreModel>()
            .ToContainer("Stores")
            .HasPartitionKey(p => p.Id)
            .HasKey(p => p.Id);

        // TokenModel -> Container Tokens
        modelBuilder.Entity<TokenModel>()
            .ToContainer("Tokens")
            .HasPartitionKey(t => t.StoreId)
            .HasKey(t => t.TokenId);

        modelBuilder.Entity<TokenModel>()
            .Property(t => t.StoreId)
            .ToJsonProperty("storeId");

        modelBuilder.Entity<TokenModel>()
            .Property(t => t.TokenId)
            .ToJsonProperty("id");

        // Relacionamento (opcional no Cosmos, mas o EF permite)
        modelBuilder.Entity<StoreModel>()
            .HasMany(p => p.EditTokens)
            .WithOne(t => t.Store)
            .HasForeignKey(t => t.StoreId);
        
    }
}