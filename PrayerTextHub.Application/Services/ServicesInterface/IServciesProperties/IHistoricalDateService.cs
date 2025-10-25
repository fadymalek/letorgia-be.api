using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.HistoricalDateDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface IHistoricalDateService
    {
        BaseResponseWithData<List<HistoricalDateDto>> GetAllHistoricalDates();
        Task<BaseResponseWithoutData<HistoricalDate>> CreateHistoricalDateAsync(CreateHistoricalDateDto createHistoricalDateDto);

    }
}
