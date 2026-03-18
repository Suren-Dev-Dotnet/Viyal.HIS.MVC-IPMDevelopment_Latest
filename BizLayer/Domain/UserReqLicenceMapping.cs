using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class UserReqLicenceMapping
    {
        public long SeqID { get; set; }
        public long LicenceID { get; set; }
        public long UserRequirementID { get; set; }
        public string RequirementName { get; set; }
        public bool IsActive { get; set; }
    }
}
