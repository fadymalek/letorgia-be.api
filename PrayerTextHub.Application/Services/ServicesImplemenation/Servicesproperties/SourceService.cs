using AutoMapper;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.RelatedToSaintDtos;
using PrayerTextHub.Application.DTOs.SourceDtos;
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
    public class SourceService : ISourceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public SourceService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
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

        public async Task<BaseResponseWithoutData<Source>> CreateSourceAsync(CreatedSourceDto createdSourceDto)
        {
            // Initialize the response
            var response = new BaseResponseWithoutData<Source>
            {
                Errors = new List<Error>()
            };

            var userId = GetUserId();

            // Check if the associated Prayer exists
            var prayer = await _unitOfWork.Prayers.GetByIdAsync(createdSourceDto.PrayerId);
            if (prayer == null)
            {
                response.Result = false;
                response.Errors.Add(new Error { ErrorMSG = "Prayer not found.", ErrorCode = "404" });
            }
            else
            {
                // Map DTO to entity
                var source = _mapper.Map<Source>(createdSourceDto);
                source.CreatedAt = DateTime.UtcNow;
                source.UpdatedAt = DateTime.UtcNow;
                source.CreatedBy = userId;
                source.UpdatedBy = userId;
                // Add the createdContemplation entity
                await _unitOfWork.Sources.AddAsync(source);
                await _unitOfWork.CompleteAsync();

                response.Result = true;
            }

            return response;
        }

        public BaseResponseWithData<List<SourceDto>> GetAllSources()
        {
            var response = new BaseResponseWithData<List<SourceDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var source = _unitOfWork.Sources.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                if (source == null || !source.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in Source table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<SourceDto>>(source);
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
