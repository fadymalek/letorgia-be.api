using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.ChristDateDtos;
using PrayerTextHub.Application.Services.ServicesInterface.SerciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ChristDateController : ControllerBase
    {

        private readonly IChristDateService _christDateService;

        public ChristDateController(IChristDateService christDateService)
        {
            _christDateService = christDateService;
        }

        [HttpGet("GetAllChristDates")]
        public IActionResult GetAll()
        {
            var response = _christDateService.GetAllChristDates();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpPost("AddChristDate")]
        public async Task<IActionResult> CreateChristDate([FromBody] CreateChristDateDto createChristDateDto)
        {
            var response = await _christDateService.CreateChristDateAsync(createChristDateDto);
            if(!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
