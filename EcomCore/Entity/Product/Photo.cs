using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Ecom.Core.Entity.Product
{
    public class Photo : BaseEntity<int>
    {
        public String ImgName { get; set; }

        public int ProductId { get; set; }
        //[ForeignKey(nameof(ProductId))]

        //public virtual Product Product { get; set; } 
        // Navigation property to the Product entity & Lazy loading enabled
    }

}
