using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.PrayerWitnessDtos
{
    public class PrayerWitnessDto
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public string Verse { get; set; }
        public string Chapter { get; set; }
        public string Book { get; set; }
        public string WitnessText { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }

}
