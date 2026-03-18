using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class WardMasterInfo
    {
        public int HIS_M_BEDWardid { get; set; }
        public string HIS_M_BEDWardName { get; set; }
        public bool HIS_M_ISWARDactive { get; set; }
        public string HIS_BED_CREATEDBY { get; set; }
        public string HIS_BED_CREATEDTTM { get; set; }
        public string HIS_BED_MODIFIEDBY { get; set; }
        public string HIS_BED_MODIFIEDTTM { get; set; }
        public long HospitalID { get; set; }
        public string Gender { get; set; }
        public long ClinicID { get; set; }
    }
}
