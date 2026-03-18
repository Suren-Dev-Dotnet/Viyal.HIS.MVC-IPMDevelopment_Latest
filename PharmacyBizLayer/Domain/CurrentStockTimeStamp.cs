using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class CurrentStockTimeStamp
    {
        public int PH_CUR_STOCK { get; set; }
        public byte[] LastTimeStamp { get; set; }
    }
}
