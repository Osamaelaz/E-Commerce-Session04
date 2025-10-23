using AutoMapper;
using Domain.Contracts;
using Domain.Entities.ProductModule;
using Domain.Execptions;
using Services.Abstraction.Contracts;
using Services.Specifications;
using Shared;
using Shared.Dtos.Product;
using Shared.Enums;

namespace Services.Implementation
{
    internal class ProductService(IUnitOfWork _unitOfWork, IMapper _mapper) : IProductService
    {
        public async Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync()
        {
            //1] UnitOfWork ==>Generic repository ==> GetAllBrandsAsync()
            var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
            //2] Mapping [IEnumrable<ProductBrand> ==> IEnumrable<ProductResultDto>] ==> [AutoMapper]
            var brandsResults = _mapper.Map<IEnumerable<BrandResultDto>>(brands);
            return brandsResults;
        }

        public async Task<PaginatedResult<ProductResultDto>> GetAllProductsAsync(ProductSpecificationParameters parameters)
        {
            var productRepo = _unitOfWork.GetRepository<Product, int>();
            var specification = new ProductWithBrandAndTypeSpecifications(parameters);
            var products = await productRepo.GetAllAsync(specification);//From Database
            var productsResults = _mapper.Map<IEnumerable<ProductResultDto>>(products);
            var pageSize = productsResults.Count();
            var countSpecification = new ProductCountSpecifications(parameters);
            var totalCount = await productRepo.CountAsync(countSpecification);
            return new PaginatedResult<ProductResultDto>(parameters.pageIndex,
                pageSize, totalCount, productsResults);
        }

        public async Task<IEnumerable<TypeResultDto>> GetAllTypesAsync()
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            var typesResults = _mapper.Map<IEnumerable<TypeResultDto>>(types);
            return typesResults;
        }

        public async Task<ProductResultDto> GetProductByIdAsync(int id)
        {
            var specification = new ProductWithBrandAndTypeSpecifications(id);
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(specification);
            //var productResult = _mapper.Map<ProductResultDto>(product);
            //return productResult;
            return product is null ? throw new ProductNotFoundExecption(id) :
                _mapper.Map<ProductResultDto>(product);
        }
    }
}
