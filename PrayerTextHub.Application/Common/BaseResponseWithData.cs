using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PrayerTextHub.Application.Common
{
    public class BaseResponseWithData<ViewModel>
    {
        public bool Result { get; set; }
        public List<Error> Errors { get; set; } = new List<Error>();
        public ViewModel Data { get; set; }
    }
}
