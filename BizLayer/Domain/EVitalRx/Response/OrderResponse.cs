using BizLayer.Domain.EVitalRx.Request;
using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain.EVitalRx.Response
{
    public class OrderResponse
    {
        public string Order_id { get; set; }
        public string Order_number { get; set; }
        public string Id { get; set; }
        public string Created_date { get; set; }
        public string Patient_id { get; set; }
        public List<OrderMedicineDetailRequest> Items { get; set; }
        public List<OrderMedicineDetailRequest> Medicine_details { get; set; }
        public int Payment_status { get; set; }
        public string Doctor_id { get; set; }
        public string Remark { get; set; }
        public string Order_patient_name { get; set; }
    }
}
