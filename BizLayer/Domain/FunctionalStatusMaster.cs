using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class FunctionalStatusMaster
    {
        public long SeqID { get; set; }
        public string FunctionalStatus { get; set; }
        public long HospitalID { get; set; }
        public string CreateDatetime { get; set; }
        public string ModifieDatetime { get; set; }
        public string CreateUser { get; set; }
        public string ModifieUser { get; set; }
    }
}
