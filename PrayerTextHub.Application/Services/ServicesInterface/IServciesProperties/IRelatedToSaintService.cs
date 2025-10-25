using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs._ٌRelatedTopicsDtos;
using PrayerTextHub.Application.DTOs.RelatedToSaintDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface IRelatedToSaintService
    {
        BaseResponseWithData<List<RelatedToSaintDto>> GetAllRelatedToSaints();
        Task<BaseResponseWithoutData<RelatedToSaint>> CreateRelatedToSaintAsync(CreatedRelatedToSaintDto createdRelatedToSaintDto);

    }
}
