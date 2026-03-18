using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class RadiologyProcedureInfo
    {
        public int SeqID { get; set; }
        public string ProcedureName { get; set; }
        public long HospitalID { get; set; }
        public bool Iscommon { get; set; }
        public string ServiceName { get; set; }
        public bool IsOtherServiceCommon { get; set; }
    }
}
