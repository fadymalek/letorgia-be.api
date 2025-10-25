using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.ChristDateDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.SerciesProperties
{
    public interface IChristDateService
    {
        BaseResponseWithData<List<ChristDateDto>> GetAllChristDates();
        Task<BaseResponseWithoutData<ChristDate>> CreateChristDateAsync(CreateChristDateDto createChristDateDto);

    }
}
