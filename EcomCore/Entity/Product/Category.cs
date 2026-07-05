using System;
using System.Collections.Generic;
using System.Text;

namespace Ecom.Core.Entity.Product
{
    public class Category : BaseEntity<int>
    {
        public string Name { get; set; }

        public String Description { get; set; }


        //public virtual ICollection<Product> Products { get; set; } = new HashSet<Product>();
        // Navigation property to the Product entity & Lazy loading enabled

    }
}
