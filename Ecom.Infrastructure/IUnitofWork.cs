using Ecom.Core.interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecom.Infrastructure
{
    internal interface UnitofWork
    {
        public IProductRepostiry ProductRepostiry { get; }

        public ICatergoryRepostiry CatergoryRepostiry { get; }

        public IphotoRepostiry IphotoRepostiry { get; }


    }
}
