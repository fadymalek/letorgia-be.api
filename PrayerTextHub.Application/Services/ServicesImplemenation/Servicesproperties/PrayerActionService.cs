using AutoMapper;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerActionDtos;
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
    public class PrayerActionService : IPrayerActionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public PrayerActionService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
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


        public async Task<BaseResponseWithoutData<PrayerAction>> CreatePrayerActionAsync(CreatePrayerActionDto createPrayerActionDto)
        {
            // Initialize the response
            var response = new BaseResponseWithoutData<PrayerAction>
            {
                Errors = new List<Error>()
            };

            var userId = GetUserId();

            // Check if the related Prayer exists
            var prayer = await _unitOfWork.Prayers.GetByIdAsync(createPrayerActionDto.PrayerId);

            if (prayer == null)
            {
                response.Result = false;
                response.Errors.Add(new Error { ErrorMSG = "Prayer not found.", ErrorCode = "404" });
            }
            else
            {
                var prayerAction = _mapper.Map<PrayerAction>(createPrayerActionDto);
                prayerAction.UpdatedAt = DateTime.UtcNow;
                prayerAction.CreatedAt = DateTime.UtcNow;
                prayerAction.UpdatedBy = userId;
                prayerAction.CreatedBy = userId;

                await _unitOfWork.PrayerActions.AddAsync(prayerAction);
                await _unitOfWork.CompleteAsync();

                response.Result = true;
            }

            return response;

        }


        public BaseResponseWithData<List<PrayerActionDto>> GetAllPrayerActions()
        {
            var response = new BaseResponseWithData<List<PrayerActionDto>>();

            try
            {
                var prayaction = _unitOfWork.PrayerActions.FindAll(
                    criteria: x => true,  
                    includes: null  
                );

                if (prayaction == null || !prayaction.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in WeekDay table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<PrayerActionDto>>(prayaction);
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
