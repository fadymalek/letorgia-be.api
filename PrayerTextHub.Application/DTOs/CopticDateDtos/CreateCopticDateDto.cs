using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.CopticDateDtos
{
    public class CreateCopticDateDto
    {
        public int PrayerId { get; set; }
        public string Description { get; set; }
        public int CopticDateInt { get; set; }
        public int MonthInt { get; set; }
        
    }

}
