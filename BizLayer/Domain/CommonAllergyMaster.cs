using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CommonAllergyMaster
    {
        public long AllergyId { get; set; }
        public string AllergyName { get; set; }
        public bool IsActive { get; set; }
    }
}
