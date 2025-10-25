using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Domain.Entities
{
    public class Tune 
    {
        public int Id { get; set; }
        public string TuneName { get; set;}
        public string Description { get; set;}
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set;}
        public bool IsActive { get; set; }
        
        //Navigation properties 
        public Prayer Prayer { get; set; }
    }
}
