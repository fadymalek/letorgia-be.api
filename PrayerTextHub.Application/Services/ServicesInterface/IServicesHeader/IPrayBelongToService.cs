using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerBelongToDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.ServicesHeader
{
    public interface IPrayBelongToService
    {
        BaseResponseWithData<List<PrayBelongToDto>> GetAllPrayBelongTos();
        Task<BaseResponseWithData<PrayBelongTo>> AddPrayBelongToAsync(CreatePrayBelongTo model);
    }
}
