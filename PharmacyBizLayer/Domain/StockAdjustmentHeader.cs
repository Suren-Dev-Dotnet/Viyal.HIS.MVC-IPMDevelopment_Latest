using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class StockAdjustmentHeader
    {
        public long SeqID { get; set; }
        public string RefNumber { get; set; }
        public string CreatedDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedDatetime { get; set; }
        public string ModifiedUser { get; set; }
        public bool IsApproved { get; set; }
        public string Status { get; set; }
    }
}
