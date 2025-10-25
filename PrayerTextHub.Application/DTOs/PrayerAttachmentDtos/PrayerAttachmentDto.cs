using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.PrayerAttachmentDtos
{
    public class PrayerAttachmentDto
    {
        public int Id { get; set; }
        public string AttachmentType { get; set; }
        public string AttachmentName { get; set; }
        public string LinkYoutube { get; set; }
        public string GifImage { get; set; }
        public string ThumbnailOrPhoto { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }

}
