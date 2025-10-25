using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface
{
    public interface IPrayerService
    {
        BaseResponseWithData<List<PrayerDto>> GetAll();
        BaseResponseWithData<PrayerDto> GetById(int id);
        Task<BaseResponseWithData<PrayerDto>> AddPrayerAsync(CreatePrayerDto createPrayerDto);
        Task<PrayerRecordsCountDto> GetRecordsCountByPrayerIdAsync(int prayerId);

    }

}
