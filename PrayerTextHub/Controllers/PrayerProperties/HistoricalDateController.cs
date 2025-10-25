using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.HistoricalDateDtos;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class HistoricalDateController : ControllerBase
    {
        private readonly IHistoricalDateService _historicalDateService;

        public HistoricalDateController(IHistoricalDateService historicalDateService)
        {
            _historicalDateService = historicalDateService;
        }

        [HttpGet("GetAllHistoricalDates")]
        public IActionResult GetAll()
        {
            var response = _historicalDateService.GetAllHistoricalDates();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpPost("AddHistoricalDate")]
        public async Task<IActionResult> CreateHistoricalDate([FromBody] CreateHistoricalDateDto createHistoricalDateDto)
        {
            var response = await _historicalDateService.CreateHistoricalDateAsync(createHistoricalDateDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
