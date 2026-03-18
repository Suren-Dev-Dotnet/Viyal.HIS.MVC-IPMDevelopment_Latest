using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PickListHeader
    {
        public long SymPSeqID { get; set; }
        public string PickListName { get; set; }
        public string CreateDatetime { get; set; }
        public string CreateUser { get; set; }
        public string ModifieDatetime { get; set; }
        public string ModifiedUser { get; set; }
        public long HospitalID { get; set; }
        public bool IsActive { get; set; }
    }
}
