using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrayerTextHub.Application.DTOs.WordPropertyDtos;

namespace PrayerTextHub.Application.DTOs.TextDtos
{
    public class TextDto
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
        public string Arabic { get; set; }
        public string Coptic { get; set; }
        public string Greek { get; set; }
        public string Position { get; set; }
        public WordPropertyDto WordProperties { get; set; }
    }
}
