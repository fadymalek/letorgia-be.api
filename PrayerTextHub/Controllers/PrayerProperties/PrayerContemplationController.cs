using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.PrayerAttachmentDtos;
using PrayerTextHub.Application.DTOs.PrayerContemplation;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PrayerContemplationController : ControllerBase
    {
        private readonly IPrayerContemplationService _prayerContemplationService;
        public PrayerContemplationController(IPrayerContemplationService prayerContemplationService)
        {
            _prayerContemplationService = prayerContemplationService;
        }
        [HttpGet("GetAllPrayerContemplations")]
        public IActionResult GetAll()
        {
            var response = _prayerContemplationService.GetAllPrayerContemplations();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }


        [HttpPost("AddPrayerContemplation")]
        public async Task<IActionResult> CreatePrayerContemplation([FromBody] CreatedPrayerContemplationDto createdPrayerContemplationDto)
        {
            var response = await _prayerContemplationService.CreatePrayerContemplationAsync(createdPrayerContemplationDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
