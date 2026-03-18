using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class DispensePin
    {
        public long UserSeqId { get; set; }
        public string StoreName { get; set; }
        public long StoreCode { get; set; } 
        public long PH_SeqId { get; set; }
    }
}
