using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class UserRequirement
    {
        public int SeqID { get; set; }
        public string RequirementName { get; set; }
        public bool IsActive { get; set; }
    }
}
