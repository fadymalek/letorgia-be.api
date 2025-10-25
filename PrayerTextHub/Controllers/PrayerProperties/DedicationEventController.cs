using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.DedicationEventDtos;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DedicationEventController : ControllerBase
    {
        private readonly IDedicationEventService _dedicationEventService;

        public DedicationEventController(IDedicationEventService dedicationEventService)
        {
            _dedicationEventService = dedicationEventService;
        }

        [HttpGet("GetAllDedicationEvents")]
        public IActionResult GetAll()
        {
            var response = _dedicationEventService.GetAllDedicationEvents();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpPost("AddDedicationEvent")]
        public async Task<IActionResult> CreateDedicationEvent([FromBody] CreateDedicationEventDto createDedicationEventDto)
        {
            var response = await _dedicationEventService.CreateDedicationEventAsync(createDedicationEventDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
