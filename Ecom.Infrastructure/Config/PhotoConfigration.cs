using Ecom.Core.Entity.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecom.Infrastructure.Config
{
    public class PhotoConfigration : IEntityTypeConfiguration<Photo>
    {
        public void Configure(EntityTypeBuilder<Photo> builder)
        {
            builder.Property(p => p.ImgName)
                .IsRequired()
                .HasMaxLength(200);


            builder.HasData(

                new Photo { Id = 1, ImgName = "test.jpg", ProductId = 1 }
            );
        

        }
    }
}
