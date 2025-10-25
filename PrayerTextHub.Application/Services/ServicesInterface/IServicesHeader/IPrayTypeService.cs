using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerTypeDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.ServicesHeader
{
    public interface IPrayTypeService
    {
        BaseResponseWithData<List<PrayTypeDto>> GetAllPrayType();
        Task<BaseResponseWithData<PrayType>> CreatePrayTypeAsync(CreatePrayerTypeDto createPrayerTypeDto);

    }
}
