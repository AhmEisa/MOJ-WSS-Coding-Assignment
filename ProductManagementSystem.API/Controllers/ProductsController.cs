using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductManagementSystem.Application.Commands;
using ProductManagementSystem.Application.Queries;
using ProductManagementSystem.Application.DTOs;

namespace ProductManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            var query = new GetAllProductsQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            var query = new GetProductByIdQuery { Id = id };
            var result = await _mediator.Send(query);
            
            if (result == null)
                return NotFound();
                
            return Ok(result);
        }

        // GET: api/products/search?term=searchterm
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> SearchProducts([FromQuery] string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return BadRequest("Search term is required");

            var query = new SearchProductsQuery { SearchTerm = term };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        // GET: api/products/reorder
        [HttpGet("reorder")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProductsNeedingReorder()
        {
            var query = new GetProductsNeedingReorderQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        // GET: api/products/minimum-orders
        [HttpGet("minimum-orders")]
        public async Task<ActionResult<ProductDto>> GetProductWithMinimumOrders()
        {
            var query = new GetProductWithMinimumOrdersQuery();
            var result = await _mediator.Send(query);
            
            if (result == null)
                return NotFound("No products found");
                
            return Ok(result);
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<ProductDto>> CreateProduct([FromBody] CreateProductDto createProductDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new CreateProductCommand
            {
                Name = createProductDto.Name,
                QuantityPerUnit = createProductDto.QuantityPerUnit,
                ReorderLevel = createProductDto.ReorderLevel,
                SupplierId = createProductDto.SupplierId,
                UnitPrice = createProductDto.UnitPrice,
                UnitsInStock = createProductDto.UnitsInStock,
                UnitsOnOrder = createProductDto.UnitsOnOrder
            };

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetProduct), new { id = result.Id }, result);
        }

        // PUT: api/products/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto updateProductDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new UpdateProductCommand
            {
                Id = id,
                Name = updateProductDto.Name,
                QuantityPerUnit = updateProductDto.QuantityPerUnit,
                ReorderLevel = updateProductDto.ReorderLevel,
                SupplierId = updateProductDto.SupplierId,
                UnitPrice = updateProductDto.UnitPrice,
                UnitsInStock = updateProductDto.UnitsInStock,
                UnitsOnOrder = updateProductDto.UnitsOnOrder
            };

            var result = await _mediator.Send(command);
            
            if (result == null)
                return NotFound();
                
            return NoContent();
        }

        // DELETE: api/products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var command = new DeleteProductCommand { Id = id };
            var result = await _mediator.Send(command);
            
            if (!result)
                return NotFound();
                
            return NoContent();
        }
    }
} 