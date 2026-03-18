using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class HIS_Insurance_Claim
    {
        public long HIS_INS_ClaimID { get; set; }
        public int HIS_INS_AdmissionID { get; set; }
        public long HIS_INS_ClaimBillNo { get; set; }
        public string HIS_INS_ClaimBillID { get; set; }
        public decimal HIS_INS_ClaimBillAmt { get; set; }
        public int HIS_INS_CompanyID { get; set; }
        public bool HIS_IsSendtoClaim { get; set; }
        public decimal HIS_SendClaimAmt { get; set; }
        public string HIS_ClaimSendDate { get; set; }
        public decimal HIS_ClaimDeduction { get; set; }
        public bool HIS_IsReceiveClaim { get; set; }
        public decimal HIS_ReceiveClaimAmt { get; set; }
        public string HIS_ReceiveClaimDate { get; set; }
        public decimal HIS_CurrentPendingAmt { get; set; }
        public decimal HIS_ClaimPendingAmt { get; set; }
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
        public string CurrentDate { get; set; }

        public string GroupName { get; set; }
        public long ClinicID { get; set; }
    }
}
