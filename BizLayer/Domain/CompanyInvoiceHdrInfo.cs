using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CompanyInvoiceHdrInfo
    {
        public long HIS_TransID { get; set; }
        public long CompanyID { get; set; }
        public string HIS_BatchID { get; set; }
        public decimal HIS_TotalValue { get; set; }
        public string HIS_FromDate { get; set; }
        public string HIS_ToDate { get; set; }
        public bool HIS_IsSendtoClaim { get; set; }
        public decimal HIS_SendClaimAmt { get; set; }
        public bool HIS_IsReceiveClaim { get; set; }
        public decimal HIS_ReceiveClaimAmt { get; set; }
        public string HIS_ReceiveClaimDate { get; set; }
        public decimal HIS_CurrentPendingAmt { get; set; }
        public decimal HIS_ClaimPendingAmt { get; set; }
        public decimal HIS_ClaimDeduction { get; set; }
        public decimal HIS_ClaimWriteoff { get; set; }
        public string HIS_ClaimType { get; set; }
        public string HIS_ClaimComments { get; set; }
        public bool HIS_Active { get; set; }
        public string HIS_CreateDt { get; set; }
        public int HIS_CREATEDBY { get; set; }
        public int HIS_MODIFYBY { get; set; }
        public string HIS_MODIFYDATE { get; set; }
        public string HIS_ClaimTransType { get; set; }
        public string HIS_TransReferenceNo { get; set; }
        public long HospitalID { get; set; }
        public bool HIS_IsReuse { get; set; }

        public string CompanyName { get; set; }
        public string CurrentDate { get; set; }
        public string UserName { get; set; }
        public long ClinicID { get; set; }
        public string ClinicName { get; set; }
    }
}
