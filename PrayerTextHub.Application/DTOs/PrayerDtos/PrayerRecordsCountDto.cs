using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.PrayerDtos
{
    public class PrayerRecordsCountDto
    {
        public int PrayerId { get; set; }                 // Prayer ID
        public int PrayerActionsCount { get; set; }       // Count of Prayer Actions
        public int TextsCount { get; set; }               // Count of Texts
        public int CopticDatesCount { get; set; }         // Count of Coptic Dates
        public int ChristDatesCount { get; set; }         // Count of Christ Dates
        public int WeekDaysCount { get; set; }            // Count of Week Days
        public int HistoricalDatesCount { get; set; }     // Count of Historical Dates
        public int OccasionsCount { get; set; }           // Count of Occasions
        public int RelatedToSaintsCount { get; set; }     // Count of Related to Saints
        public int AttendanceRecordsCount { get; set; }   // Count of Attendance Records
        public int RelatedTopicsCount { get; set; }       // Count of Related Topics
        public int DedicationEventsCount { get; set; }    // Count of Dedication Events
        public int AdditionalInformationsCount { get; set; } // Count of Additional Informations
        public int PrayerAttachmentsCount { get; set; }   // Count of Prayer Attachments
        public int PrayerRitualsCount { get; set; }       // Count of Prayer Rituals
        public int PrayerExplanationsCount { get; set; }  // Count of Prayer Explanations
        public int SourcesCount { get; set; }             // Count of Sources
        public int PrayerContemplationsCount { get; set; } // Count of Prayer Contemplations
        public int PrayerWitnessesCount { get; set; }     // Count of Prayer Witnesses
    }
}
