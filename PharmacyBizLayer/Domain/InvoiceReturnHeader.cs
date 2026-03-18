using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class InvoiceReturnHeader
    {
        public long Ph_Ret_SeqID { get; set; }
        public int Ph_Ret_SupplierID { get; set; }
        public string? Ph_Ret_InvoiceNo { get; set; }
        public string? Ph_Ret_Processkey { get; set; }
        public string? Ph_Stock_ReturnType { get; set; }
        public string? Ph_Ret_DateTime { get; set; }
        public string? Ph_Ret_Comments { get; set; }
        public bool Ph_Ret_IsActive { get; set; }
        public string? Ph_Ret_CreatedUser { get; set; }
        public string? Ph_Ret_ModifiedUser { get; set; }
        public string? Ph_Ret_CreatedDate { get; set; }
        public string? Ph_Ret_ModifiedDate { get; set; }
        public string? Ph_Ret_StoreName { get; set; }
        public string? Ph_Ret_UserName { get; set; }
        public decimal Ph_Ret_Amount { get; set; }
        public decimal Ph_Ret_Tax { get; set; }
        public decimal Ph_Ret_Roundoff { get; set; }
        public decimal Ph_Ret_NetAmt { get; set; }
        public decimal Ph_Ret_CashReceived { get; set; }
        public decimal Ph_Ret_Concession { get; set; }
        public long HospitalID { get; set; }
        public InvoiceReturnDetails[] InvoiceReturnDetails { get; set; }
        public string? SupplierInvoiceDate { get; set; }
        public string? SupplierName { get; set; }
        public string? InvoiceType { get; set; }
        public string? InvoiceGSTType { get; set; }
    }
}
