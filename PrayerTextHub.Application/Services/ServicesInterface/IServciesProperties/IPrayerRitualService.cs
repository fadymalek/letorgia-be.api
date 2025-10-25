using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerExplanation;
using PrayerTextHub.Application.DTOs.PrayerRitualDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface IPrayerRitualService
    {
        BaseResponseWithData<List<PrayerRitualDto>> GetAllPrayerRituals();
        Task<BaseResponseWithoutData<PrayerRitual>> CreatePrayerRitualAsync(CreatedPrayerRitualDto createdPrayerRitualDto );

    }
}
