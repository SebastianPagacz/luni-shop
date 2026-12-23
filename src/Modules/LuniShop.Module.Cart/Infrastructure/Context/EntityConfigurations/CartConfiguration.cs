using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LuniShop.Module.Cart.Infrastructure.Context.EntityConfigurations;

public class CartConfiguration : IEntityTypeConfiguration<Domain.Models.Cart>
{
    public void Configure(EntityTypeBuilder<Domain.Models.Cart> builder)
    {
        builder.HasKey(x => x.Id);
    }
}
