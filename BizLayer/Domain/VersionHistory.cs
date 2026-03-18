using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class VersionHistory
    {
        public long SeqId { get; set; }
        public string Version_Id { get; set; }
        public string Version_Description { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
        public string IsActive { get; set; }
    }
}
