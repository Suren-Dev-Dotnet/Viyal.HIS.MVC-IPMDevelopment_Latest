using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class EmailMaster
    {
        public long SeqId { get; set; }
        public string Title { get; set; }
        public string EmailSubject { get; set; }
        public string EmailBody { get; set; }
        public bool IsActive { get; set; }
    }
}
