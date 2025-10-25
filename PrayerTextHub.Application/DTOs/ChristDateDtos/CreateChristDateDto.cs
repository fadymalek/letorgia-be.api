using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.ChristDateDtos
{
    public class CreateChristDateDto
    {
        public int PrayerId { get; set; }
        public string Description { get; set; }
        public DateTime DateChrist { get; set; }

    }

}
