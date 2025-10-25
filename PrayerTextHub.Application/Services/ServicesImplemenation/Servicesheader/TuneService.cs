using AutoMapper;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.TuneDtos;
using PrayerTextHub.Application.Interfaces;
using PrayerTextHub.Application.Services.ServicesInterface.ServicesHeader;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesImplemenation.serviceheader
{
    public class TuneService : ITuneService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public TuneService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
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

        public async Task<BaseResponseWithData<Tune>> CreateTuneAsync(CreateTuneDto createTuneDto)
        {
            var response = new BaseResponseWithData<Tune>();

            var userId = GetUserId();

            try
            {
                // Use AutoMapper to map CreateTuneDto to Tune entity
                var tune = _mapper.Map<Tune>(createTuneDto);

                // Set additional fields not present in CreateTuneDto
                tune.CreatedAt = DateTime.UtcNow;
                tune.UpdatedAt = DateTime.UtcNow;
                tune.CreatedBy = userId;
                tune.UpdatedBy = userId;

                // Save to the database
                await _unitOfWork.Tunes.AddAsync(tune);
                await _unitOfWork.CompleteAsync();

                response.Result = true;
                response.Data = tune;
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

        public BaseResponseWithData<List<TuneDto>> GetAllTunes()
        {
            var response = new BaseResponseWithData<List<TuneDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var tunsDtos = _unitOfWork.Tunes.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                if (tunsDtos == null || !tunsDtos.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in Tune table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<TuneDto>>(tunsDtos);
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
