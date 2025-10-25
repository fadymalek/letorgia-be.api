using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.PrayerContemplation;
using PrayerTextHub.Application.DTOs.PrayerExplanation;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PrayerExplanationController : ControllerBase
    {
        private readonly IPrayerExplanationService _prayerExplanationService;

        public PrayerExplanationController(IPrayerExplanationService prayerExplanationService)
        {
            _prayerExplanationService = prayerExplanationService;
        }
        [HttpGet("GetAllPrayerExplanations")]
        public IActionResult GetAll()
        {
            var response = _prayerExplanationService.GetAllPrayerExplanations();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }
        [HttpPost("AddPrayerExplanation")]
        public async Task<IActionResult> CreatePrayerContemplation([FromBody] CreatedPrayerExplanationDto createdPrayerExplanationDto)
        {
            var response = await _prayerExplanationService.CreatePrayerExplanationAsync(createdPrayerExplanationDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
