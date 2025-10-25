using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.CriticizeResponseDto;
using PrayerTextHub.Application.DTOs.DedicationEventDtos;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CriticizeController : ControllerBase
    {
        private readonly ICriticizeService _criticizeService;

        public CriticizeController(ICriticizeService criticizeService)
        {
            _criticizeService = criticizeService;
        }
        [HttpGet("GetAllCriticize")]
        public IActionResult GetAll()
        {
            var response = _criticizeService.GetAllCriticize();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpPost("AddCritizie")]
        public async Task<IActionResult> CreateCritizie([FromBody] CreateCriticizeDto createCriticizeDto)
        {
            var response = await _criticizeService.CreatecCiticize(createCriticizeDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
