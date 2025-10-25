using AutoMapper;
using PrayerTextHub.Application.DTOs;
using PrayerTextHub.Application.DTOs._ٌRelatedTopicsDtos;
using PrayerTextHub.Application.DTOs.AdditionalInformationDtos;
using PrayerTextHub.Application.DTOs.AttendanceRecord;
using PrayerTextHub.Application.DTOs.ChristDateDtos;
using PrayerTextHub.Application.DTOs.CopticDateDtos;
using PrayerTextHub.Application.DTOs.CriticizeResponseDto;
using PrayerTextHub.Application.DTOs.DedicationEventDtos;
using PrayerTextHub.Application.DTOs.HistoricalDateDtos;
using PrayerTextHub.Application.DTOs.OccasionDtos;
using PrayerTextHub.Application.DTOs.PrayerActionDtos;
using PrayerTextHub.Application.DTOs.PrayerAttachmentDtos;
using PrayerTextHub.Application.DTOs.PrayerBelongToDtos;
using PrayerTextHub.Application.DTOs.PrayerContemplation;
using PrayerTextHub.Application.DTOs.PrayerDtos;
using PrayerTextHub.Application.DTOs.PrayerExplanation;
using PrayerTextHub.Application.DTOs.PrayerNameDtos;
using PrayerTextHub.Application.DTOs.PrayerRitualDtos;
using PrayerTextHub.Application.DTOs.PrayerTypeDtos;
using PrayerTextHub.Application.DTOs.PrayerWitnessDtos;
using PrayerTextHub.Application.DTOs.RelatedToSaintDtos;
using PrayerTextHub.Application.DTOs.SourceDtos;
using PrayerTextHub.Application.DTOs.TextDtos;
using PrayerTextHub.Application.DTOs.TuneDtos;
using PrayerTextHub.Application.DTOs.WeekDayDtos;
using PrayerTextHub.Application.DTOs.WordPropertyDtos;
using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.MappingProfiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            // for get models 
            CreateMap<Prayer, PrayerDto>();
                //.ForMember(dest => dest.PrayBelongToName, opt => opt.MapFrom(src => src.PrayBelongTo.belongtoName))
                //.ForMember(dest => dest.TuneName, opt => opt.MapFrom(src => src.Tune.Name))
                //.ForMember(dest => dest.TypeName, opt => opt.MapFrom(src => src.Type.Name))
                //.ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName));
               
            CreateMap<CopticDate, CopticDateDto>();
            CreateMap<PrayerAction, PrayerActionDto>();
            CreateMap<ChristDate, ChristDateDto>();
            CreateMap<WeekDay, WeekDayDto>();
            CreateMap<HistoricalDate, HistoricalDateDto>();
            CreateMap<Occasion, OccasionDto>();
            CreateMap<RelatedToSaint, RelatedToSaintDto>();
            CreateMap<RelatedTopic, RelatedTopicDto>();
            CreateMap<DedicationEvent, DedicationEventDto>();
            CreateMap<AdditionalInformation, AdditionalInformationDto>();
            CreateMap<PrayerAttachment, PrayerAttachmentDto>();
            CreateMap<PrayerRitual, PrayerRitualDto>();
            CreateMap<PrayerExplanation, PrayerExplanationDto>();
            CreateMap<Source, SourceDto>();
            CreateMap<PrayerContemplation, PrayerContemplationDto>();
            CreateMap<PrayerWitness, PrayerWitnessDto>();

            CreateMap<PrayBelongTo, PrayBelongToDto>();
            CreateMap<PrayType, PrayTypeDto>();
            CreateMap<Tune, TuneDto>();
            CreateMap<TuneDto, Tune>();
            CreateMap<ChristDate,ChristDateDto>();
            CreateMap<AttendanceRecord, AttendanceRecordDto>();
            CreateMap<Source, SourceDto>();
            CreateMap<Text, TextDto>();

            CreateMap<Prayer, PrayerDto>()
          .ForMember(dest => dest.Texts, opt => opt.MapFrom(src => src.Texts));

            CreateMap<Text, TextDto>();

            CreateMap<WordProperty, WordPropertyDto>();


            CreateMap<PrayType, PrayTypeDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));


            CreateMap<PrayBelongTo, PrayBelongToDto>()
                .ForMember(dest => dest.belongtoName, opt => opt.MapFrom(src => src.belongtoName));

            CreateMap<Prayer, PrayerDto>()
                .ForMember(dest => dest.TypeName, opt => opt.MapFrom(src => src.Type.Name))
                .ForMember(dest => dest.TuneName, opt => opt.MapFrom(src => src.Tune.Name))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.PrayBelongToName, opt => opt.MapFrom(src => src.PrayBelongTo.belongtoName));

            CreateMap<DTOs.PrayerDtos.CreatePrayerDto, Prayer>();
            CreateMap<Prayer, PrayerDto>();



            // for create (post) model  
            CreateMap<CreatePrayBelongTo, PrayBelongTo>();
            CreateMap<CreatePrayerTypeDto, PrayType>();
            CreateMap<CreateTuneDto, Tune>();

            CreateMap<CreatePrayerActionDto, PrayerAction>()
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => 1)) // Replace with actual user ID from context
            .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => 1)); // Replace with actual user ID from context

            CreateMap<CreateAdditionalInformationDto, AdditionalInformation>();
            CreateMap<CreateAttendanceRecordDto, AttendanceRecord>();
            CreateMap<CreateChristDateDto, ChristDate>();
            CreateMap<CreateCopticDateDto, CopticDate>();
            CreateMap<CreateHistoricalDateDto, HistoricalDate>();
            CreateMap<CreatedOccasionDto, Occasion>();
            CreateMap<CreatedPrayerAttachmentDto, PrayerAttachment>();
            CreateMap<CreatedPrayerContemplationDto, PrayerContemplation>();
            CreateMap<CreatedPrayerExplanationDto, PrayerExplanation>();
            CreateMap<CreatedPrayerRitualDto, PrayerRitual>();
            CreateMap<CreatedPrayerWitnessDto, PrayerWitness>();
            CreateMap<CreatedRelatedTopicDto, RelatedTopic>();
            CreateMap<CreatedRelatedToSaintDto, RelatedToSaint>();
            CreateMap<CreatedSourceDto, Source>();

            CreateMap<CreateDedicationEventDto, DedicationEvent>();
            
            CreateMap<CreatedWeekDayDto, WeekDay>()
                .ForMember(dest => dest.Weekday, opt => opt.MapFrom(src => src.Weekday)); ;

            CreateMap<CreatedTextDto, Text>();
            CreateMap<CreatedWordPropertyDto, WordProperty>();

            CreateMap<WordProperty, WordPropertyDto>();
            CreateMap<WordPropertyDto, WordProperty>();

            CreateMap<CreateCriticizeDto, Criticize>();
            CreateMap<Criticize, CreateCriticizeDto>();
            CreateMap<Criticize, CriticizeResponseDto>();

            CreateMap<Prayer, PrayerDto>()
            .ForMember(dest => dest.Names, opt => opt.MapFrom(src => src.PrayerNames.Select(pn => pn.Name).ToList()));

            CreateMap<CreatePrayerDto, Prayer>()
                .ForMember(dest => dest.PrayerNames, opt => opt.Ignore());
            CreateMap<Text, TextDto>()
             .ForMember(dest => dest.WordProperties, opt => opt.MapFrom(src => src.WordProperties));

            CreateMap<PrayerName, PrayerNameDto>();
            CreateMap<CreatePrayerNameDto, PrayerName>();

            //AllowNullCollections = true;
            //AddGlobalIgnore("Item");
        }
    }
}
