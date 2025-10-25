using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.PrayerBelongToDtos
{
    public class PrayBelongToDto
    {
        public int Id { get; set; }
        public string belongtoName { get; set; }
        public string decription { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
        public string CreatedBy { get; set; }

    }

}
