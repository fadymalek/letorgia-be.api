using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.DTOs.AttendanceRecord;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;

namespace PrayerTextHub.Controllers.PrayerProperties
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceRecordController : ControllerBase
    {
        private readonly IAttendanceRecordService _attendanceRecordService;
        public AttendanceRecordController(IAttendanceRecordService attendanceRecordService)
        {
            _attendanceRecordService = attendanceRecordService;
        }

        [HttpGet("GetAllAttendanceRecords")]
        public IActionResult GetAll()
        {
            var response = _attendanceRecordService.GetAllAttendanceRecords();

            if (!response.Result)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpPost("AddAttendanceRecord")]
        public async Task<IActionResult> CreateAttendanceRecord([FromBody] CreateAttendanceRecordDto createAttendanceRecordDto)
        {
            var response = await _attendanceRecordService.CreateAttendanceRecordAsync(createAttendanceRecordDto);
            if (!response.Result)
            {
                return BadRequest(response.Errors);
            }
            return Ok(response);
        }
    }
}
