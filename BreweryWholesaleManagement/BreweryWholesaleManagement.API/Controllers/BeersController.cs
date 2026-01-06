using BreweryWholesaleManagement.API.DTOs;
using BreweryWholesaleManagement.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BreweryWholesaleManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BeersController(BeerService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<BeerDto>>> GetAll()
        {
            try
            {
                return Ok(await service.GetAllBeersAsync());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<BeerDto>> Create(CreateBeerDto dto)
        {
            try
            {
                var beer = await service.CreateBeerAsync(dto);
                return CreatedAtAction(nameof(GetAll), new { id = beer.Id }, beer);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await service.DeleteBeerAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
