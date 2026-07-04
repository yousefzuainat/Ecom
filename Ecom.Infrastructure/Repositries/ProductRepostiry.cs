using Ecom.Core.Entity.Product;
using Ecom.Core.interfaces;
using Ecom.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecom.Infrastructure.Repositries
{
    internal class ProductRepostiry : GenericRepstiry<Product>, IProductRepostiry
    {
        public ProductRepostiry(AppDbContext context) : base(context)
        {
        }
    }
}
