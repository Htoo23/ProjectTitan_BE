using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectTitan.Application.Contracts;
using ProjectTitan.Application.Interfaces;
using ProjectTitan.Application.Models;

namespace ProjectTitan.Api.Controllers
{
    /// <summary>
    /// Provides endpoints for managing products.  Creation is restricted to
    /// administrators and managers while listing is available to all
    /// authenticated users.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        /// <summary>
        /// Gets a list of all products.  Requires authentication.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll(CancellationToken cancellationToken)
        {
            var products = await _productService.GetAllAsync(cancellationToken);
            return Ok(products);
        }

        /// <summary>
        /// Creates a new product.  Only administrators and managers are allowed
        /// to invoke this action.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Administrator,Manager")]
        public async Task<ActionResult<ProductDto>> Create(CreateProductRequest request, CancellationToken cancellationToken)
        {
            var product = await _productService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetAll), new { id = product.Id }, product);
        }
    }
}