using AutoMapper;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerContemplation;
using PrayerTextHub.Application.DTOs.PrayerExplanation;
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
    public class PrayerExplanationService : IPrayerExplanationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public PrayerExplanationService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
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

        public async Task<BaseResponseWithoutData<PrayerExplanation>> CreatePrayerExplanationAsync(CreatedPrayerExplanationDto createdPrayerExplanationDto)
        {
            // Initialize the response
            var response = new BaseResponseWithoutData<PrayerExplanation>
            {
                Errors = new List<Error>()
            };

            var userId = GetUserId();

            // Check if the associated Prayer exists
            var prayer = await _unitOfWork.Prayers.GetByIdAsync(createdPrayerExplanationDto.PrayerId);
            if (prayer == null)
            {
                response.Result = false;
                response.Errors.Add(new Error { ErrorMSG = "Prayer not found.", ErrorCode = "404" });
            }
            else
            {
                // Map DTO to entity
                var prayerExplanation = _mapper.Map<PrayerExplanation>(createdPrayerExplanationDto);
                prayerExplanation.CreatedAt = DateTime.UtcNow;
                prayerExplanation.UpdatedAt = DateTime.UtcNow;
                prayerExplanation.CreatedBy = userId; // Set the creator based on the JWT user ID
                prayerExplanation.UpdatedBy = userId;

                // Add the createdContemplation entity
                await _unitOfWork.PrayerExplanations.AddAsync(prayerExplanation);
                await _unitOfWork.CompleteAsync();

                response.Result = true;
            }

            return response;
        }

        public BaseResponseWithData<List<PrayerExplanationDto>> GetAllPrayerExplanations()
        {
            var response = new BaseResponseWithData<List<PrayerExplanationDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var explaination = _unitOfWork.PrayerExplanations.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                if (explaination == null || !explaination.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in PrayerRituals table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<PrayerExplanationDto>>(explaination);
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
