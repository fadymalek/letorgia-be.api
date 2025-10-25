using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.PrayerExplanation
{
    public class CreatedPrayerExplanationDto
    {
        public int PrayerId { get; set; }
        public string ExplanationText { get; set; }
        public string ExplanationName { get; set; }

    }

}
