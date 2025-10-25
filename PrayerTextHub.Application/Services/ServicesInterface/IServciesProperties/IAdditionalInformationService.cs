using PrayerTextHub.Application.Common;
using PrayerTextHub.Application.DTOs.AdditionalInformationDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Services.ServicesInterface.IServciesProperties
{
    public interface IAdditionalInformationService
    {
        BaseResponseWithData<List<AdditionalInformationDto>> GetAllAdditionalInformations();
        Task<BaseResponseWithoutData<AdditionalInformation>> CreateAdditionalInformationAsync(CreateAdditionalInformationDto createAdditionalInformationDto);

    }
}
