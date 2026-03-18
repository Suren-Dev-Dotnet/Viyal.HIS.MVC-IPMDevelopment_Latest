using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class TermsConditions
    {
        public long SeqID { get; set; }
        public long Userid { get; set; }
        public string TermsandConditions { get; set; }
        public string PrivacyPolicy { get; set; }
        public bool IsActive { get; set; }
        public string CreatedDttime { get; set; }
        public string ModifiedDttime { get; set; }
    }
}
