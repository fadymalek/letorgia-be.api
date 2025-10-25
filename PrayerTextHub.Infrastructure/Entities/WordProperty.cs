using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Infrastructure.Entities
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
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }

        // Navigation property
        [ForeignKey("TextId")]
        public Text Text { get; set; }
    }
}
