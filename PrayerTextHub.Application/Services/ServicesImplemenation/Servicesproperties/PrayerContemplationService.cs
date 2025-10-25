using AutoMapper;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.AdditionalInformationDtos;
using PrayerTextHub.Application.DTOs.PrayerContemplation;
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
    public class PrayerContemplationService : IPrayerContemplationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public PrayerContemplationService(IUnitOfWork unitOfWork ,IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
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

        public BaseResponseWithData<List<PrayerContemplationDto>> GetAllPrayerContemplations()
        {
            var response = new BaseResponseWithData<List<PrayerContemplationDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var complation = _unitOfWork.PrayerContemplations.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                if (complation == null || !complation.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in PrayerRituals table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<PrayerContemplationDto>>(complation);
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


        public async Task<BaseResponseWithoutData<PrayerContemplation>> CreatePrayerContemplationAsync(CreatedPrayerContemplationDto createdPrayerContemplationDto)
        {
            // Initialize the response
            var response = new BaseResponseWithoutData<PrayerContemplation>
            {
                Errors = new List<Error>()
            };

            var userId = GetUserId();

            // Check if the associated Prayer exists
            var prayerContemplation = await _unitOfWork.Prayers.GetByIdAsync(createdPrayerContemplationDto.PrayerId);
            if (prayerContemplation == null)
            {
                response.Result = false;
                response.Errors.Add(new Error { ErrorMSG = "Prayer not found.", ErrorCode = "404" });
            }
            else
            {
                // Map DTO to entity
                var createdContemplation = _mapper.Map<PrayerContemplation>(createdPrayerContemplationDto);
                createdContemplation.CreatedAt = DateTime.UtcNow;
                createdContemplation.UpdatedAt = DateTime.UtcNow;
                createdContemplation.CreatedBy = userId; // Set the creator based on the JWT user ID
                createdContemplation.UpdatedBy = userId;
                // Add the createdContemplation entity
                await _unitOfWork.PrayerContemplations.AddAsync(createdContemplation);
                await _unitOfWork.CompleteAsync();

                response.Result = true;
            }

            return response;
        }

    }
}
