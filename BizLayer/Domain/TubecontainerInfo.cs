using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class TubecontainerInfo
    {
        public int Lis_Tubeid { get; set; }
        public string  Lis_Tubename { get; set; }
        public bool Lis_Active { get; set; }
        public long Lis_HospitalID { get; set; }
        public bool Iscommon { get; set; }
    }
}
