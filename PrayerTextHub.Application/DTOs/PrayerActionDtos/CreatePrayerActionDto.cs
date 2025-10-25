using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.PrayerActionDtos
{
    public class CreatePrayerActionDto
    {
        public int PrayerId { get; set; }
        public string ActionDescription { get; set; }
        public string ActionName { get; set; }
    }

}
