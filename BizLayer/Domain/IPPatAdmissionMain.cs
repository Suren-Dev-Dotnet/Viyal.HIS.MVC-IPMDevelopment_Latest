using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPPatAdmissionMain
    {
        public int HIS_Pat_AdmissionID { get; set; }
        public string HIS_PatientID { get; set; }
        public bool HIS_ISNEWBORN { get; set; }
        public string HIS_MOTHERID { get; set; }
        public int HIS_MOTHERADMIT_ID { get; set; }
        public int HIS_AdmitBedID { get; set; }
        public int HIS_Primary_BedID { get; set; }
        public int HIS_Second_BedID { get; set; }
        public string HIS_AdmitDtTime { get; set; }
        public int HIS_Admit_DrID { get; set; }
        public bool HIS_AdmitConSentfilled { get; set; }
        public bool HIS_IS_DISCHARGE { get; set; }
        public string HIS_NEXT_OF_KIN { get; set; }
        public string HIS_CONTACTNO { get; set; }
        public string HIS_STANDER_NAME { get; set; }
        public string HIS_STANDER_CONTACTNO { get; set; }
        public int HIS_CurrentBedID { get; set; }
        public string HIS_LocationID { get; set; }
        public string HIS_TransHospitalID { get; set; }
        public bool HIS_Insuranceactive { get; set; }
        public int HIS_InsuranceCompanyID { get; set; }
        public string His_Insurancecompany { get; set; }
        public string His_Insurancepolicyno { get; set; }
        public string His_InsuranceExpirydate { get; set; }
        public string His_InsuranceHoldername { get; set; }
        public string His_InsuranceRelationship { get; set; }
        public bool His_Clinicaldischarge { get; set; }
        public string His_Clinicaldischargedttm { get; set; }
        public string HIS_DELIVERY_TYPE { get; set; }
        public string HIS_DELIVERY_TIME { get; set; }
        public int HIS_TotalnoofBabys { get; set; }
        public int HIS_BabyIdentificationno { get; set; }
        public bool ISPACKAGE { get; set; }
        public int PACKAGEID { get; set; }
        public bool ISFREEPATIENT { get; set; }
        public string Admission_Remarks { get; set; }
        public string HIS_BabyWeight { get; set; }
        public string HIS_ICD10 { get; set; }
        public int BedMovementID { get; set; }
    }
}
