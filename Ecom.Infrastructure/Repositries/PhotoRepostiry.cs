using Ecom.Core.Entity.Product;
using Ecom.Core.interfaces;
using Ecom.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecom.Infrastructure.Repositries
{
    internal class PhotoRepostiry : GenericRepstiry<Photo>, IphotoRepostiry
    {
        public PhotoRepostiry(AppDbContext context) : base(context)
        {
        }
    }
}
