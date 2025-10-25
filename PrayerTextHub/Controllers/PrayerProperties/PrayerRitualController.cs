using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.PrayerExplanation;
using PrayerTextHub.Application.DTOs.PrayerRitualDtos;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PrayerRitualController : ControllerBase
    {
        private readonly IPrayerRitualService _prayerRitualService;

        public PrayerRitualController(IPrayerRitualService prayerRitualService)
        {
            _prayerRitualService = prayerRitualService;
        }
        [HttpGet("GetAllPrayerRituals")]
        public IActionResult GetAll()
        {
            var response = _prayerRitualService.GetAllPrayerRituals();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpPost("AddPrayerRitual")]
        public async Task<IActionResult> CreatePrayerRitual([FromBody] CreatedPrayerRitualDto createdPrayerRitualDto)
        {
            var response = await _prayerRitualService.CreatePrayerRitualAsync(createdPrayerRitualDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
