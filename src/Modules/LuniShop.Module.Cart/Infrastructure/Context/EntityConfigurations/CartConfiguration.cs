using LuniShop.Module.Cart.Domain.Models;
using LuniShop.Module.Cart.Domain.Primitives;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LuniShop.Module.Cart.Infrastructure.Context.EntityConfigurations;

public class CartConfiguration : IEntityTypeConfiguration<ShoppingCart>
{
    public void Configure(EntityTypeBuilder<ShoppingCart> builder)
    {
        builder.HasKey(x => x.Id);

        builder.OwnsMany(x => x.CartItems, item =>
        {
            item.ToTable("ShoppingCartItems");
            item.WithOwner().HasForeignKey("ShoppingCartId");
            item.HasKey("ShoppingCartId", nameof(ShoppingCartItem.ProductId));
            item.Property(x => x.ProductId).ValueGeneratedNever();
        });
    }
}
