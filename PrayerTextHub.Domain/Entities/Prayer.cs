using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PrayerTextHub.Domain.Entities
{
    public class Prayer
    {
        [Required]
        public int Id { get; set; } 
        public string Name { get; set; } 
        public string Description { get; set; } 
        public int UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public string Status { get; set; } 
        public bool Visibility { get; set; } 
        public int BelongsTo { get; set; } 
        public bool Active { get; set; } = true; 
        public bool Mandatory { get; set; } 
        public bool IsSaid { get; set; }
        public int TaksId { get; set; }
        public int Level { get; set; }
        public int? TypeId { get; set; }
        public int? TuneId { get; set; }
        public int? CategoryId { get; set; }
        public int? PrayBelongToId { get; set; }


        //Navigation properties
        [JsonIgnore]
        public Tune Tune { get; set; }
        public PrayType Type { get; set; }
        [JsonIgnore]
        public PrayBelongTo PrayBelongTo { get; set; }
        public PrayCategory Category { get; set; }
        public ICollection<CopticDate> CopticDates { get; set; }
        public ICollection<ChristDate> ChristDates { get; set; }
        public ICollection<WeekDay> WeekDays { get; set; }
        public ICollection<HistoricalDate> HistoricalDates { get; set; }
        public ICollection<Occasion> Occasions { get; set;}
        public ICollection<RelatedToSaint> RelatedToSaints { get; set; }
        public ICollection<AttendanceRecord> AttendanceRecords { get; set; }
        public ICollection<RelatedTopic> RelatedTopics { get; set; }
        public ICollection<DedicationEvent> DedicationEvents { get; set;}
        public ICollection<AdditionalInformation> AdditionalInformations { get; set; }
        public ICollection<PrayerAttachment> PrayerAttachments { get; set; }
        public ICollection<PrayerRitual> PrayerRituals { get; set; }
        public ICollection<PrayerExplanation> PrayerExplanations { get; set; }
        public ICollection<Source> Sources { get; set; }
        public ICollection<PrayerContemplation> PrayerContemplations { get; set; }
        public ICollection<PrayerWitness> PrayerWitnesses { get; set; }
        public ICollection<PrayerAction> PrayerActions { get; set;}


        }
    
}
