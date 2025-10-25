using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Infrastructure.Entities
{
    public class PrayerExplanation
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public string ExplanationText { get; set; }
        public string ExplanationName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }

        // Navigation property
        public Prayer Prayer { get; set; }
    }
}
