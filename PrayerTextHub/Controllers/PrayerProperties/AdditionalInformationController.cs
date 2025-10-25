using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.AdditionalInformationDtos;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AdditionalInformationController : ControllerBase
    {
        private readonly IAdditionalInformationService _additionalInformationService;

        public AdditionalInformationController(IAdditionalInformationService additionalInformationService)
        {
            _additionalInformationService = additionalInformationService;
        }

        [HttpGet("GetAllAdditionalInformations")]
        public IActionResult GetAll()
        {
            var response = _additionalInformationService.GetAllAdditionalInformations();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpPost("AddAdditionalInformation")]
        public async Task<IActionResult> CreateAdditionalInformation([FromBody] CreateAdditionalInformationDto createAdditionalInformationDto)
        {
            var response = await _additionalInformationService.CreateAdditionalInformationAsync(createAdditionalInformationDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
