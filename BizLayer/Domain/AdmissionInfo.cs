namespace BizLayer.Domain
{
    public class AdmissionInfo
    {
        public string? HIS_Remarks { get; set; }//add new
        public string? Name { get; set; }
        public string? RelationName { get; set; }
        public int HIS_Pat_AdmissionID { get; set; }
        public string? HIS_PatientID { get; set; }
        public int HIS_AdmitBedID { get; set; }
        public string? AdmitDate { get; set; }
        public int HIS_CurrentBedID { get; set; }
        public int HIS_Admit_DrID { get; set; }
        public string? DoctorName { get; set; }
        public string? Gender { get; set; }
        public string? MobileNumber { get; set; }
        public string? SUMMARY { get; set; }
        public bool HIS_IS_DISCHARGE { get; set; }
        public bool His_Clinicaldischarge { get; set; }
        public string? His_Clinicaldischargedttm { get; set; }
        public bool His_PhysicalDischarge { get; set; }
        public string? His_PhysicalDischargedttm { get; set; }
        public string? HIS_M_BEDDESC { get; set; }
        public string? HIS_M_BEDCONCATALL { get; set; }
        public int HIS_Second_BedID { get; set; }
        public string? TodayDate { get; set; }
        public string? CurrentTime { get; set; }
        public string? PatientName { get; set; }
        public string? HIS_Primary_BedID { get; set; }
        public string? DischargeType { get; set; }
        public int DischargeTypeID { get; set; }
        public bool HIS_Insuranceactive { get; set; }
        public int HIS_InsuranceCompanyID { get; set; }
        public string? His_Insurancecompany { get; set; }
        public bool HIS_IsCompany { get; set; }
        public long HIS_CompanyID { get; set; }
        public string? CompanyName { get; set; }
        public bool isDischarge { get; set; }
        public List<AdmissionInfo>? lstBabyInfo { get; set; }
        public string? PatientAddress { get; set; }
        public string? Age { get; set; }

        public string? HIS_M_CurrentbedDesc { get; set; }//add new ticket no 7
        public string? AdmissionID { get; set; }

    }
}
