using Ecom.Core.DTO;
using Ecom.Core.Entity.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecom.Core.interfaces
{
    public interface IProductRepostiry : IGenericRepstiry<Product>
    {
        Task<bool> AddAsync(AddProudctDTO addProudctDTO);

    }
}
