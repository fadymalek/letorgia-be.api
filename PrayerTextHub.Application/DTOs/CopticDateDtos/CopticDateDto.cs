using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.CopticDateDtos
{
    public class CopticDateDto
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public string Description { get; set; }
        public int CopticDateInt { get; set; }
        public int MonthInt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }
}
