using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerActionDtos;
using PrayerTextHub.Application.DTOs.PrayerAttachmentDtos;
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
    public class PrayerAttachmentService : IPrayerAttachmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        //Use IWebHostEnvironment to get the content root or web root directory.
        private readonly IWebHostEnvironment _env;


        public PrayerAttachmentService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment env)
        {
            _unitOfWork = unitOfWork;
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
        public BaseResponseWithData<List<PrayerAttachmentDto>> GetAllPrayerAttachments()
        {
            var response = new BaseResponseWithData<List<PrayerAttachmentDto>>();

            try
            {
                // Use FindAll to retrieve all records
                var attachments = _unitOfWork.PrayerAttachments.FindAll(
                    criteria: x => true,  // No filtering, fetch all records
                    includes: null  // Add related entities to include if needed
                );

                if (attachments == null || !attachments.Any())
                {
                    response.Result = false;
                    response.Errors = new List<Error>
                {
                    new Error { ErrorCode = "NotFound", ErrorMSG = "No records found in PrayerAttachments table." }
                };
                    return response;
                }

                response.Result = true;
                response.Data = _mapper.Map<List<PrayerAttachmentDto>>(attachments);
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

        public async Task<BaseResponseWithoutData<PrayerAttachment>> CreatePrayerActionAsync([FromForm]CreatedPrayerAttachmentDto createdPrayerAttachmentDto)
        {
            // Initialize the response
            var response = new BaseResponseWithoutData<PrayerAttachment>
            {
                Errors = new List<Error>()
            };

            var userId = GetUserId();


            // Check if the related Prayer exists
            var prayer = await _unitOfWork.Prayers.GetByIdAsync(createdPrayerAttachmentDto.PrayerId);

            if (prayer == null)
            {
                response.Result = false;
                response.Errors.Add(new Error { ErrorMSG = "Prayer not found.", ErrorCode = "404" });
            }
            else
            {

                // File upload logic
                string gifPath = null, thumbnailPath = null;

                // Handle GIF upload
                if (createdPrayerAttachmentDto.GifImage != null && createdPrayerAttachmentDto.GifImage.Length > 0)
                {
                    gifPath = await UploadFile(createdPrayerAttachmentDto.GifImage, new List<string> { ".gif" }, "GifImage", createdPrayerAttachmentDto.PrayerId);
                    if (gifPath == null)
                    {
                        response.Errors.Add(new Error { ErrorMSG = "Invalid GIF file.", ErrorCode = "400" });
                        return response;
                    }
                }

                // Handle Thumbnail/Photo upload
                if (createdPrayerAttachmentDto.ThumbnailOrPhoto != null && createdPrayerAttachmentDto.ThumbnailOrPhoto.Length > 0)
                {
                    thumbnailPath = await UploadFile(createdPrayerAttachmentDto.ThumbnailOrPhoto, new List<string> { ".jpg", ".png", ".jpeg" }, "ThumbnailOrPhoto", createdPrayerAttachmentDto.PrayerId);
                    if (thumbnailPath == null)
                    {
                        response.Errors.Add(new Error { ErrorMSG = "Invalid image file.", ErrorCode = "400" });
                        return response;
                    }
                }


                var prayerattachment = _mapper.Map<PrayerAttachment>(createdPrayerAttachmentDto);
                prayerattachment.UpdatedAt = DateTime.UtcNow;
                prayerattachment.CreatedAt = DateTime.UtcNow;
                prayerattachment.CreatedBy = userId; // Set the creator based on the JWT user ID
                prayerattachment.UpdatedBy = userId;

                // Set file paths
                prayerattachment.GifImage = gifPath;              // Save the path of the uploaded GIF
                prayerattachment.ThumbnailOrPhoto = thumbnailPath; // Save the path of the uploaded image
                prayerattachment.LinkYoutube = createdPrayerAttachmentDto.LinkYoutube; // YouTube link


                await _unitOfWork.PrayerAttachments.AddAsync(prayerattachment);
                await _unitOfWork.CompleteAsync();

                response.Result = true;
            }

            return response;
        }

       
        public async Task<string> UploadFile(IFormFile file, List<string> validExtensions, string folderName,int prayerId)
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
            string prayerFolder = Path.Combine(_env.WebRootPath, "Uploads","PrayerAttachment", folderName, prayerId.ToString());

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
