using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
   public class PackageMaster
    {

        public int PackageID { get; set; }
        public string PackageName { get; set; }
        public string SampleRunAt { get; set; }
        public decimal HospitalRate { get; set; }
        public decimal OPRate { get; set; }
        public bool IsActive { get; set; }
    }
}
