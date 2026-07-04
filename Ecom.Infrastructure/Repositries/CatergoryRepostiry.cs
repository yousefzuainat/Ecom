using Ecom.Core.Entity.Product;
using Ecom.Core.interfaces;
using Ecom.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecom.Infrastructure.Repositries
{
    public class CatergoryRepostiry : GenericRepstiry<Category>, ICatergoryRepostiry
    {
        public CatergoryRepostiry(AppDbContext context) : base(context)
        {

        }
    }
}
