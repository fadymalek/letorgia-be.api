using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.Interfaces;
using PrayerTextHub.Infrastructure.Entities;
using PrayerTextHub.Infrastructure;
using PrayerTextHub.Infrastructure.Repositories;
using PrayerTextHub.Application.Services.ServicesImplemenation;
using PrayerTextHub.Application.Services.ServicesInterface.ServicesHeader;
using PrayerTextHub.Application.DTOs.PrayerTypeDtos;
using Microsoft.AspNetCore.Authorization;
using Azure;

namespace PrayerTextHub.Controllers.PrayerHeader
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PrayTypeController : ControllerBase
    {
        private readonly IPrayTypeService _prayTypeService;

        public PrayTypeController(IPrayTypeService prayTypeService)
        {
           _prayTypeService = prayTypeService;
        }

        [HttpGet("GetAllPrayType")]
        public IActionResult GetAll()
        {
            var response = _prayTypeService.GetAllPrayType();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpPost("AddPrayType")]
        public async Task<IActionResult> CreatePrayType(CreatePrayerTypeDto dto)
        {
            var result = await _prayTypeService.CreatePrayTypeAsync(dto);

            if (result.Result)
            {
                return Ok(result);
            }

            return StatusCode(500, result);
        }
    }
}
