using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Domain.Entities
{
    public class Text
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public string Arabic { get; set; }
        public string Coptic { get; set; }
        public string Greek { get; set; }
        public string Position { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }

        // Navigation property
        public Prayer Prayer { get; set; }
        public WordProperty WordProperty { get; set; }  
    }
}
