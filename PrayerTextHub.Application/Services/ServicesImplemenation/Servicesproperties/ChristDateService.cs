using AutoMapper;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.ChristDateDtos;
using PrayerTextHub.Application.Interfaces;
using PrayerTextHub.Application.Services.ServicesInterface;
using PrayerTextHub.Application.Services.ServicesInterface.SerciesProperties;
using PrayerTextHub.Infrastructure.Entities;
using PrayerTextHub.Infrastructure.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties
{
    public class ChristDateService : IChristDateService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ChristDateService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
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

        public async Task<BaseResponseWithoutData<ChristDate>> CreateChristDateAsync(CreateChristDateDto createChristDateDto)
        {
            var response = new BaseResponseWithoutData<ChristDate>
            {
                Errors = new List<Error>()
            };


            var userId = GetUserId();

            var prayer = await _unitOfWork.Prayers.GetByIdAsync(createChristDateDto.PrayerId);
            if(prayer == null)
            {
                response.Result = false;
                response.Errors.Add(new Error { ErrorMSG = "Prayer not found.", ErrorCode = "404" });
            }
            else
            {
                var christDate = _mapper.Map<ChristDate>(createChristDateDto);
                christDate.CreatedAt = DateTime.Now;
                christDate.UpdatedAt = DateTime.Now;
                christDate.CreatedBy = userId; // Set the creator based on the JWT user ID
                christDate.UpdatedBy = userId;

                await _unitOfWork.ChristDates.AddAsync(christDate);
                await _unitOfWork.CompleteAsync();

                response.Result = true;

            }
            return response;

        }

        public BaseResponseWithData<List<ChristDateDto>> GetAllChristDates()
        {
            var response = new BaseResponseWithData<List<ChristDateDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var christDates = _unitOfWork.ChristDates.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                if (christDates == null || !christDates.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in christDate table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<ChristDateDto>>(christDates);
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
