using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs;
using PrayerTextHub.Application.Interfaces;
using PrayerTextHub.Infrastructure.Entities;
using PrayerTextHub.Infrastructure;
using PrayerTextHub.Infrastructure.Repositories;
using PrayerTextHub.Application.Services.ServicesInterface.ServicesHeader;
using PrayerTextHub.Application.DTOs.PrayerBelongToDtos;
using Microsoft.AspNetCore.Authorization;

namespace PrayerTextHub.Controllers.PrayerHeader
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PrayBelongToController : ControllerBase
    {
        private readonly IPrayBelongToService _prayBelongToService;

        public PrayBelongToController(IPrayBelongToService prayBelongToService)
        {
            _prayBelongToService = prayBelongToService;
        }

        [HttpGet("GetAllPrayBelongTos")]
        public IActionResult GetAll()
        {
            var response = _prayBelongToService.GetAllPrayBelongTos();

            if (!response.Result)
            {
                return BadRequest(response);  
            }

            return Ok(response);
        }

        [HttpPost("AddPrayBelongTo")]
        public async Task<IActionResult> AddPrayBelongTo([FromBody] CreatePrayBelongTo model)
        {
            var response = await _prayBelongToService.AddPrayBelongToAsync(model);

            if (response.Result)
            {
                return Ok(response);
            }

            return StatusCode(500, response);
        }
    }
}
