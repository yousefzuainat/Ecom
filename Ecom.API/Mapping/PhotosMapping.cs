using AutoMapper;
using Ecom.Core.DTO;
using Ecom.Core.Entity.Product;

namespace Ecom.API.Mapping
{
    public class PhotosMapping : Profile
    {
        public PhotosMapping()
        {
            CreateMap<PhotosDTO, Photo>().ReverseMap();
        }
        
    }
}
