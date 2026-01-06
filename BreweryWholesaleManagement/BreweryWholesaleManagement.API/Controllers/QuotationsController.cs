using BreweryWholesaleManagement.API.DTOs;
using BreweryWholesaleManagement.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BreweryWholesaleManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuotationsController(QuotationService service) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<QuotationResponseDto>> Calculate(QuotationRequestDto request)
        {
            try
            {
                var result = await service.CalculateQuotationAsync(request);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
