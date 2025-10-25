using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.PrayerWitnessDtos
{
    public class CreatedPrayerWitnessDto
    {
        public int PrayerId { get; set; }
        public string WitnessText { get; set; }
        public string Verse { get; set; }
        public string Chapter { get; set; }
        public string Book { get; set; }
    }

}
