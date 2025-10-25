using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.WeekDayDtos;
using PrayerTextHub.Application.DTOs.WordPropertyDtos;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class WordPropertyController : ControllerBase
    {
        private readonly IWordPropertyService _wordPropertyService;

        public WordPropertyController(IWordPropertyService wordPropertyService)
        {
            _wordPropertyService = wordPropertyService;
        }

        [HttpGet("GetAllWordProperties")]
        public IActionResult GetAll()
        {
            var response = _wordPropertyService.GetAllWordProperties();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }


        [HttpPost("AddًWordProperty")]
        public async Task<IActionResult> CreateWordProperty([FromBody] CreatedWordPropertyDto createdWeekDayDto)
        {
            var response = await _wordPropertyService.CreateWordPropertyAsync(createdWeekDayDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
