using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductManagementSystem.Application.Queries;
using ProductManagementSystem.Application.DTOs;

namespace ProductManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatisticsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StatisticsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/statistics
        [HttpGet]
        public async Task<ActionResult<StatisticsDto>> GetStatistics()
        {
            var query = new GetStatisticsQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        // GET: api/statistics/products-needing-reorder
        [HttpGet("products-needing-reorder")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProductsNeedingReorder()
        {
            var query = new GetProductsNeedingReorderQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        // GET: api/statistics/largest-supplier
        [HttpGet("largest-supplier")]
        public async Task<ActionResult<SupplierDto>> GetLargestSupplier()
        {
            var query = new GetLargestSupplierQuery();
            var result = await _mediator.Send(query);
            
            if (result == null)
                return NotFound("No suppliers found");
                
            return Ok(result);
        }

        // GET: api/statistics/product-with-minimum-orders
        [HttpGet("product-with-minimum-orders")]
        public async Task<ActionResult<ProductDto>> GetProductWithMinimumOrders()
        {
            var query = new GetProductWithMinimumOrdersQuery();
            var result = await _mediator.Send(query);
            
            if (result == null)
                return NotFound("No products found");
                
            return Ok(result);
        }
    }
} 