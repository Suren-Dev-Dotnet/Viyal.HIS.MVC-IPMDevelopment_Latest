using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class InvoiceReturnDetails
    {
        public long Ph_Ret_DtlSeqID { get; set; }
        public long Ph_Ret_SeqID { get; set; }
        public int Ph_Ret_DrugCode { get; set; }
        public string? Ph_Ret_InvoiceNo { get; set; }
        public string? Ph_Ret_BrandName { get; set; }
        public string? Ph_Ret_Batch { get; set; }
        public string? Ph_Ret_Cat_Name { get; set; }
        public string? Ph_Ret_ExpiryDate { get; set; }
        public int Ph_Ret_Qty { get; set; }
        public string? Ph_Ret_CreatedDateTime { get; set; }
        public decimal Ph_Ret_EachRate { get; set; }
        public decimal Ph_Ret_RowAmt { get; set; }
        public decimal Ph_Ret_RowTax { get; set; }
        public decimal Ph_Ret_RowNetAmt { get; set; }
        public decimal Ph_Ret_ReminQty { get; set; }
        public decimal Ph_Ret_BillCost { get; set; }
        public decimal Ph_Ret_GST { get; set; }
        public string? IsChanged { get; set; }
        public int PackQty { get; set; }
    }
}
