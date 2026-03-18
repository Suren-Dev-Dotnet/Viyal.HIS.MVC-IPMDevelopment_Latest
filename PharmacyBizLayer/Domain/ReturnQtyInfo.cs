using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class ReturnQtyInfo
    {
        public int DrugCode { get; set; }
        public int Qty { get; set; }
        public string Batch { get; set; }
    }
}
