using AutoMapper;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerRitualDtos;
using PrayerTextHub.Application.DTOs.PrayerWitnessDtos;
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
    public class PrayerWitnessService : IPrayerWitnessService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public PrayerWitnessService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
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

        public async Task<BaseResponseWithoutData<PrayerWitness>> CreatePrayerWitnessAsync(CreatedPrayerWitnessDto createdPrayerWitnessDto)
        {
            // Initialize the response
            var response = new BaseResponseWithoutData<PrayerWitness>
            {
                Errors = new List<Error>()
            };

            var userId = GetUserId();


            // Check if the associated Prayer exists
            var prayer = await _unitOfWork.Prayers.GetByIdAsync(createdPrayerWitnessDto.PrayerId);
            if (prayer == null)
            {
                response.Result = false;
                response.Errors.Add(new Error { ErrorMSG = "Prayer not found.", ErrorCode = "404" });
            }
            else
            {
                // Map DTO to entity
                var prayerWitness = _mapper.Map<PrayerWitness>(createdPrayerWitnessDto);
                prayerWitness.CreatedAt = DateTime.UtcNow;
                prayerWitness.UpdatedAt = DateTime.UtcNow;
                prayerWitness.CreatedBy = userId; // Set the creator based on the JWT user ID
                prayerWitness.UpdatedBy = userId;

                // Add the createdContemplation entity
                await _unitOfWork.PrayerWitnesses.AddAsync(prayerWitness);
                await _unitOfWork.CompleteAsync();

                response.Result = true;
            }

            return response;
        }

        public BaseResponseWithData<List<PrayerWitnessDto>> GetAllPrayerWitnesses()
        {
            var response = new BaseResponseWithData<List<PrayerWitnessDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var witnesses = _unitOfWork.PrayerWitnesses.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                if (witnesses == null || !witnesses.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in PrayerWitnesses table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<PrayerWitnessDto>>(witnesses);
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
