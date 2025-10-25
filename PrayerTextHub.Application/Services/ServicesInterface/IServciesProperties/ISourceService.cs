using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.RelatedToSaintDtos;
using PrayerTextHub.Application.DTOs.SourceDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface ISourceService
    {
        BaseResponseWithData<List<SourceDto>> GetAllSources();
        Task<BaseResponseWithoutData<Source>> CreateSourceAsync(CreatedSourceDto createdSourceDto);

    }
}
