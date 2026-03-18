using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ResultInfo
    {
        public bool isVerified { get; set; }
        public string? StoreName { get; set; } // ticket no 425

        public ResultEntryInfo[] ResultValues { get; set; }
        public bool IsUnauthenticate { get; set; }
    }
}
