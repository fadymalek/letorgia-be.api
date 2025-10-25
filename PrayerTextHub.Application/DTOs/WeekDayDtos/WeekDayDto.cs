using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.WeekDayDtos
{
    public class WeekDayDto
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public DayOfWeekEnum Weekday { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }
}
