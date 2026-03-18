using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class Diseases
    {
        public long SeqID { get; set; }
        public string DiseasesName { get; set; }
        public string CreateDatetime { get; set; }
        public string ModifieDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public long HospitalID { get; set; }
        public bool IsActive { get; set; }
    }
}
