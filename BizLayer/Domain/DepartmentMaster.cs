using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class DepartmentMaster
    {
        public long SNO { get; set; }
        public long DeptSeqID { get; set; }
        public string DepartmentName { get; set; }
        public DateTime CreatedDatetime { get; set; }
        public DateTime ModifiedDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public string HospitalID { get; set; }
        public bool Isactive { get; set; }
        public bool IsCrossReferral { get; set; }
        public string CreatedDate { get; set; }
        public string ModifyDate { get; set; }
        public virtual long SpecialityID { get; set; }
        public virtual string Speciality_Name { get; set; }

        public bool IsHospital { get; set; }
        public bool IsLab { get; set; }
        public string DepartmentType { get; set; }
    }
}
