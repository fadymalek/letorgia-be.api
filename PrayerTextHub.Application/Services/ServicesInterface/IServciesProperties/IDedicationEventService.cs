using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.DedicationEventDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface IDedicationEventService
    {
      BaseResponseWithData<List<DedicationEventDto>> GetAllDedicationEvents();
       Task<BaseResponseWithData<DedicationEvent>> CreateDedicationEventAsync(CreateDedicationEventDto createDedicationEventDto);

    }
}
