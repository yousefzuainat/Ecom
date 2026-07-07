using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Ecom.Core.Entity.Product
{
    public class Product : BaseEntity<int>
    {
        public String Name { get; set; }

        public String Description { get; set; }


        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public virtual Category Category { get; set; } // Navigation property to the Category entity & Lazy loading enabled

        public virtual List<Photo> Photos { get; set; }


        public decimal NewPrice { get; set; }

        public decimal OldPrice { get; set; }

    }
}
