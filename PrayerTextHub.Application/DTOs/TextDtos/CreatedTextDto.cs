using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.TextDtos
{
    public class CreatedTextDto
    {
        public int PrayerId { get; set; }
        public string Arabic { get; set; }
        public string Coptic { get; set; }
        public string Greek { get; set; }
        public string Position { get; set; }
    }

}
