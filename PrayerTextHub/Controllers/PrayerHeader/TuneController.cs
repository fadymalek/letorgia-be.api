using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Infrastructure.Entities;
using PrayerTextHub.Infrastructure;
using PrayerTextHub.Application.Services.ServicesInterface.ServicesHeader;
using PrayerTextHub.Application.DTOs.TuneDtos;
using Microsoft.AspNetCore.Authorization;

namespace PrayerTextHub.Controllers.PrayerHeader
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TuneController : ControllerBase
    {
        private readonly ITuneService _tuneService;

        public TuneController(ITuneService tuneService)
        {
            _tuneService = tuneService;
        }

        [HttpGet("GetAllTunes")]
        public IActionResult GetAll()
        {
            var response = _tuneService.GetAllTunes();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpPost("AddTune")]
        public async Task<IActionResult> CreateTune([FromBody] CreateTuneDto createTuneDto)
        {
            var result = await _tuneService.CreateTuneAsync(createTuneDto);

            if (!result.Result)
            {
                return StatusCode(500, result);
            }

            return Ok(result);
        }

    }
}
