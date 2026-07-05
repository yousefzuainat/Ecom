using Ecom.Core.Entity.Product;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Ecom.Core.DTO
{
    public record ProductDTO
    {
        public String Name { get; set; }

        public String Description { get; set; }

        public decimal Price { get; set; }

        public String CategoryName { get; set; }


        public virtual List<PhotosDTO> Photos { get; set; }
    }

}
