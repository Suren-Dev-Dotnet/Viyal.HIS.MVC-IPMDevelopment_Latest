using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class StockAdjustmentDetails
    {
        public long DtlSeqID { get; set; }
        public long HeaderSeqID { get; set; }
        public int DrugCode { get; set; }
        public string BeforeBatch { get; set; }
        public string BeforeExpiry { get; set; }
        public int BeforeStock { get; set; }
        public decimal BeforeCost { get; set; }
        public decimal BeforeMRP { get; set; }
        public string AfterBatch { get; set; }
        public string AfterExpiry { get; set; }
        public int AfterStock { get; set; }
        public decimal AfterCost { get; set; }
        public decimal AfterMRP { get; set; }
        public string StoreName { get; set; }
        public string? RefNumber { get; set; }
        public string? User_Comments { get; set; }
        public string? Approver_Comments { get; set; }
        public string? CreatedDatetime { get; set; }
        public string? CreatedUser { get; set; }
        public string? ModifiedDatetime { get; set; }
        public string? ModifiedUser { get; set; }
        public string ?IsAction { get; set; }
        public string? Status { get; set; }
        
        public int? IsApprove { get; set; }

    }
}
