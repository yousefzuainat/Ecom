using Ecom.Core.Entity.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Ecom.Infrastructure.Config
{
    internal class CategoryConfigration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(x=>x.Name).IsRequired().HasMaxLength(100);


            builder.Property(x => x.Description).IsRequired().HasMaxLength(500);

            builder.HasData(
                new Category { Id = 1, Name = "test", Description = "test description" } 
            );
        }
    }
    
}
