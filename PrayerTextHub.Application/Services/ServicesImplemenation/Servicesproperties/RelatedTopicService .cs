using AutoMapper;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs;
using PrayerTextHub.Application.DTOs._ٌRelatedTopicsDtos;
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
    public class RelatedTopicService : IRelatedTopicService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public RelatedTopicService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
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

        public async Task<BaseResponseWithoutData<RelatedTopic>> CreateRelatedTopicAsync(CreatedRelatedTopicDto createdRelatedTopicDto)
        {
            // Initialize the response
            var response = new BaseResponseWithoutData<RelatedTopic>
            {
                Errors = new List<Error>()
            };

            var userId= GetUserId();

            // Check if the associated Prayer exists
            var prayer = await _unitOfWork.Prayers.GetByIdAsync(createdRelatedTopicDto.PrayerId);
            if (prayer == null)
            {
                response.Result = false;
                response.Errors.Add(new Error { ErrorMSG = "Prayer not found.", ErrorCode = "404" });
            }
            else
            {
                // Map DTO to entity
                var relatedTopic = _mapper.Map<RelatedTopic>(createdRelatedTopicDto);
                relatedTopic.CreatedAt = DateTime.UtcNow;
                relatedTopic.UpdatedAt = DateTime.UtcNow;
                relatedTopic.UpdatedBy = userId;
                relatedTopic.CreatedBy = userId;

                // Add the createdContemplation entity
                await _unitOfWork.RelatedTopics.AddAsync(relatedTopic);
                await _unitOfWork.CompleteAsync();

                response.Result = true;
            }

            return response;
        }

        public BaseResponseWithData<List<RelatedTopicDto>> GetAllRelatedTopics()
        {
            var response = new BaseResponseWithData<List<RelatedTopicDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var relatedTopics = _unitOfWork.RelatedTopics.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                if (relatedTopics == null || !relatedTopics.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in WeekDay table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<RelatedTopicDto>>(relatedTopics);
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
