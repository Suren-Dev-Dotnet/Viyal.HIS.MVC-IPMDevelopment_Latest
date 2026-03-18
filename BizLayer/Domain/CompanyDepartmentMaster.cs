using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CompanyDepartmentMaster
    {
        public long DeptId { get; set; }
        public string DeptName { get; set; }
        public long CompanyID { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedDatetime { get; set; }
        public int ModifiedBy { get; set; }
        public string ModifiedDatetime { get; set; }
        public long HospitalID { get; set; }
    }
}
