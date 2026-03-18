using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CompanyInvoiceTransactionDetails
    {
        public long TransID { get; set; }
        public long InvoiceTransID { get; set; }
        public long CompanyID { get; set; }
        public string BatchID { get; set; }
        public decimal HIS_TotalValue { get; set; }
        public decimal HIS_ReceiveClaimAmt { get; set; }
        public string HIS_ReceiveClaimDate { get; set; }
        public decimal HIS_CurrentPendingAmt { get; set; }
        public decimal HIS_ClaimDeduction { get; set; }
        public decimal HIS_ClaimWriteoff { get; set; }
        public string HIS_ClaimTransType { get; set; }
        public string HIS_TransReferenceNo { get; set; }
        public string HIS_CreatedDate { get; set; }
        public int HIS_CreatedBy { get; set; }
        public int HIS_ModifyBy { get; set; }
        public string HIS_ModifyDate { get; set; }
        public bool HIS_Active { get; set; }
        public long HospitalID { get; set; }
    }
}
