using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.DTOs.PrayerBelongToDtos
{
    public class CreatePrayBelongTo
    {
        public string BelongtoName { get; set; }
        public string decription { get; set; }
        public bool IsActive { get; set; }
       
    }
}
