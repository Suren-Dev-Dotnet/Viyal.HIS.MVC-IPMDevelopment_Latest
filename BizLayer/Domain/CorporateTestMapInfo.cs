using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CorporateTestMapInfo
    {
        public long SeqId { get; set; }
        public long CorporateId { get; set; }
        public long TestId { get; set; }
        public string CorporateAliasName { get; set; }
        public decimal CorporateTestRate { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedDatetime { get; set; }
        public int ModifiedBy { get; set; }
        public string ModifiedDatetime { get; set; }
        public bool IsActive { get; set; }
    }
}
