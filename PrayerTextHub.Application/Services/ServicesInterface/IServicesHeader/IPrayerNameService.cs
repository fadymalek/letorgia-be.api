using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerNameDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServicesHeader
{
    public interface IPrayerNameService
    {
        Task<BaseResponseWithoutData<PrayerName>> CreatePrayerNameAsync(CreatePrayerNameDto createPrayerNameDto);
        BaseResponseWithData<List<PrayerNameDto>> GetAllPrayerNames();
        BaseResponseWithData<PrayerNameDto> GetById(int id); 
    }
}
