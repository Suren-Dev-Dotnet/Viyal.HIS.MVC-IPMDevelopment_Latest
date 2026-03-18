using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class PatientInfo
    {
        public string Lis_PatFirstName { get; set; }
        public string Lis_Sex { get; set; }
        public string Lis_AgeDays { get; set; }
        public string Lis_AgeMonth { get; set; }
        public string Lis_AgeYear { get; set; }
        public string HIS_RELATION { get; set; }
        public string HIS_RELATIONNAME { get; set; }
        public string HIS_PHONE { get; set; }
        public string LisAddress { get; set; }
        public string LIS_RefDRNAME { get; set; }
        public string LIS_RefrDRid { get; set; }
        public string LIS_VisitType { get; set; }
        public string LIS_Pattype { get; set; }
        public string Lis_Patient_Id { get; set; }
        public string LIS_VisitDate { get; set; }
        public long PatSeqID { get; set; }
        public bool IsCompanyBill { get; set; }
        public int PH_CSH_CompanyId { get; set; }
        public bool HIS_IsCompany { get; set; }
        public string HIS_CompanyName { get; set; }
        public string HIS_StaffID { get; set; }
        public string HIS_StaffDepartment { get; set; }
        public bool HIS_IsPatientResponsible { get; set; }
        public string Lis_Salutation { get; set; }
        public string VisitDatetime { get; set; }
        public long AdmitID { get; set; }
        public long BedID { get; set; }
        public bool HIS_Insuranceactive { get; set; }
        public long HIS_InsuranceCompanyID { get; set; }
        public string InsuranceName { get; set; }

        public decimal DiscountPre { get; set; }  // SR_DEV -- issue 3 ticket no 497
        public long ClinicID { get; set; }

    }
}
