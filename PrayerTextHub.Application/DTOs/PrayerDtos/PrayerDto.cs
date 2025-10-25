using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrayerTextHub.Application.DTOs.AdditionalInformationDtos;
using PrayerTextHub.Application.DTOs.AttendanceRecord;
using PrayerTextHub.Application.DTOs.ChristDateDtos;
using PrayerTextHub.Application.DTOs.CopticDateDtos;
using PrayerTextHub.Application.DTOs.DedicationEventDtos;
using PrayerTextHub.Application.DTOs.HistoricalDateDtos;
using PrayerTextHub.Application.DTOs.OccasionDtos;
using PrayerTextHub.Application.DTOs.PrayerActionDtos;
using PrayerTextHub.Application.DTOs.PrayerAttachmentDtos;
using PrayerTextHub.Application.DTOs.PrayerContemplation;
using PrayerTextHub.Application.DTOs.PrayerExplanation;
using PrayerTextHub.Application.DTOs.PrayerRitualDtos;
using PrayerTextHub.Application.DTOs.PrayerWitnessDtos;
using PrayerTextHub.Application.DTOs.RelatedToSaintDtos;
using PrayerTextHub.Application.DTOs.SourceDtos;
using PrayerTextHub.Application.DTOs.TextDtos;
using PrayerTextHub.Application.DTOs.WeekDayDtos;
using PrayerTextHub.Infrastructure.Entities;
namespace PrayerTextHub.Application.DTOs.PrayerDtos
{
    public class PrayerDto
    {
        public int Id { get; set; }
        public List<string> Names { get; set; } 
        public string Description { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string Status { get; set; }
        public bool Visibility { get; set; }
        public int BelongsTo { get; set; }
        public bool Active { get; set; }
        public bool Mandatory { get; set; }
        public bool IsSaid { get; set; }
        public int TaksId { get; set; }
        public int Level { get; set; }
        public int? TypeId { get; set; }
        public int? TuneId { get; set; }
        public int? CategoryId { get; set; }
        public string PrayBelongToName { get; set; } 

        // Additional Navigation Properties
        public string TuneName { get; set; }
        public string TypeName { get; set; }
        public string CategoryName { get; set; }
        public ICollection<CopticDateDto> CopticDates { get; set; }
        public ICollection<ChristDateDto> ChristDates { get; set; }
        public ICollection<WeekDayDto> WeekDays { get; set; }

        public ICollection<HistoricalDateDto> HistoricalDates { get; set; }
        public ICollection<OccasionDto> Occasions { get; set; }
        public ICollection<RelatedToSaintDto> RelatedToSaints { get; set; }
        public ICollection<AttendanceRecordDto> AttendanceRecords { get; set; }
        public ICollection<RelatedTopicDto> RelatedTopics { get; set; }
        public ICollection<DedicationEventDto> DedicationEvents { get; set; }
        public ICollection<AdditionalInformationDto> AdditionalInformations { get; set; }
        public ICollection<PrayerAttachmentDto> PrayerAttachments { get; set; }
        public ICollection<PrayerRitualDto> PrayerRituals { get; set; }
        public ICollection<PrayerExplanationDto> PrayerExplanations { get; set; }
        public ICollection<SourceDto> Sources { get; set; }
        public ICollection<PrayerContemplationDto> PrayerContemplations { get; set; }
        public ICollection<PrayerWitnessDto> PrayerWitnesses { get; set; }
        public ICollection<PrayerActionDto> PrayerActions { get; set; }
        public List<TextDto> Texts { get; set; }

    }
}
