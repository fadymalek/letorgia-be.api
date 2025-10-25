using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.SourceDtos;
using PrayerTextHub.Application.DTOs.WeekDayDtos;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class WeekDayController : ControllerBase
    {
        private readonly IWeekDayService _weekDayService;

        public WeekDayController(IWeekDayService weekDayService)
        {
            _weekDayService = weekDayService;
        }
        [HttpGet("GetAllWeekDays")]
        public IActionResult GetAll()
        {
            var response = _weekDayService.GetAllWeekDays();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpPost("AddًWeekDay")]
        public async Task<IActionResult> CreateWeekDay([FromBody] CreatedWeekDayDto createdWeekDayDto)
        {
            var response = await _weekDayService.CreateWeekDayAsync(createdWeekDayDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
