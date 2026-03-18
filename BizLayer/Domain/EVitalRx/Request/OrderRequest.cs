using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain.EVitalRx.Request
{
    public class OrderRequest
    {
        public string Apikey { get; set; }
        public string Patient_id { get; set; }
        public string Order_id { get; set; }
        public string Order_date { get; set; }
        public string Items { get; set; }
        public string Patient_name { get; set; }
        public string Doctor_name { get; set; }
        public string Doctor_id { get;set; }
        public string Batch_with { get; set; }
        public string Delivery_type { get; set; }
        public string Remark { get; set; }
        public int Shipping { get; set; }
        public int Payment_status { get; set; }
        public string Order_number { get; set; }
        public string Start_date { get; set; }
        public string End_date { get; set; }
        public int Page_number { get; set; }
        public long Hospital_id { get; set; }
        public long Clinic_id { get; set; }
    }
}
