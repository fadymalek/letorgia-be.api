using AutoMapper;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerTypeDtos;
using PrayerTextHub.Application.Interfaces;
using PrayerTextHub.Application.Services.ServicesInterface.ServicesHeader;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesImplemenation.serviceheader
{
    public class PrayTypeService : IPrayTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public PrayTypeService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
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
        public async Task<BaseResponseWithData<PrayType>> CreatePrayTypeAsync(CreatePrayerTypeDto dto)
        {
            var response = new BaseResponseWithData<PrayType>();
            var userId = GetUserId();
            try
            {
                var prayType = _mapper.Map<PrayType>(dto);
                prayType.CreatedAt = DateTime.UtcNow;
                prayType.UpdatedAt = DateTime.UtcNow;
                prayType.CreatedBy = userId;
                prayType.UpdatedBy = userId;

                await _unitOfWork.PrayTypes.AddAsync(prayType);
                await _unitOfWork.CompleteAsync();

                response.Result = true;
                response.Data = prayType;
            }
            catch (Exception ex)
            {
                response.Result = false;
                response.Errors.Add(new Error
                {
                    ErrorMSG = ex.Message,
                    ErrorCode = "500"
                });
            }

            return response;
        }

        public BaseResponseWithData<List<PrayTypeDto>> GetAllPrayType()
        {
            var response = new BaseResponseWithData<List<PrayTypeDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var prayBelongTos = _unitOfWork.PrayTypes.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                if (prayBelongTos == null || !prayBelongTos.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in PrayBelongTo table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<PrayTypeDto>>(prayBelongTos);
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
