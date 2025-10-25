using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Metadata;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.CopticDateDtos;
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
    public class CopticDateService : ICopticDateService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CopticDateService(IUnitOfWork unitOfWork , IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork=unitOfWork;
            _mapper=mapper;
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

        public async Task<BaseResponseWithoutData<CopticDate>> CreateCopticDateAsync(CreateCopticDateDto createCopticDateDto)
        {
            var response = new BaseResponseWithoutData<CopticDate>
            {
                Errors = new List<Error>()
            };

            var userId = GetUserId();


            var prayer = await _unitOfWork.Prayers.GetByIdAsync(createCopticDateDto.PrayerId);
            if(prayer == null) {
                response.Result = false;
                response.Errors.Add(new Error { ErrorMSG = "Prayer not found.", ErrorCode = "404" });
            }
            else
            {
                var copticDate = _mapper.Map<CopticDate>(createCopticDateDto);
                copticDate.CreatedAt = DateTime.Now;
                copticDate.UpdatedAt = DateTime.Now;
                copticDate.CreatedBy = userId;
                copticDate.UpdatedBy = userId;

                await _unitOfWork.CopticDates.AddAsync(copticDate);
                await _unitOfWork.CompleteAsync();

                response.Result = true;
            }
            return response;
        }

        public BaseResponseWithData<List<CopticDateDto>> GetAllCopticDates()
        {
            var response = new BaseResponseWithData<List<CopticDateDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var copticDates = _unitOfWork.CopticDates.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                if (copticDates == null || !copticDates.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in copticDate table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<CopticDateDto>>(copticDates);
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
