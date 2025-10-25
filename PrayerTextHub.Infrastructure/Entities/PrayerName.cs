using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Infrastructure.Entities
{
    public class PrayerName
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int PrayerId { get; set; } // Foreign Key
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }

        // Navigation Property
        public Prayer Prayer { get; set; }
    }

}
