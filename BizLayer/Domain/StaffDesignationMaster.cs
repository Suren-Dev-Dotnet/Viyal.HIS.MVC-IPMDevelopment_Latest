using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class StaffDesignationMaster
    {
        public long DesignationID { get; set; }
        public string DesignationName { get; set; }
        public long CompanyID { get; set; }
        public int CreatedUser { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public int ModifiedUser { get; set; }
        public bool IsActive { get; set; }
        public long ClinicID { get; set; }
        public long HospitalID { get; set; }
    }
}
