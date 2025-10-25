using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.WeekDayDtos
{
    public class CreatedWeekDayDto
    {
        public int PrayerId { get; set; }
        public DayOfWeekEnum Weekday { get; set; }
    }

}
