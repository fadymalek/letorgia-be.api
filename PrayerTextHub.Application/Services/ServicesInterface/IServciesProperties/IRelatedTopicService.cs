using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs;
using PrayerTextHub.Application.DTOs._ٌRelatedTopicsDtos;
using PrayerTextHub.Application.DTOs.PrayerRitualDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface IRelatedTopicService
    {
        BaseResponseWithData<List<RelatedTopicDto>> GetAllRelatedTopics();
        Task<BaseResponseWithoutData<RelatedTopic>> CreateRelatedTopicAsync(CreatedRelatedTopicDto createdRelatedTopicDto);

    }
}
