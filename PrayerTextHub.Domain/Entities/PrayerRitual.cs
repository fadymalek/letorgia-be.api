using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Domain.Entities
{
    //شرح الطقس
    public class PrayerRitual
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public string RitualName { get; set; }
        public string RitualDescription { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
        public int CreatedBy { get; set; }

        // Navigation property
        public Prayer Prayer { get; set; }
    }
}
