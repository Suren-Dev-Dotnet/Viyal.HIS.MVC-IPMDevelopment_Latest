using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CalculatedParamater
    {
        public int SeqId { get; set; }
        public int Test_id { get; set; }
        public string Formula { get; set; }
        public int ProfileID { get; set; }
        public string LIS_LocationsID { get; set; }
        public int CreatedUser { get; set; }
        public int ModifiedUser { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public bool IsActive { get; set; }
        public long HospitalId { get; set; }
        public string TestName { get; set; }
    }
}
