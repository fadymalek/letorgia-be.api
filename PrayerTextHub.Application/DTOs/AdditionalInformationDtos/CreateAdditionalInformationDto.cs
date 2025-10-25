using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.AdditionalInformationDtos
{
    public class CreateAdditionalInformationDto
    {
        public int PrayerId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

    }

}
