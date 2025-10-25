using AutoMapper;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.HistoricalDateDtos;
using PrayerTextHub.Application.DTOs.OccasionDtos;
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
    public class OccasionService : IOccasionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public OccasionService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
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


        public async Task<BaseResponseWithoutData<Occasion>> CreateHistoricalDateAsync(CreatedOccasionDto createdOccasionDto)
        {
            var response = new BaseResponseWithoutData<Occasion>
            {
                Errors = new List<Error>()
            };
            
            var UserId = GetUserId();

            var prayer = await _unitOfWork.Prayers.GetByIdAsync(createdOccasionDto.PrayerId);
            if (prayer == null)
            {
                response.Result = false;
                response.Errors.Add(new Error { ErrorMSG = "Prayer not found.", ErrorCode = "404" });
            }
            else
            {
                var occasion = _mapper.Map<Occasion>(createdOccasionDto);
                occasion.CreatedAt = DateTime.UtcNow;
                occasion.UpdatedAt = DateTime.UtcNow;
                occasion.UpdatedBy = UserId;
                occasion.CreatedBy = UserId;

                await _unitOfWork.Occasions.AddAsync(occasion);
                await _unitOfWork.CompleteAsync();

                response.Result = true;
            }
            return response;
        }

        public BaseResponseWithData<List<OccasionDto>> GetAllOccasions()
        {
            var response = new BaseResponseWithData<List<OccasionDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var occasions = _unitOfWork.Occasions.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                if (occasions == null || !occasions.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in occasions table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<OccasionDto>>(occasions);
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
