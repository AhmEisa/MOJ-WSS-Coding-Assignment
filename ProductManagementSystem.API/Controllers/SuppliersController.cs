using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductManagementSystem.Application.Commands;
using ProductManagementSystem.Application.Queries;
using ProductManagementSystem.Application.DTOs;

namespace ProductManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SuppliersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SuppliersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/suppliers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SupplierDto>>> GetSuppliers()
        {
            var query = new GetAllSuppliersQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        // GET: api/suppliers/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SupplierDto>> GetSupplier(int id)
        {
            var query = new GetSupplierByIdQuery { Id = id };
            var result = await _mediator.Send(query);
            
            if (result == null)
                return NotFound();
                
            return Ok(result);
        }

        // GET: api/suppliers/largest
        [HttpGet("largest")]
        public async Task<ActionResult<SupplierDto>> GetLargestSupplier()
        {
            var query = new GetLargestSupplierQuery();
            var result = await _mediator.Send(query);
            
            if (result == null)
                return NotFound("No suppliers found");
                
            return Ok(result);
        }

        // POST: api/suppliers
        [HttpPost]
        public async Task<ActionResult<SupplierDto>> CreateSupplier([FromBody] CreateSupplierDto createSupplierDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new CreateSupplierCommand
            {
                Name = createSupplierDto.Name
            };

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetSupplier), new { id = result.Id }, result);
        }

        // PUT: api/suppliers/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSupplier(int id, [FromBody] UpdateSupplierDto updateSupplierDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new UpdateSupplierCommand
            {
                Id = id,
                Name = updateSupplierDto.Name
            };

            var result = await _mediator.Send(command);
            
            if (result == null)
                return NotFound();
                
            return NoContent();
        }

        // DELETE: api/suppliers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            var command = new DeleteSupplierCommand { Id = id };
            var result = await _mediator.Send(command);
            
            if (!result)
                return NotFound();
                
            return NoContent();
        }
    }
} 