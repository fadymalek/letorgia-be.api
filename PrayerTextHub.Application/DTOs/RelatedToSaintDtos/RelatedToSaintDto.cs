using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.RelatedToSaintDtos
{
    public class RelatedToSaintDto
    {
        public int Id { get; set; }
        public string SaintName { get; set; }
        public string RelatedSaintDescription { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }

}
