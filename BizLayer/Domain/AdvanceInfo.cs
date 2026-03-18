using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class AdvanceInfo
    {
        public int SNO { get; set; }
        public int HIS_OPIP_AdvanceID { get; set; }
        public int AdvanceId { get; set; }
        public string HIS_OPIP_PatiendID { get; set; }
        public decimal HIS_OPIP_RecvdAmt { get; set; }
        public decimal TotalReceivedAmt { get; set; }
        public decimal HIS_OPIP_CASH { get; set; }
        public decimal HIS_OPIP_CCARD { get; set; }
        public decimal HIS_OPIP_DCARD { get; set; }
        public bool HIS_OPIP_ISAdvanceActive { get; set; }
        public string HIS_OPIP_CollectedUsercode { get; set; }
        public string HIS_OPIP_CollectedDt { get; set; }
        public string HIS_OPIP_AdvanceCollection_Remarks { get; set; }
        public int HIS_IP_PatAdmissionID { get; set; }
        public decimal HIS_Cheq_Amt { get; set; }
        public long HospitalID { get; set; }
        public decimal BankAmt { get; set; }
        public string CreditRefNum { get; set; }
        public string DebitRefNum { get; set; }
        public string BankRef { get; set; }
        public string CheckNo { get; set; }
        public string HIS_M_BEDCONCATALL { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string HIS_AdmitDtTime { get; set; }
        public string HIS_M_BEDDESC { get; set; }
        public string AgeYear { get; set; }
        public string AgeMonth { get; set; }
        public string AgeDay { get; set; }
        public string Gender { get; set; }
        public string DoctorName { get; set; }
        public string RecivedAmountinWords { get; set; }
        public long ClinicID { get; set; }
        public string AdvanceVoucherNo { get; set; }
        public string AdmissionID { get; set; }


    }
}
