using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.DedicationEventDtos
{
    public class CreateDedicationEventDto
    {
        public int PrayerId { get; set; }
        public string EventType { get; set; }
        public string Description { get; set; }
       
    }

}
