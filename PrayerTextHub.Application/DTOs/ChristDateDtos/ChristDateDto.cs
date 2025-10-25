using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.ChristDateDtos
{
    public class ChristDateDto
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public string Description { get; set; }
        public DateTime DateChrist { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }
}
