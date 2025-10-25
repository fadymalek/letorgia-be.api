using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Infrastructure.Entities
{
    public class Criticize
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public string Title { get; set; } 
        public string Type { get; set; }  
        public string Response { get; set; }  
        public string Status { get; set; }  
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }
}
