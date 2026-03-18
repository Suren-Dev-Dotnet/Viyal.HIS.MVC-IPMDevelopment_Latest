using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CommonInvestigationMaster
    {
        public long InvestigationSeqid { get; set; }
        public string InvestigationName { get; set; }
        public bool IsActive { get; set; }
    }
}
