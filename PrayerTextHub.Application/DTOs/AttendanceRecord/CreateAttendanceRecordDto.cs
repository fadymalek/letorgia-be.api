using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.AttendanceRecord
{
    public class CreateAttendanceRecordDto
    {
        public int PrayerId { get; set; }
        public string AttendanceDescription { get; set; }
        public string AttendancePerson { get; set; }

    }

}
