using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Domain.Entities
{
    public class AdditionalInformation
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public string InfoName { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
        public int CreatedBy { get; set; }

        // Navigation property
        public Prayer Prayer { get; set; }
    }
}
