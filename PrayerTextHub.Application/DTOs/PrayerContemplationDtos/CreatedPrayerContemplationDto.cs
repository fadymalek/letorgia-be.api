using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.PrayerContemplation
{
    public class CreatedPrayerContemplationDto
    {
        public int PrayerId { get; set; }
        public string ContemplationText { get; set; }
        public string ContemplationName { get; set; }
    }

}
