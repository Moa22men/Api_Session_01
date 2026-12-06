using AutoMapper;
using DominLayer.Contracts;
using DominLayer.Models;
using Service.Specifications;
using ServiceAbstraction;
using ServiceAbstraction.Common;
using ServiceAbstraction.QueryParams;
using Shared.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DominLayer.Exceptions;

namespace Service
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _unitOfWork.GetRepository<Product, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<Product>, IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var spec = new ProductSpecification(id);
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(spec);

            if (product is null)
                throw new ProductNotFoundException(id);

            return _mapper.Map<Product, ProductDto>(product);
        }

        public async Task<PaginatedResult<ProductDto>> GetAllProductsAsync(ProductQueryParameters parameters)
        {
            var spec = new ProductSpecification(parameters);
            var countSpec = new ProductCountSpecification(parameters);

            var products = await _unitOfWork.GetRepository<Product, int>().GetAllAsync(spec);
            var totalCount = await _unitOfWork.GetRepository<Product, int>().CountAsync(countSpec);

            var data = _mapper.Map<IEnumerable<Product>, IEnumerable<ProductDto>>(products);

            return new PaginatedResult<ProductDto>(
                parameters.PageIndex,
                parameters.PageSize,
                totalCount,
                data);
        }
    }
}