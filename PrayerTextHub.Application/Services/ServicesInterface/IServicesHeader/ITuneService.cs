using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.TuneDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.ServicesHeader
{
    public interface ITuneService
    {
        BaseResponseWithData<List<TuneDto>> GetAllTunes();
        Task<BaseResponseWithData<Tune>> CreateTuneAsync(CreateTuneDto createTuneDto);

    }
}
