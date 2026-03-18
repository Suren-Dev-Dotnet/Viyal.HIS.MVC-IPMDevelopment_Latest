using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class SendEmailInfo
    {
        public string senderEmailId { get; set; }
        public string? UseremailId { get; set; }
        public string emailSubjectTo { get; set; }
        public string emailBody { get; set; }
    }
}
