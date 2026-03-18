using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Emr_web.Models
{
    public class RoleFeaturesMappingView
    {
        public long SeqId { get; set; }
        public long FeatureId { get; set; }
        public long RoleId { get; set; }
        public bool IsActive { get; set; }
    }
}
