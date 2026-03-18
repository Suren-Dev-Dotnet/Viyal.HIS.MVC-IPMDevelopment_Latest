using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class AccountPosting
    {
        public string? TRANS_DATE { get; set; }
        public string? DATE { get; set; }
        public string? SHIFT { get; set; }
        public decimal OPPHAMT { get; set; }
        public decimal OPPHTAX { get; set; }
        public decimal OPPHTOTAL { get; set; }
        public decimal IPPHAMT { get; set; }
        public decimal IPPHTAX { get; set; }
        public decimal IPPHTOTAL { get; set; }
        public decimal PHARMAMT { get; set; }
        public decimal PHARMTAX { get; set; }
        public decimal PHARMTOTAL { get; set; }
        public decimal FREETOT { get; set; }
        public decimal FREETAX { get; set; }
        public string? Status { get; set; }
        public decimal COLLECTEDAMT { get; set; }
        public decimal Concession { get; set; }
    }
}
