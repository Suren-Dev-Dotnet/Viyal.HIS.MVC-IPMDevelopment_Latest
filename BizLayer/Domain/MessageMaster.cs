using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class MessageMaster
    {
        public long MsgId { get; set; }
        public string MsgHeader { get; set; }
        public string MsgContent { get; set; }
        public string PushNotification { get; set; }
        public string UserType { get; set; }
        public bool IsActive { get; set; }
    }
}
