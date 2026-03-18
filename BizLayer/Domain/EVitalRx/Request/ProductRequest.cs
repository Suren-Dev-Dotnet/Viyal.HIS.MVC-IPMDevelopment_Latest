using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain.EVitalRx.Request
{
    public class ProductRequest
    {
        public string Apikey { get; set; }
        public string Searchstring { get; set; }
        public long Hospital_id { get; set; }
        public long Clinic_id { get; set; }
        public string Patient_id { get; set; }
        
    }
}
