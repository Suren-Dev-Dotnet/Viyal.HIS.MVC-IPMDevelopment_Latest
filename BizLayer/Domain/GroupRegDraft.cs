using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class GroupRegDraft
    {
        public long? SeqID { get; set; }
        public long CompanyID { get; set; }
        public long PatSeqID { get; set; }
        public string PatientID { get; set; }
        public string Title { get; set; }
        public string PatientName { get; set; }
        public string Gender { get; set; }
        public int AgeYear { get; set; }
        public long MobileNumber { get; set; }
        public string StaffID { get; set; }
        public string StaffDepartment { get; set; }
        public string PatientType { get; set; }
        public int CreatedUser { get; set; }
        public string CreatedDatetime { get; set; }
        public int ModifiedUser { get; set; }
        public string ModifiedDatetime { get; set; }
        public bool IsActive { get; set; }
        public long ClinicID { get; set; }
        public long HospitalID { get; set; }
    }
}
