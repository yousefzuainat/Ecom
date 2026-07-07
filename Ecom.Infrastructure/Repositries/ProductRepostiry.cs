using AutoMapper;
using Ecom.Core.DTO;
using Ecom.Core.Entity.Product;
using Ecom.Core.interfaces;
using Ecom.Core.Serviecs;
using Ecom.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Infrastructure.Repositries
{
    public  class ProductRepostiry : GenericRepstiry<Product>, IProductRepostiry
    {
        private readonly AppDbContext context;
        private readonly IMapper mapper;
        private readonly IImagesManagmentService imageService;
        public ProductRepostiry(AppDbContext context, IMapper mapper, IImagesManagmentService imageService) : base(context)
        {
            this.context = context;
            this.mapper = mapper;
            this.imageService = imageService;
        }

        public async Task<bool> AddAsync(AddProudctDTO addProudctDTO)
        {
            if (addProudctDTO == null)
            {
                return false;
            }

            var Product = mapper.Map<Product>(addProudctDTO);
           
            await context.Products.AddAsync(Product);

            await context.SaveChangesAsync();

            var imgPaths = await imageService.UploadImagesAsync(addProudctDTO.Photo, addProudctDTO.Name);

            var photos = imgPaths.Select(imgName => new Photo
            {
                ImgName = imgName,
                ProductId = Product.Id,
            }).ToList();


            await context.photos.AddRangeAsync(photos);
            await context.SaveChangesAsync();

            return true;
        }
    }
}

