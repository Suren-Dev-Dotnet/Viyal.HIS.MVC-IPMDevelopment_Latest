using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class SpecimenInfo
    {
        public int Lis_Sampleid { get; set; }
        public string Lis_Samplename { get; set; }
        public bool Lis_Active { get; set; }
        public long Lis_HospitalID { get; set; }
        public bool Iscommon { get; set; }
    }
}
