using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ProfileMaster
    {
        public int ProfileID { get; set; }
        public string ProfileName { get; set; }
        public string SampleRunAt { get; set; }
        public decimal HospitalRate { get; set; }
        public decimal OPRate { get; set; }
        public bool IsActive { get; set; }
    }
}
