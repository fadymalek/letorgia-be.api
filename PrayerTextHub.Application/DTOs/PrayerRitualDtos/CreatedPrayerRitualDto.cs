using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.PrayerRitualDtos
{
    public class CreatedPrayerRitualDto
    {
        public int PrayerId { get; set; }
        public string RitualName { get; set; }
        public string RitualDescription { get; set; }
    }

}
