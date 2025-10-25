using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Domain.Entities
{
    public class PrayerAction
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public string ActionDescription { get; set; }
        public string ActionName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
        public int CreatedBy { get; set; }

        // Navigation property
        public Prayer Prayer { get; set; }
    }
}
