using Shared;
using Shared.Dtos.Product;
using Shared.Enums;

namespace Services.Abstraction.Contracts
{
    //Services Deals With DTOS Not Entities
    public interface IProductService
    {
        //GetAllProducts
        Task<PaginatedResult<ProductResultDto>> GetAllProductsAsync(ProductSpecificationParameters parameters);
        //GetAllBrands
        Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync();
        //GetAllTypes
        Task<IEnumerable<TypeResultDto>> GetAllTypesAsync();
        //GetProductById    
        Task<ProductResultDto> GetProductByIdAsync(int id);
    }
}
