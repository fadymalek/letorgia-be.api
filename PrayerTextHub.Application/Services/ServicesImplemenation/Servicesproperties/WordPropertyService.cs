using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.SourceDtos;
using PrayerTextHub.Application.DTOs.WeekDayDtos;
using PrayerTextHub.Application.DTOs.WordPropertyDtos;
using PrayerTextHub.Application.Interfaces;
using PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties;
using PrayerTextHub.Infrastructure.Entities;
using PrayerTextHub.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesImplemenation.Servicesproperties
{
    public class WordPropertyService : IWordPropertyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _env;
        public WordPropertyService(IUnitOfWork unitOfwork, IMapper mapper, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment env)
        {
            _unitOfWork = unitOfwork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _env = env;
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
        public BaseResponseWithData<List<WordPropertyDto>> GetAllWordProperties()
        {
            var response = new BaseResponseWithData<List<WordPropertyDto>>();

            try
            {
                // Use FindAll to retrieve all WordProperty records
                var wordProperties = _unitOfWork.WordProperties.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                // Check if any records exist
                if (wordProperties == null || !wordProperties.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in WordProperty table." }
                };
                    return response;
                }

                // Map the WordProperty entities to WordPropertyDto
                response.Result = true;
                response.Data = _mapper.Map<List<WordPropertyDto>>(wordProperties);
            }
            catch (Exception ex)
            {
                // Handle any exception and log the error
                response.Result = false;
                response.Errors = new List<Error>
            {
                new Error { ErrorCode = "Exception", ErrorMSG = ex.Message }
            };
            }

            return response;
        } 

        public async Task<BaseResponseWithoutData<WordProperty>> CreateWordPropertyAsync(CreatedWordPropertyDto createdWordPropertyDto)
        {
            // Initialize the response
            var response = new BaseResponseWithoutData<WordProperty>
            {
                Errors = new List<Error>()
            };

            var userId = GetUserId();

            // Check if the WordProperty with the same TextId already exists
            var existingWordProperty = await _unitOfWork.WordProperties
                .FindAsync(wp => wp.TextId == createdWordPropertyDto.TextId);

            if (existingWordProperty != null)
            {
                // If it exists, update the entity
                _mapper.Map(createdWordPropertyDto, existingWordProperty);
                _unitOfWork.WordProperties.Update(existingWordProperty);
            }

            // Check if the associated Prayer exists
            var text = await _unitOfWork.Texts.GetByIdAsync(createdWordPropertyDto.TextId);
            if (text == null)
            {
                response.Result = false;
                response.Errors.Add(new Error { ErrorMSG = "Text not found.", ErrorCode = "404" });
            }
            else
            {
                // Map DTO to entity
                var wordproperty = _mapper.Map<WordProperty>(createdWordPropertyDto);
                wordproperty.CreatedAt = DateTime.UtcNow;
                wordproperty.UpdatedAt = DateTime.UtcNow;
                wordproperty.CreatedBy = userId;
                wordproperty.UpdatedBy =    userId;
                // Add the createdContemplation entity
                //await _unitOfWork.Sources.AddAsync(source);
                await _unitOfWork.WordProperties.AddAsync(wordproperty);
                await _unitOfWork.CompleteAsync();

                response.Result = true;
            }

            return response;
        }

        public  async Task<string> UploadFile(IFormFile file, List<string> validExtensions, string folderName, int prayerId)
        {

            var extension = Path.GetExtension(file.FileName);
            if (!validExtensions.Contains(extension))
            {
                return null; // Invalid file extension
            }

            if (file.Length > (5 * 1024 * 1024)) // 5 MB limit
            {
                return null; // File size limit exceeded
            }

            // Generate a unique filename with the PrayerId included
            string fileName = $"{Guid.NewGuid()}{extension}";

            // Get the web root folder (e.g., wwwroot)
            string prayerFolder = Path.Combine(_env.WebRootPath, "Uploads", "WordProperty", folderName, prayerId.ToString());

            // Create the directory for the prayer if it doesn't exist
            if (!Directory.Exists(prayerFolder))
            {
                Directory.CreateDirectory(prayerFolder);
            }

            // Construct the full file path
            var filePath = Path.Combine(prayerFolder, fileName);

            // Save the file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return filePath;
        }
    }
}
