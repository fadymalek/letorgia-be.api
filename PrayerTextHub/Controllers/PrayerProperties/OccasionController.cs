using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.HistoricalDateDtos;
using PrayerTextHub.Application.DTOs.OccasionDtos;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OccasionController : ControllerBase
    {
        private readonly IOccasionService _occasionService;

        public OccasionController(IOccasionService occasionService)
        {
            _occasionService = occasionService;
        }
        [HttpGet("GetAllOccasions")]
        public IActionResult GetAll()
        {
            var response = _occasionService.GetAllOccasions();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }
        [HttpPost("AddOcassion")]
        public async Task<IActionResult> CreateOcassion([FromBody] CreatedOccasionDto createdOccasionDto)
        {
            var response = await _occasionService.CreateHistoricalDateAsync(createdOccasionDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
