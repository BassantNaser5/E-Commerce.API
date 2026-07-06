using E_Commerce.Applecation.Common;
using E_Commerce.Applecation.Contract;
using E_Commerce.Applecation.DTOs.ProductDTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : APIBaseController
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/Products
        [HttpGet]
        public async Task<IActionResult> GetAllProducts(CancellationToken ct)
        {
            var result = await _productService.GetAllProductsAsync(ct);

            if (!result.IsSuccess)
                return BadRequest(result.Errors);

            return Ok(result.data);
        }
        // GET: api/Products/id

        [HttpGet("{id}")]

        public async Task<ActionResult<ProductDTO>> GetProductById(int id, CancellationToken ct = default)
        {
            var result = await _productService.GetProductByIdAsync(id, ct);
            return ToActionResult(result);
        }

        // GET: api/Products/brands
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDTO>>> GetAllBrands(CancellationToken ct = default)
        {
            var result = await _productService.GetAllBrandsAsync(ct);
            return ToActionResult(result);
        }

        // GET: api/Products/types
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDTO>>> GetAllTypes(CancellationToken ct = default)
        {
            var result = await _productService.GetAllTypesAsync(ct);
            return ToActionResult(result);
        }
    }
}
