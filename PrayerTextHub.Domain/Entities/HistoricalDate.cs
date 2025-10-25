using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Domain.Entities
{
    public class HistoricalDate
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public bool IsAD { get; set; }
        public string DateValue { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }

        // Navigation property
        public Prayer Prayer { get; set; }
    }
}
