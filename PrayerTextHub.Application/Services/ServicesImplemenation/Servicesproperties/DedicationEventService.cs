using AutoMapper;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.DedicationEventDtos;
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
    public class DedicationEventService : IDedicationEventService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public DedicationEventService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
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


        public async Task<BaseResponseWithData<DedicationEvent>> CreateDedicationEventAsync(CreateDedicationEventDto createDedicationEventDto)
        {
            var response = new BaseResponseWithData<DedicationEvent>
            {
                Errors = new List<Error>()
            };


            var userId = GetUserId();

            var prayer = await _unitOfWork.Prayers.GetByIdAsync(createDedicationEventDto.PrayerId);

            if (prayer == null)
            {
                response.Result = false;
                response.Errors.Add(new Error { ErrorMSG = "Prayer not found.", ErrorCode = "404" });
            }
            else
            {
                var dedicationEvent = _mapper.Map<DedicationEvent>(createDedicationEventDto);
                dedicationEvent.UpdatedAt = DateTime.UtcNow;
                dedicationEvent.CreatedAt = DateTime.UtcNow;
                dedicationEvent.UpdatedBy = userId;
                dedicationEvent.CreatedBy = userId;

                await _unitOfWork.DedicationEvents.AddAsync(dedicationEvent);
                await _unitOfWork.CompleteAsync();

                response.Result = true;
            }
            return response; 
        }
        public BaseResponseWithData<List<DedicationEventDto>> GetAllDedicationEvents()
        {
            var response = new BaseResponseWithData<List<DedicationEventDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var dedicationevent = _unitOfWork.DedicationEvents.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                if (dedicationevent == null || !dedicationevent.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in occasions table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<DedicationEventDto>>(dedicationevent);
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
