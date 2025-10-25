using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.CopticDateDtos;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CopticDateController : ControllerBase
    {
        private readonly ICopticDateService _copticDateService;

        public CopticDateController(ICopticDateService copticDateService)
        {
            _copticDateService = copticDateService;
        }

        [HttpGet("GetAllCopticDates")]
        public IActionResult GetAll()
        {
            var response = _copticDateService.GetAllCopticDates();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpPost("AddCopticDate")]
        public async Task<IActionResult> CreateCopticDate([FromBody] CreateCopticDateDto createCopticDateDto)
        {
            var response = await _copticDateService.CreateCopticDateAsync(createCopticDateDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
