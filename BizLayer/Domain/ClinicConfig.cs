using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ClinicConfig
    {
        public long SeqId { get; set; }
        public string Prefix { get; set; }
        public long MaxCount { get; set; }
        public string ContentType { get; set; }
        public int ClinicID { get; set; }
        public int HospitalID { get; set; }
        public byte[] LastTimeStamp { get; set; }
        public string CreatedDate { get; set; }
        public string ModifiedDate { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
       
    }
}
