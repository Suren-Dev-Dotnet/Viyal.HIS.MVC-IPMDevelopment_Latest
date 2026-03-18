using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class BillHoldHeaderInfo
    {
        public long SeqID { get; set; }
        public string HoldNumber { get; set; }
        public string PatientID { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public string Age { get; set; }
        public string MobileNo { get; set; }
        public string Doctor { get; set; }
        public string Realtion { get; set; }
        public string StoreName { get; set; }
        public bool IsActive { get; set; }
        public string CreatedUser { get; set; }
        public string CreateDatetime { get; set; }
        public string HospitalID { get; set; }
        public bool IsIntent { get; set; }
        public long ClinicID { get; set; }
        public bool Pattype { get; set; }
        public bool HIS_PatType { get; set; }
        public string LIS_Pattype { get; set; }
        public string HIS_CompanyName { get; set; }
    }
}
