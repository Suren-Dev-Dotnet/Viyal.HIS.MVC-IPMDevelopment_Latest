using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class OTUserRolefeature
    {
       
        public long? RoleId { get; set; }
        public long? FeatureId { get; set; }
        public string? Rolename { get; set; }

        public string? FeatureName { get; set; }
        public string? FeatureGroupName { get; set; }
        public long? HospitalID { get; set; }
        public long? ClinicID { get; set; }

        public string? Uname { get; set; }
        public string? UserName { get; set; }
        public string? OTSrolename { get; set; }

        public string? HospitalName { get; set; }

        public string? ClinicName { get; set; }

        public long UserSeqid { get; set; }


        public long DoctorID { get; set; }

        public int NoOfOTRoom { get; set; }

    }
}
