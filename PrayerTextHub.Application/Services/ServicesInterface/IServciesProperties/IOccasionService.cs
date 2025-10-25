using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.HistoricalDateDtos;
using PrayerTextHub.Application.DTOs.OccasionDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public  interface IOccasionService
    {
        BaseResponseWithData<List<OccasionDto>> GetAllOccasions();
        Task<BaseResponseWithoutData<Occasion>> CreateHistoricalDateAsync(CreatedOccasionDto createdOccasionDto);

    }
}
