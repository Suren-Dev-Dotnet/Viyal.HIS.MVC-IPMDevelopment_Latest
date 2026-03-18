using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public  class EventManagemntInfo
    {
        public long SeqID { get; set; }
        public string EventName { get; set; }
        public long UserID { get; set; }
        public long HospitalID { get; set; }
        public string CreateDatetime { get; set; }
        public string UserName { get; set; }
        public string Uname { get; set; }
    }
}
