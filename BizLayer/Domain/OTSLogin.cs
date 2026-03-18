using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class OTSLogin
    {
        public long? UserSeqid { get; set; }
       // public string? Userid { get; set; }
        public string? UserName { get; set; }
        public string? Uname { get; set; }
        public long? HospitalID { get; set; }
        public long? ClinicID { get; set; }
        public string? RoleName { get; set; }
        public long? OTSRoleID { get; set; }

    }
}
