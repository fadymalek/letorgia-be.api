using AutoMapper;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.AdditionalInformationDtos;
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
    public class AdditionalInformationService : IAdditionalInformationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public AdditionalInformationService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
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
        public async Task<BaseResponseWithoutData<AdditionalInformation>> CreateAdditionalInformationAsync(CreateAdditionalInformationDto createAdditionalInformationDto)
        {
            // Initialize the response
            var response = new BaseResponseWithoutData<AdditionalInformation>
            {
                Errors = new List<Error>()
            };


            var userId = GetUserId();


            // Check if the associated Prayer exists
            var prayer = await _unitOfWork.Prayers.GetByIdAsync(createAdditionalInformationDto.PrayerId);
            if (prayer == null)
            {
                response.Result = false;
                response.Errors.Add(new Error { ErrorMSG = "Prayer not found.", ErrorCode = "404" });
            }
            else
            {
                // Map DTO to entity
                var additionalInformation = _mapper.Map<AdditionalInformation>(createAdditionalInformationDto);
                additionalInformation.CreatedAt = DateTime.UtcNow;
                additionalInformation.UpdatedAt = DateTime.UtcNow;
                additionalInformation.CreatedBy = userId;
                additionalInformation.UpdatedBy = userId;

                // Add the AdditionalInformation entity
                await _unitOfWork.AdditionalInformations.AddAsync(additionalInformation);
                await _unitOfWork.CompleteAsync();

                response.Result = true;
            }

            return response;

        }

        public BaseResponseWithData<List<AdditionalInformationDto>> GetAllAdditionalInformations()
        {
            var response = new BaseResponseWithData<List<AdditionalInformationDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var additionalInformation = _unitOfWork.AdditionalInformations.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                if (additionalInformation == null || !additionalInformation.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in AdditionalInformation table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<AdditionalInformationDto>>(additionalInformation);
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
