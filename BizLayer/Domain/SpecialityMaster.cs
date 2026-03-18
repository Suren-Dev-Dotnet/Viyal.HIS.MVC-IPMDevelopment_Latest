using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class SpecialityMaster
    {
        public long SpecialityID { get; set; }
        public string Speciality_Name { get; set; }
        public string Description { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public bool? Isactive { get; set; }
    }
}
