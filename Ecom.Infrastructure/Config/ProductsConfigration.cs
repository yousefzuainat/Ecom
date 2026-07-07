using Ecom.Core.Entity.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecom.Infrastructure.Config
{
    internal class ProductsConfigration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Description)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(p => p.NewPrice)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(p => p.OldPrice)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.HasData(
                     new Product { Id = 1, Name = "test 1", Description = "Test description 1", NewPrice = 0m, OldPrice = 0m, CategoryId = 1 }
                );

        }
    }
}
