using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.PrayerDtos
{
    public class CreatePrayerDto
    {
        [Required]
        public List<string> Names { get; set; } 
        public string Description { get; set; }
        public string Status { get; set; }
        public bool Visibility { get; set; }
        public bool Active { get; set; } = true;
        public bool Mandatory { get; set; }
        public bool IsSaid { get; set; }
        public int TaksId { get; set; }
        public int Level { get; set; }
        public int? TypeId { get; set; }
        public int? TuneId { get; set; }
        public int? CategoryId { get; set; }
        public int? PrayBelongToId { get; set; }
    }

}
