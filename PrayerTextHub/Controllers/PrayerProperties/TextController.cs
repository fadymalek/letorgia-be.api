using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.TextDtos;
using PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TextController : ControllerBase
    {
        private readonly ITextService _textService;

        public TextController(ITextService textService)
        {
            _textService = textService;
        }

        [HttpGet("GetAllText")]
        public IActionResult GetAll()
        {
            var response = _textService.GetAllText();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }


        [HttpPost("AddTexts")]
        public async Task<IActionResult> CreateTexts([FromBody] List<CreatedTextDto> createdTextDtos)
        {
            // Call the service method to handle a list of texts
            var response = await _textService.CreateTextsAsync(createdTextDtos);

            // Check if there were any errors during processing
            if (!response.Result)
            {
                return BadRequest(response.Errors);  // Return any accumulated errors
            }

            // Return a 200 OK response with the successfully created texts
            return Ok(response);
        }
    }
}
