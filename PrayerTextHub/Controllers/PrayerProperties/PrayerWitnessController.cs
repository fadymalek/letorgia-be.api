using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.PrayerRitualDtos;
using PrayerTextHub.Application.DTOs.PrayerWitnessDtos;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PrayerWitnessController : ControllerBase
    {
        private readonly IPrayerWitnessService _prayerWitnessService;
        public PrayerWitnessController(IPrayerWitnessService prayerWitnessService)
        {
            _prayerWitnessService = prayerWitnessService;
        }

        [HttpGet("GetAllPrayerWitnesses")]
        public IActionResult GetAll()
        {
            var response = _prayerWitnessService.GetAllPrayerWitnesses();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpPost("AddPrayerWitness")]
        public async Task<IActionResult> CreatePrayerWitness([FromBody] CreatedPrayerWitnessDto createdPrayerWitnessDto)
        {
            var response = await _prayerWitnessService.CreatePrayerWitnessAsync(createdPrayerWitnessDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
