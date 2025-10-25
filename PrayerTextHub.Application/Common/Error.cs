using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace PrayerTextHub.Application.Common
{
    public class Error
    {

        public string errorMSG;

        public string errorCode;

        [DataMember]
        public string ErrorMSG
        {
            get
            {
                return errorMSG;
            }

            set
            {
                errorMSG = value;
            }
        }
        [DataMember]
        public string ErrorCode
        {
            get
            {
                return errorCode;
            }

            set
            {
                errorCode = value;
            }
        }
    }
}
