using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.PrayerRitualDtos
{
    public class PrayerRitualDto
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public string RitualName { get; set; }
        public string RitualDescription { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }

}
