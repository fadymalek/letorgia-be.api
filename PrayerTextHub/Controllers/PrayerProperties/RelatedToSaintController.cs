using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs._ٌRelatedTopicsDtos;
using PrayerTextHub.Application.DTOs.RelatedToSaintDtos;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RelatedToSaintController : ControllerBase
    {
        private readonly IRelatedToSaintService _relatedToSaintService;

        public RelatedToSaintController(IRelatedToSaintService relatedToSaintService)
        {
            _relatedToSaintService = relatedToSaintService;
        }

        [HttpGet("GetAllRelatedToSaints")]
        public IActionResult GetAll()
        {
            var response = _relatedToSaintService.GetAllRelatedToSaints();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }
        [HttpPost("AddRelatedToSaint")]
        public async Task<IActionResult> CreateRelatedToSaint([FromBody] CreatedRelatedToSaintDto createdRelatedToSaintDto)
        {
            var response = await _relatedToSaintService.CreateRelatedToSaintAsync(createdRelatedToSaintDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
