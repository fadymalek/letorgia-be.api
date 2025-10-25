using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.SourceDtos;
using PrayerTextHub.Application.DTOs.WeekDayDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface IWeekDayService
    {
        BaseResponseWithData<List<WeekDayDto>> GetAllWeekDays();
        Task<BaseResponseWithoutData<WeekDay>> CreateWeekDayAsync(CreatedWeekDayDto createdWeekDayDto);

    }
}
