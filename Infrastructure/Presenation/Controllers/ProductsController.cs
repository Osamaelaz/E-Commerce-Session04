using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Abstraction.Contracts;
using Shared;
using Shared.Dtos.Product;
using Shared.ErrorModels;

namespace Presenation.Controllers
{
    // ProductController ==> ProductService  ==> ProductWithBrandAndTypeSpecifications  ==> BaseSpecifications
    // ==> ProdductWithBrandAndTypeSpecifications ==> IUnitOfWork ==> GenericRepository ==> SpecificationEvaluator
    // ==> EF Core DbContext ==> Database
    // ==> ProductCountSpecifications ==> BaseSpecifications ==> IUnitOfWork ==> GenericRepository ==> SpecificationEvaluator 
    // ==> EF Core DbContext ==> Database

    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController(IServiceManager _serviceManager) : ControllerBase
    {
        //EndPoint ==> Get All Products
        [HttpGet]//BaseURL/api/Products
        public async Task<ActionResult<PaginatedResult<ProductResultDto>>> GetAllProductsAsync(
            [FromQuery] ProductSpecificationParameters parameters)//Should Me From Query Because We Do not send in Body
            => Ok(await _serviceManager.ProductService.GetAllProductsAsync(parameters));

        //EndPoint ==> Get All ProductBrands
        [HttpGet("Brands")]//BaseURL/api/Products/Brands
        public async Task<ActionResult<IEnumerable<BrandResultDto>>> GetAllBrandsAsync()
            => Ok(await _serviceManager.ProductService.GetAllBrandsAsync());

        //EndPoint ==> Get All ProductsTypes
        [HttpGet("Types")]//BaseURL/api/Products/Types
        public async Task<ActionResult<IEnumerable<TypeResultDto>>> GetAllTypesAsync()
            => Ok(await _serviceManager.ProductService.GetAllTypesAsync());

        [ProducesResponseType(typeof(ProductResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorDetails), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ErrorDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(VaildationErrorResponse), StatusCodes.Status400BadRequest)]
        //EndPoint ==> Get Product By Id
        [HttpGet("{id:int}")]//BaseURL/api/Products/5
        public async Task<ActionResult<ProductResultDto>> GetProductByIdAsync(int id)
            => Ok(await _serviceManager.ProductService.GetProductByIdAsync(id));

    }
}
