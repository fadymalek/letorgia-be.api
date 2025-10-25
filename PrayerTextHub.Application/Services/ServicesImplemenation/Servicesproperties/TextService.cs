using AutoMapper;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.SourceDtos;
using PrayerTextHub.Application.DTOs.TextDtos;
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
    public class TextService : ITextService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public TextService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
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
        public async Task<BaseResponseWithData<List<Text>>> CreateTextsAsync(List<CreatedTextDto> createdTextDtos)
        {
            // Initialize the response
            var response = new BaseResponseWithData<List<Text>>
            {
                Errors = new List<Error>(),
                Data = new List<Text>()
            };

            var userId = GetUserId();

            // Iterate through each text DTO in the list
            foreach (var createdTextDto in createdTextDtos)
            {
                // Check if a text with the same prayerId and position already exists
                var existingText = await _unitOfWork.Texts.FindByPrayerIdAndPositionAsync(createdTextDto.PrayerId, createdTextDto.Position);
                if (existingText != null)
                {
                    response.Result = false;
                    response.Errors.Add(new Error { ErrorMSG = $"A text with the same position already exists for prayer ID {createdTextDto.PrayerId}.", ErrorCode = "404" });
                    continue;  // Skip this one and continue processing the others
                }

                // Check if the associated Prayer exists
                var prayer = await _unitOfWork.Prayers.GetByIdAsync(createdTextDto.PrayerId);
                if (prayer == null)
                {
                    response.Result = false;
                    response.Errors.Add(new Error { ErrorMSG = $"Prayer with ID {createdTextDto.PrayerId} not found.", ErrorCode = "404" });
                    continue;  // Skip this one and continue processing the others
                }

                // Map DTO to entity
                var text = _mapper.Map<Text>(createdTextDto);
                text.CreatedAt = DateTime.UtcNow;
                text.UpdatedAt = DateTime.UtcNow;
                text.UpdatedBy = userId;
                text.CreatedBy = userId;

                // Add the text entity to the unit of work
                await _unitOfWork.Texts.AddAsync(text);
                response.Data.Add(text);  // Add the successfully created text to the response
            }

            // Save all changes in the database
            if (response.Data.Count > 0)
            {
                await _unitOfWork.CompleteAsync();
                response.Result = true;
            }

            return response;
        }
        public BaseResponseWithData<List<TextDto>> GetAllText()
        {
            var response = new BaseResponseWithData<List<TextDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var text = _unitOfWork.Texts.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                if (text == null || !text.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in Text table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<TextDto>>(text);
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
