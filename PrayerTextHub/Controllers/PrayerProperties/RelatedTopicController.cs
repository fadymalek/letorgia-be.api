using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs._ٌRelatedTopicsDtos;
using PrayerTextHub.Application.DTOs.PrayerWitnessDtos;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RelatedTopicController : ControllerBase
    {
        private readonly IRelatedTopicService _relatedTopicService;
        public RelatedTopicController(IRelatedTopicService relatedTopicService)
        {
            _relatedTopicService= relatedTopicService;
        }
        [HttpGet("GetAllRelatedTopics")]
        public IActionResult GetAll()
        {
            var response = _relatedTopicService.GetAllRelatedTopics();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpPost("AddRelatedTopic")]
        public async Task<IActionResult> CreateRelatedTopic ([FromBody] CreatedRelatedTopicDto createdRelatedTopicDto)
        {
            var response = await _relatedTopicService.CreateRelatedTopicAsync(createdRelatedTopicDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
