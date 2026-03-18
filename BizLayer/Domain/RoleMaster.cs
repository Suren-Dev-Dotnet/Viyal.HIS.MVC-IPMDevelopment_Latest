using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class RoleMaster
    {
        public long Roleseqid { get; set; }
        public string Rolename { get; set; }
        public long HospitalID { get; set; }
        public long ClinicID { get; set; }
        public decimal AllowedDiscount { get; set; }
        public bool IsDiscountallowed { get; set; }
        public long CreatedByRoleId { get; set; }
        public bool IsAdminRole { get; set; }
        public long AdminRoleId { get; set; }
        public bool MyPatientData { get; set; }
        public bool AllPatientData { get; set; }
        public bool AllDoctorData { get; set; }
        public bool DocumentUpload { get; set; }
        public DateTime CreatedDatetime { get; set; }
        public DateTime ModifiedDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public bool IsActive { get; set; }


        public string MenuName { get; set; }
    }
}
