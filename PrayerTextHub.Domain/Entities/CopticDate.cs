using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Domain.Entities
{
    public class CopticDate
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public string Description { get; set; }
        public int CopticDateInt { get; set; }
        public int MonthInt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }

        // Navigation properties
        public Prayer Prayer { get; set; }
    }
}
