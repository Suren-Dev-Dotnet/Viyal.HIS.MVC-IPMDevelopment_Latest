using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class SMSUsers
    {
        public long SMSUserID { get; set; }
        public long SMSMobileno { get; set; }
        public string SMSCreatedDatetime { get; set; }
        public string ResponseMsg { get; set; }
        public string TypeofMsg { get; set; }
        public bool IsActive { get; set; }
    }
}
