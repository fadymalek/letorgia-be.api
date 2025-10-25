using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.AttendanceRecord
{
    public class AttendanceRecordDto
    {
        public int Id { get; set; }
        public string AttendanceDescription { get; set; }
        public string AttendancePerson { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

}
