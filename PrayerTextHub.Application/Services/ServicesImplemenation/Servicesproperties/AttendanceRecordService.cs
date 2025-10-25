using AutoMapper;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.AttendanceRecord;
using PrayerTextHub.Application.Interfaces;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties
{
    public class AttendanceRecordService : IAttendanceRecordService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public AttendanceRecordService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        private string GetUserId()
        {
            // Get the current HttpContext
            var httpContext = _httpContextAccessor.HttpContext;

            if (httpContext != null)
            {
                // Retrieve the uid claim
                var userIdClaim = httpContext.User.FindFirst("uid");

                if (userIdClaim != null)
                {
                    return userIdClaim.Value; // Return the value of the claim
                }
            }

            return null; // or throw an exception if preferred
        }

        public async Task<BaseResponseWithoutData<AttendanceRecord>> CreateAttendanceRecordAsync(CreateAttendanceRecordDto createAttendanceRecordDto)
        {
            var response = new BaseResponseWithoutData<AttendanceRecord>
            {
                Errors = new List<Error>()
            };

            var userId = GetUserId();


            var prayer = await _unitOfWork.Prayers.GetByIdAsync(createAttendanceRecordDto.PrayerId);
            
            if(prayer == null)
            {
                response.Result = false;
                response.Errors.Add(new Error { ErrorMSG = "Prayer not found.", ErrorCode = "404" });
            }
            else
            {
                var attendanceRecord = _mapper.Map<AttendanceRecord>(createAttendanceRecordDto);
                attendanceRecord.CreatedAt = DateTime.UtcNow;
                attendanceRecord.UpdatedAt = DateTime.UtcNow;
                attendanceRecord.UpdatedBy = userId;
                attendanceRecord.CreatedBy = userId;

                await _unitOfWork.AttendanceRecords.AddAsync(attendanceRecord);
                await _unitOfWork.CompleteAsync();

                response.Result = true;

            }

            return response; 

        }


        public BaseResponseWithData<List<AttendanceRecordDto>> GetAllAttendanceRecords()
        {
            var response = new BaseResponseWithData<List<AttendanceRecordDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var attendanceRecords = _unitOfWork.AttendanceRecords.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                if (attendanceRecords == null || !attendanceRecords.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in attendanceRecords table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<AttendanceRecordDto>>(attendanceRecords);
            }
            catch (Exception ex)
            {
                response.Result = false;
                response.Errors = new List<Error>
            {
                new Error { ErrorCode = "Exception", ErrorMSG = ex.Message }
            };
            }

            return response;
        }
    }
}
