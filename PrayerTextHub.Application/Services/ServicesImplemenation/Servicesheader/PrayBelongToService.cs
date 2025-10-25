using AutoMapper;
using Azure;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerBelongToDtos;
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
    public class PrayBelongToService : IPrayBelongToService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PrayBelongToService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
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

        public async Task<BaseResponseWithData<PrayBelongTo>> AddPrayBelongToAsync(CreatePrayBelongTo model)
        {
            var response = new BaseResponseWithData<PrayBelongTo>();
            var userId = GetUserId();
            if (model == null)
            {
                response.Result = false;
                response.Errors.Add(new Error
                {
                    ErrorMSG = "Model cannot be null.",
                    ErrorCode = "400"
                });
                return response;
            }

            var prayBelongToEntity = _mapper.Map<PrayBelongTo>(model);
            prayBelongToEntity.UpdatedAt = DateTime.Now;
            prayBelongToEntity.CreatedAt = DateTime.Now;
            prayBelongToEntity.CreatedBy = userId;
            prayBelongToEntity.UpdatedBy = userId;
            _unitOfWork.PrayBelongTos.Add(prayBelongToEntity);

            try
            {
                await _unitOfWork.CompleteAsync();
                response.Result = true;
                response.Data = prayBelongToEntity;
            }
            catch (Exception ex)
            {
                response.Result = false;
                response.Errors.Add(new Error
                {
                    ErrorMSG = ex.InnerException?.Message ?? ex.Message, 
                    ErrorCode = "500"
                });
            }


            return response;
        }

        public BaseResponseWithData<List<PrayBelongToDto>> GetAllPrayBelongTos()
        {
            var response = new BaseResponseWithData<List<PrayBelongToDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var prayBelongTos = _unitOfWork.PrayBelongTos.FindAll(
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
                response.Data = _mapper.Map<List<PrayBelongToDto>>(prayBelongTos);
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
