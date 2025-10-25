using PrayerTextHub.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.CriticizeResponseDto
{
    public class CreateCriticizeDto
    {
        public int PrayerId { get; set; }
        public string Title { get; set; }  // Title or label for the button.
        public string Type { get; set; }   // Type of critique.
        public string Response { get; set; }  // Response to the critique.
        public string Status { get; set; }  // Status or additional description.

       
    }

}
