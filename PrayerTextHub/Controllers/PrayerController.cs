using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Infrastructure.Consts;
using PrayerTextHub.Application.DTOs;
using PrayerTextHub.Application.Interfaces;
using PrayerTextHub.Application.Services.ServicesInterface;
using PrayerTextHub.Infrastructure.Entities;
using PrayerTextHub.Infrastructure;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerDtos;
using Microsoft.AspNetCore.Authorization;

namespace PrayerTextHub.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PrayerController : ControllerBase
    {
        private readonly IPrayerService _prayerService;

        public PrayerController(IPrayerService prayerService)
        {
            _prayerService = prayerService;
        }

        [HttpPost("AddPrayer")]
        public async Task<IActionResult> AddPrayer([FromBody] CreatePrayerDto createPrayerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new BaseResponseWithData<PrayerDto>
                {
                    Result = false,
                    Errors = ModelState.SelectMany(x => x.Value.Errors.Select(e => new Error
                    {
                        ErrorMSG = e.ErrorMessage,
                        ErrorCode = "400"
                    })).ToList()
                });
            }

            var response = await _prayerService.AddPrayerAsync(createPrayerDto);

            if (response.Result)
            {
                return CreatedAtAction(nameof(AddPrayer), new { id = response.Data.Id }, response);
            }
            else
            {
                return Ok(response);
            }
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var response = _prayerService.GetAll();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpGet("{id}")]
        public IActionResult GetPrayerById(int id)
        {
            var result = _prayerService.GetById(id);

            if (!result.Result)
            {
                if (result.Errors.Any(e => e.ErrorCode == "NotFound"))
                {
                    return NotFound(result.Errors);
                }

                return BadRequest(result.Errors);
            }

            return Ok(result.Data);
        }

        [HttpGet("{prayerId}/record-counts")]
        public async Task<IActionResult> GetRecordsCountByPrayerId(int prayerId)
        {
            var result = await _prayerService.GetRecordsCountByPrayerIdAsync(prayerId);
            if (result == null)
            {
                return NotFound(); 
            }
            return Ok(result);
        }

    }
}
