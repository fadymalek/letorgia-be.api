using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.HistoricalDateDtos
{
    public class HistoricalDateDto
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public bool IsAD { get; set; }
        public string DateValue { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }

}
