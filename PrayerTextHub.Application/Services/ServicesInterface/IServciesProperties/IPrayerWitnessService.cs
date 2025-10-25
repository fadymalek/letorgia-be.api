using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.PrayerRitualDtos;
using PrayerTextHub.Application.DTOs.PrayerWitnessDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface IPrayerWitnessService
    {
        BaseResponseWithData<List<PrayerWitnessDto>> GetAllPrayerWitnesses();
        Task<BaseResponseWithoutData<PrayerWitness>> CreatePrayerWitnessAsync(CreatedPrayerWitnessDto createdPrayerWitnessDto);

    }
}
