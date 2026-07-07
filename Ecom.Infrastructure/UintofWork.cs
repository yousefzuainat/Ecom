using AutoMapper;
using Ecom.Core.interfaces;
using Ecom.Core.Serviecs;
using Ecom.Infrastructure.Data;
using Ecom.Infrastructure.Repositries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecom.Infrastructure
{
    public class UintofWork : IUnitofWork
    {
        private readonly AppDbContext _context;

        private readonly IMapper _mapper;

        private readonly IImagesManagmentService _imageService;
        public IProductRepostiry ProductRepostiry { get; }

        public ICatergoryRepostiry CatergoryRepostiry { get; }

        public IphotoRepostiry IphotoRepostiry { get; }

        public UintofWork(AppDbContext context, IImagesManagmentService imageService, IMapper mapper)
        {

           _mapper = mapper;
            _context = context;
            _imageService = imageService;

            CatergoryRepostiry = new CatergoryRepostiry(_context);
            ProductRepostiry = new ProductRepostiry(_context, _mapper, _imageService);
            IphotoRepostiry = new PhotoRepostiry(_context);
        }
    }
}
