using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.PrayerAttachmentDtos
{
    public class CreatedPrayerAttachmentDto
    {
        public int PrayerId { get; set; }
        public string AttachmentType { get; set; }
        public string AttachmentName { get; set; }
        public string LinkYoutube { get; set; }
        public IFormFile GifImage { get; set; } // File for GIF image
        public IFormFile ThumbnailOrPhoto { get; set; } // File for thumbnail or photo}

    }
}
