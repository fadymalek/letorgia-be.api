using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.PrayerNameDtos;
using PrayerTextHub.Application.Services.ServicesInterface.IServicesHeader;

namespace PrayerTextHub.Controllers.PrayerHeader
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrayerNameController : ControllerBase
    {
        private readonly IPrayerNameService _prayerNameService;

        public PrayerNameController(IPrayerNameService prayerNameService)
        {
            _prayerNameService = prayerNameService;
        }

        [HttpGet("GetAllPrayerNames")]
        public IActionResult GetAll()
        {
            var response = _prayerNameService.GetAllPrayerNames();
            if (!response.Result)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }

        [HttpPost("AddPrayerName")]
        public async Task<IActionResult> CreatePrayerName([FromBody] CreatePrayerNameDto createPrayerNameDto)
        {
            var response = await _prayerNameService.CreatePrayerNameAsync(createPrayerNameDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var response = _prayerNameService.GetById(id);

            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }

            return Ok(response.Data);
        }
    }
}
