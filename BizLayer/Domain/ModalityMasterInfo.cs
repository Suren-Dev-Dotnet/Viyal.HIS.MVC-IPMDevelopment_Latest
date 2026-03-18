using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ModalityMasterInfo
    {
        public int SeqId { get; set; }
        public string Modality { get; set; }
        public long HospitalID { get; set; }
        public bool IsCommon { get; set; }
        public string ServiceName { get; set; }
        public bool IsOtherServiceCommon { get; set; }
    }
}
