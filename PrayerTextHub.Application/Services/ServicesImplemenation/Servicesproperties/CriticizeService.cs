using AutoMapper;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.CopticDateDtos;
using PrayerTextHub.Application.DTOs.CriticizeResponseDto;
using PrayerTextHub.Application.DTOs.DedicationEventDtos;
using PrayerTextHub.Application.Interfaces;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;
using PrayerTextHub.Infrastructure.Entities;
using PrayerTextHub.Infrastructure.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties
{
    public class CriticizeService : ICriticizeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public CriticizeService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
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

        public async Task<BaseResponseWithoutData<Criticize>> CreatecCiticize(CreateCriticizeDto createCriticizeDto)
        {
            var response = new BaseResponseWithoutData<Criticize>
            {
                Errors = new List<Error>()
            };

            var userId = GetUserId();


            var prayer = await _unitOfWork.Prayers.GetByIdAsync(createCriticizeDto.PrayerId);
            if (prayer == null)
            {
                response.Result = false;
                response.Errors.Add(new Error { ErrorMSG = "Prayer not found.", ErrorCode = "404" });
            }
            else
            {
                var critizie = _mapper.Map<Criticize>(createCriticizeDto);
                critizie.UpdatedBy = userId;
                critizie.CreatedBy = userId;
                critizie.UpdatedAt = DateTime.UtcNow;
                critizie.CreatedAt = DateTime.UtcNow;


                await _unitOfWork.Criticizes.AddAsync(critizie);
                await _unitOfWork.CompleteAsync();

                response.Result = true;
            }
            return response;
        }

        public BaseResponseWithData<List<CriticizeResponseDto>> GetAllCriticize()
        {
            var response = new BaseResponseWithData<List<CriticizeResponseDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var criticizes = _unitOfWork.Criticizes.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                if (criticizes == null || !criticizes.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in criticizes table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<CriticizeResponseDto>>(criticizes);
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
