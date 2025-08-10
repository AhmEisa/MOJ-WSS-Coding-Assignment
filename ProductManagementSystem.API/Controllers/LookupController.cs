using Microsoft.AspNetCore.Mvc;
using ProductManagementSystem.Application.Services;

namespace ProductManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LookupController : ControllerBase
    {
        private readonly ILookupService _lookupService;

        public LookupController(ILookupService lookupService)
        {
            _lookupService = lookupService;
        }

        // GET: api/lookup/quantity-per-unit
        [HttpGet("quantity-per-unit")]
        public async Task<ActionResult<IEnumerable<object>>> GetQuantityPerUnitValues()
        {
            var values = await _lookupService.GetQuantityPerUnitValuesAsync();
            return Ok(values);
        }
    }
} 