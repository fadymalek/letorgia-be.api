using Microsoft.AspNetCore.Http;
using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.TextDtos;
using PrayerTextHub.Application.DTOs.WeekDayDtos;
using PrayerTextHub.Application.DTOs.WordPropertyDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface IWordPropertyService
    {
        public BaseResponseWithData<List<WordPropertyDto>> GetAllWordProperties();

        Task<BaseResponseWithoutData<WordProperty>> CreateWordPropertyAsync(CreatedWordPropertyDto createdWordPropertyDto);
        Task<string> UploadFile(IFormFile file, List<string> validExtensions, string folderName, int prayerId);
    }
}
