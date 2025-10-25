using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Domain.Entities
{
    public class WordProperty
    {
        public int Id { get; set; }
        public int TextId { get; set; }
        public string Meaning { get; set; }
        public string WordType { get; set; }
        public string Explanation { get; set; }
        public string VideoLink { get; set; }
        public string ActionDescription { get; set; }
        public string WitnessText { get; set; }
        public string OtherProperties { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
        public int CreatedBy { get; set; }

        // Navigation property
        public Text Text { get; set; }
    }
}
