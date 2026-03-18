using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class StockTransferInfo
    {
        public string FromStoreName { get; set; }
        public string ToStoreName { get; set; }
        public string? FromAliasName { get; set; } // suren code 
        public string? ToAliasName { get; set; } // suren code 
        public string? FromClientName { get; set; } // suren added this line for FromCLientname for ticket number 198
        public string? ToClientName { get; set; } // suren code 
        public string? FromClientAddress { get; set; } // suren code 
        public string? ToClientAddress { get; set; } // suren code 
        public StockTransferDetailsInfo[] TransferDeatils { get; set; }
    }
    public class StockTransferDetailsInfo
    {
        public string BrandName { get; set; }
        public string Expiry { get; set; }
        public string Batch { get; set; }
        public int StockTransferTo { get; set; }
        public int StockTransfer { get; set; }
        public int StockBalance { get; set; }
        public int DrugCode { get; set; }
        public decimal MRP { get; set; }
        public decimal Cost { get; set; }
    }
}
