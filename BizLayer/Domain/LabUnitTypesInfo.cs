using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class LabUnitTypesInfo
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
