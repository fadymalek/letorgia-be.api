using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerActionDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface IPrayerActionService
    {
        BaseResponseWithData<List<PrayerActionDto>> GetAllPrayerActions();
        Task<BaseResponseWithoutData<PrayerAction>> CreatePrayerActionAsync(CreatePrayerActionDto createPrayerActionDto);

    }
}
