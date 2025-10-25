using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.OccasionDtos;
using PrayerTextHub.Application.DTOs.PrayerActionDtos;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PrayerActionController : ControllerBase
    {
        private readonly IPrayerActionService _prayerActionService;

        public PrayerActionController(IPrayerActionService prayerActionService)
        {
            _prayerActionService = prayerActionService;
        }


        [HttpGet("GetAllPrayerActions")]
        public IActionResult GetAll()
        {
            var response = _prayerActionService.GetAllPrayerActions();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }


        [HttpPost("AddPrayerAction")]
        public async Task<IActionResult> CreatePrayerAction([FromBody] CreatePrayerActionDto createPrayerActionDto)
        {
            var response = await _prayerActionService.CreatePrayerActionAsync(createPrayerActionDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
