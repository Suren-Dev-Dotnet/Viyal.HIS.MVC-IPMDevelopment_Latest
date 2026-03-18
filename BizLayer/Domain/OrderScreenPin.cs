using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class OrderScreenPin
    {
        public long SeqID { get; set; }
        public long UserId { get; set; }
        public long ClinicId { get; set; }
        public int CityId { get; set; }
        public bool OrderScreen { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public bool IsActive { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }

        public string Type { get; set; }
    }
}
