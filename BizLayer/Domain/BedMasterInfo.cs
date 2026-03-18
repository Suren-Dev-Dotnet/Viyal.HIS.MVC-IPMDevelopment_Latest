using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class BedMasterInfo
    {
        public int HIS_M_BEDID { get; set; }
        public string HIS_M_BEDCONCATALL { get; set; }
        public string HIS_M_BEDDESC { get; set; }
        public int HIS_M_BED_CATEGORYID { get; set; }
        public int HIS_M_BEDWARDID { get; set; }
        public bool HIS_ISACTIVE { get; set; }
        public string HIS_BED_CREATEDBY { get; set; }
        public string HIS_BED_CREATEDTTM { get; set; }
        public string HIS_BED_MODIFIEDBY { get; set; }
        public string HIS_BED_MODIFIEDTTM { get; set; }
        public long HospitalID { get; set; }
        public string HIS_M_BedCategoryName { get; set; }
        public string HIS_M_Category_Rate { get; set; }
        public string HIS_M_NursCharge_Rate { get; set; }
        public string HIS_M_OtherSpecialCharge { get; set; }
        public string HIS_M_BEDWardName { get; set; }
        public string Gender { get; set; }
        public long SNO { get; set; }
        public int HIS_BEDSTATUSID { get; set; }
        public long NoOfBed { get; set; }
        public string HIS_STATUSDesc { get; set; }
        public string HIS_PatientID { get; set; }
        public long HIS_Pat_AdmissionID { get; set; }
        public string HIS_Second_BedID { get; set; }//add new
        public long ClinicID { get; set; }



    }
}
