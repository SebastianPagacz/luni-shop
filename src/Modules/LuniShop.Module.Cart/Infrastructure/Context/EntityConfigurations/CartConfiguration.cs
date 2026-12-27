using System;
using LuniShop.Module.Cart.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LuniShop.Module.Cart.Infrastructure.Context.EntityConfigurations;

public class CartConfiguration : IEntityTypeConfiguration<ShoppingCart>
{
    public void Configure(EntityTypeBuilder<ShoppingCart> builder)
    {
        builder.HasKey(x => x.Id);

        builder.OwnsOne(x => x.CartItems); // Na razie chyba nie musze tego inaczej konfiguroawac?
    }
}
