using System;
using System.Collections.Generic;

namespace Viyal.HIS.DataAccess.Entities
{
    public partial class HospitalIprange
    {
        public int Id { get; set; }
        public int HospitalId { get; set; }
        public string RuleName { get; set; } = null!;
        public byte[] StartIp { get; set; } = null!;
        public byte[] EndIp { get; set; } = null!;
    }
}
