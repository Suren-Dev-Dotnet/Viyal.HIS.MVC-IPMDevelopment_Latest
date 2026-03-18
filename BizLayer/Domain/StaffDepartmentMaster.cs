using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class StaffDepartmentMaster
    {
        public long DepartmentID { get; set; }
        public string DepartmentName { get; set; }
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
