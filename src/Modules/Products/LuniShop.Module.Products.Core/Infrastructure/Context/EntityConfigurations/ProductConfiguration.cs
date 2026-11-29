using LuniShop.Module.Products.Core.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LuniShop.Module.Products.Core.Infrastructure.Context.EntityConfigurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder
            .HasKey(x => x.Id);

        builder
            .Property(x => x.Name)
            .HasMaxLength(256);

        builder
            .HasMany(x => x.Categories)
            .WithMany();

        builder.OwnsOne(x => x.Price, money =>
        {
            money
                .Property(x => x.Amount)
                .HasPrecision(8, 2);

            money
                .Property(x => x.Currency)
                .HasMaxLength(3);
        });
    }
}
