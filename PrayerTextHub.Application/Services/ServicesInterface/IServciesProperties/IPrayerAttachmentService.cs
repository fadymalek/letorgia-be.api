using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerActionDtos;
using PrayerTextHub.Application.DTOs.PrayerAttachmentDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface IPrayerAttachmentService
    {
        BaseResponseWithData<List<PrayerAttachmentDto>> GetAllPrayerAttachments();

        Task<BaseResponseWithoutData<PrayerAttachment>> CreatePrayerActionAsync(CreatedPrayerAttachmentDto createdPrayerAttachmentDto);
        Task<string> UploadFile(IFormFile file, List<string> validExtensions, string folderName,int prayerId);


    }
}
