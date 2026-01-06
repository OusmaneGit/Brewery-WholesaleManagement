using BreweryWholesaleManagement.API.DTOs;
using BreweryWholesaleManagement.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BreweryWholesaleManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WholesalersController(WholesalerService service) : ControllerBase
    {
        [HttpPost("{wholesalerId}/beers")]
        public async Task<IActionResult> AddBeer(int wholesalerId, AddBeerToWholesalerDto dto)
        {
            try
            {
                await service.AddBeerToWholesalerAsync(wholesalerId, dto);
                return Ok();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("{wholesalerId}/beers/{beerId}")]
        public async Task<IActionResult> UpdateStock(int wholesalerId, int beerId, UpdateStockDto dto)
        {
            try
            {
                await service.UpdateStockAsync(wholesalerId, beerId, dto.Quantity);
                return Ok();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }
    }
}
