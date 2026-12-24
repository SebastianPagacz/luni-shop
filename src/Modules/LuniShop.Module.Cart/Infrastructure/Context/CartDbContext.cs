using LuniShop.Module.Cart.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace LuniShop.Module.Cart.Infrastructure.context;

public class CartDbContext : DbContext // Zamiast robic to w ten sposob myskle ze rozsadnym rozwiazanime bedzie przesniesenie DB contextu do shared i uzywanie tylko jednej bazy danych, natomaist dane beda przechowywane w osobnych tabelach
{
    public CartDbContext(DbContextOptions<CartDbContext> options) : base(options) {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .ApplyConfigurationsFromAssembly(typeof(CartDbContext).Assembly)
            .HasDefaultSchema("cart");
    }

    public DbSet<ShoppingCart> ShoppingCarts { get; set; }
}
