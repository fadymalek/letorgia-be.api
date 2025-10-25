using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.PrayerContemplation
{
    public class PrayerContemplationDto
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public string ContemplationText { get; set; }
        public string ContemplationName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }
}
