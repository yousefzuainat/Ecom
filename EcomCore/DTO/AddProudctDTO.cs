using Microsoft.AspNetCore.Http;

namespace Ecom.Core.DTO
{
    public record AddProudctDTO
    {
        public String Name { get; set; }

        public String Description { get; set; }

        public decimal NewPrice { get; set; }

        public decimal OldPrice { get; set; }

        public int CategoryId { get; set; }


        public IFormFileCollection Photo { get; set; }


    }
}
