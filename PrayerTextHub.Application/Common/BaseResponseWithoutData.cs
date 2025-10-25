using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Common
{
    public class BaseResponseWithoutData<ViewModel>
    {
        public bool Result { get; set; }
        public List<Error> Errors { get; set; } = new List<Error>();
    }
}
