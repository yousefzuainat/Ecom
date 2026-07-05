using Ecom.Core.interfaces;
using Ecom.Infrastructure.Data;
using Ecom.Infrastructure.Repositries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecom.Infrastructure
{
    public class UintofWork : IUnitofWork
    {
        private readonly AppDbContext context;
        public IProductRepostiry ProductRepostiry { get; }

        public ICatergoryRepostiry CatergoryRepostiry { get; }

        public IphotoRepostiry IphotoRepostiry { get; }

        public UintofWork(AppDbContext context)
        {
            this.context = context;
            CatergoryRepostiry = new CatergoryRepostiry(context);
            ProductRepostiry = new ProductRepostiry(context);
            IphotoRepostiry = new PhotoRepostiry(context);
        }
    }
}
