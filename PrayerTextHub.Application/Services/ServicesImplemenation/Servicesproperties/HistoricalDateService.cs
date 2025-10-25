using AutoMapper;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.AdditionalInformationDtos;
using PrayerTextHub.Application.DTOs.HistoricalDateDtos;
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
    public class HistoricalDateService : IHistoricalDateService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public HistoricalDateService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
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

        public async Task<BaseResponseWithoutData<HistoricalDate>> CreateHistoricalDateAsync(CreateHistoricalDateDto createHistoricalDateDto)
        {
            var response = new BaseResponseWithoutData<HistoricalDate>
            {
                Errors = new List<Error>()
            };

            var userId = GetUserId();

            var prayer = await _unitOfWork.Prayers.GetByIdAsync(createHistoricalDateDto.PrayerId);
            if (prayer == null)
            {
                response.Result = false;
                response.Errors.Add(new Error { ErrorMSG = "Prayer not found.", ErrorCode = "404" });
            }
            else
            {
                var historicalDate = _mapper.Map<HistoricalDate>(createHistoricalDateDto);
                historicalDate.CreatedAt = DateTime.UtcNow;
                historicalDate.UpdatedAt = DateTime.UtcNow;
                historicalDate.UpdatedBy = userId;
                historicalDate.CreatedBy = userId;

                await _unitOfWork.HistoricalDates.AddAsync(historicalDate);
                await _unitOfWork.CompleteAsync();

                response.Result = true;
            }
            return response;
        }

        public BaseResponseWithData<List<HistoricalDateDto>> GetAllHistoricalDates()
        {
            var response = new BaseResponseWithData<List<HistoricalDateDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var historicaldata = _unitOfWork.HistoricalDates.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                if (historicaldata == null || !historicaldata.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in historicaldates table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<HistoricalDateDto>>(historicaldata);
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
