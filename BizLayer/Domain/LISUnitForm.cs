using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class LISUnitForm
    {
        public int LIS_UID { get; set; }
        public string LIS_UNITS { get; set; }
        public string LIS_CREATEDDTM { get; set; }
        public long LIS_CREATEDBY { get; set; }
        public string LIS_MODIFIEDDTTM { get; set; }
        public long LIS_MODIFIEDBY { get; set; }
        public bool LIS_IsActive { get; set; }
        public long LIS_HospitalID { get; set; }
        public bool ISCommon { get; set; }
    }
}
