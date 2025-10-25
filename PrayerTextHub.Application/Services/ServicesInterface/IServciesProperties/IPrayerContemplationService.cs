using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.AdditionalInformationDtos;
using PrayerTextHub.Application.DTOs.PrayerContemplation;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface IPrayerContemplationService
    {
        BaseResponseWithData<List<PrayerContemplationDto>> GetAllPrayerContemplations();
        Task<BaseResponseWithoutData<PrayerContemplation>> CreatePrayerContemplationAsync(CreatedPrayerContemplationDto createdPrayerContemplationDto);


    }
}
