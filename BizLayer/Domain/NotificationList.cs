using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class NotificationList
    {
        public long NotificationID { get; set; }
        public string NotificationHeading { get; set; }
        public string NotificationContent { get; set; }
        public long MobileNo { get; set; }
        public string UserType { get; set; }
        public string Segment { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public bool IsActive { get; set; }
    }
}
