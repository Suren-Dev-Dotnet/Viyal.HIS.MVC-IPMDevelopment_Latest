using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PicklistDeatils
    {
        public long PdtlSepID { get; set; }
        public long symPickID { get; set; }
        public long symptomId { get; set; }
        public string CreateDatetime { get; set; }
        public string CreateUser { get; set; }
        public string ModifieDatetime { get; set; }
        public string ModifiedUser { get; set; }
    }
}
