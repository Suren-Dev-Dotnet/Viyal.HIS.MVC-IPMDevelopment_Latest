using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class OrderStatus
    {
        public long SeqID { get; set; }
        public string StatusName { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; }
    }
}
