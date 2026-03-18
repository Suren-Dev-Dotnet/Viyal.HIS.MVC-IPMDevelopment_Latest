using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class UserTypeMaster
    {
        public long Type_Seqid { get; set; }
        public string Type_Name { get; set; }
        public DateTime? CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public bool? Isactive { get; set; }
    }
}
