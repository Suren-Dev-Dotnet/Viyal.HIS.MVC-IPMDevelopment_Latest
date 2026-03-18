using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BizLayer.Domain
{
    public class HolidayMaster
    {
        public int S_No { get; set; }
        public int HolidayId { get; set; }
        public string HolidayName { get; set; }
        public string Content { get; set; }
        public string HolidayDate { get; set; }
        public string CreatedDateTime { get; set; }
        public string ModifiedDateTime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public bool IsActive { get; set; }
    }
}
