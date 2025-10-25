using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.PrayerActionDtos;
using PrayerTextHub.Application.DTOs.PrayerAttachmentDtos;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PrayerAttachmentController : ControllerBase
    {
        private readonly IPrayerAttachmentService _prayerAttachmentService;

        public PrayerAttachmentController(IPrayerAttachmentService prayerAttachmentService)
        {
            _prayerAttachmentService = prayerAttachmentService;
        }

        [HttpGet("GetAllPrayerAttachments")]
        public IActionResult GetAll()
        {
            var response = _prayerAttachmentService.GetAllPrayerAttachments();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpPost("AddPrayerAttachment")]
        public async Task<IActionResult> CreatePrayerAttachment([FromForm] CreatedPrayerAttachmentDto  createdPrayerAttachmentDto)
        {
            var response = await _prayerAttachmentService.CreatePrayerActionAsync(createdPrayerAttachmentDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
