using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class GroupTypeMaster
    {
        public int GroupTypeId { get; set; }
        public string GroupTypeName { get; set; }
        public bool IsActive { get; set; }
        public string CreatedDatetime { get; set; }
    }
}
