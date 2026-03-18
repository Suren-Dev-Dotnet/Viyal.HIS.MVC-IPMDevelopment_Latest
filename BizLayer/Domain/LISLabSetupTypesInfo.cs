using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class LISLabSetupTypesInfo
    {
        public int TypeID { get; set; }
        public string TypeName { get; set; }
        public bool IsActive { get; set; }
        public long HospitalID { get; set; }
    }
}
