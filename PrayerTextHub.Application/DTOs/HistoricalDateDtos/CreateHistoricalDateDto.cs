using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.HistoricalDateDtos
{
    public class CreateHistoricalDateDto
    {
        public int PrayerId { get; set; }
        public bool IsAD { get; set; }
        public string DateValue { get; set; }
        public string Description { get; set; }
       
    }

}
