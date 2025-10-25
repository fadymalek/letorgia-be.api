using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.CopticDateDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface ICopticDateService
    {
        BaseResponseWithData<List<CopticDateDto>> GetAllCopticDates();
        Task<BaseResponseWithoutData<CopticDate>> CreateCopticDateAsync(CreateCopticDateDto createCopticDateDto);

    }
}
