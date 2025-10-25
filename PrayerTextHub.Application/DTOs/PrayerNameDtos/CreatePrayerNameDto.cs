using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.PrayerNameDtos
{
    public class CreatePrayerNameDto
    {
        public string Name { get; set; }
        public int PrayerId { get; set; }
    }
}
