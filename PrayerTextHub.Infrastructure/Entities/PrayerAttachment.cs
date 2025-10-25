using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Infrastructure.Entities
{
    public class PrayerAttachment
    {
        public int Id { get; set; }
        public int PrayerId { get; set; }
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
