using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class LicenceActivation
    {
        public int SNO { get; set; }
        public long HospitalID { get; set; }
        public long LicenceID { get; set; }
        public string OrganizationName { get; set; }
        public string UserName { get; set; }
        public long MobileNo { get; set; }
        public string Email { get; set; }
        public int ClinicCount { get; set; }
        public int UserCount { get; set; }
        public string UserRequirement { get; set; }
        public string PreferredTime { get; set; }
        public bool IsLicenceActivated { get; set; }
        public long Roleseqid { get; set; }
        public string Rolename { get; set; }
        public string CreatedDatetime { get; set; }
        public UserReqLicenceMapping[] userReqMappings { get; set; }
    }
}
