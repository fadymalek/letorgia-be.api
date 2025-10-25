using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.CriticizeResponseDto;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface ICriticizeService
    {
        BaseResponseWithData<List<CriticizeResponseDto>> GetAllCriticize();
        Task<BaseResponseWithoutData<Criticize>> CreatecCiticize(CreateCriticizeDto createCriticizeDto);

    }
}
