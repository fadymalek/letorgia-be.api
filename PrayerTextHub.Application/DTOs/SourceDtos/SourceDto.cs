using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.SourceDtos
{
    public class SourceDto
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public string SourceName { get; set; }
        public string Type { get; set; }
        public DateTime Date { get; set; }
        public string ReferenceNumber { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public string Text { get; set; }
        public string Attachments { get; set; }
        public string Others { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }

}
