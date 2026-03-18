using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class FunPickListHeader
    {
        public long SeqID { get; set; }
        public string PickListName { get; set; }
        public DateTime CreateDatetime { get; set; }
        public string CreateUser { get; set; }
        public long HospitalID { get; set; }
    }
}
