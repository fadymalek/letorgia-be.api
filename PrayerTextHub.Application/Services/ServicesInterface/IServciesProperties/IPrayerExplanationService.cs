using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerContemplation;
using PrayerTextHub.Application.DTOs.PrayerExplanation;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface IPrayerExplanationService
    {
        BaseResponseWithData<List<PrayerExplanationDto>> GetAllPrayerExplanations();
        Task<BaseResponseWithoutData<PrayerExplanation>> CreatePrayerExplanationAsync(CreatedPrayerExplanationDto createdPrayerExplanationDto);

    }
}
