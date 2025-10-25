using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.SourceDtos;
using PrayerTextHub.Application.DTOs.TextDtos;
using PrayerTextHub.Application.DTOs.WeekDayDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface ITextService
    {
        BaseResponseWithData<List<TextDto>> GetAllText();
        Task<BaseResponseWithData<List<Text>>> CreateTextsAsync(List<CreatedTextDto> createdTextDtos);

    }
}
