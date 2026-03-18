using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class IPStatmentPatient
    {
        public string R_NAME { get; set; }
        public string HIS_PATIENTID { get; set; }
        public string PATIENT_NAME { get; set; }
        public string DOB { get; set; }
        public int HIS_PAT_ADMISSIONID { get; set; }
        public string HIS_ADMITDTTIME { get; set; }
        public string LIS_REFDRNAME { get; set; }
        public string STATUS { get; set; }
        public decimal Advance { get; set; }
        public decimal Billed { get; set; }
        public decimal Balance { get; set; }
    }
}
