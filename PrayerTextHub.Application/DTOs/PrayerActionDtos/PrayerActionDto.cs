using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.PrayerActionDtos
{
    public class PrayerActionDto
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public string ActionDescription { get; set; }
        public string ActionName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
        public string CreatedBy { get; set; }

    }
}
