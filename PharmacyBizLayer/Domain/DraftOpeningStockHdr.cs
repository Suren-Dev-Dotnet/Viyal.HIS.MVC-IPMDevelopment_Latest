using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class DraftOpeningStockHdr
    {
        public long SeqID { get; set; }
        public int ItemCatId { get; set; }
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public bool IsActive { get; set; }
        public long HospitalId { get; set; }
        public DraftOpeningStockDtl[] draftOpStockDtl { get; set; }
        public long DtlSeqId { get; set; }
    }
}
