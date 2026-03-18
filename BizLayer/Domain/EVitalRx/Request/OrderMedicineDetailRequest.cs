using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain.EVitalRx.Request
{
    public class OrderMedicineDetailRequest
    {
        public string medicine_id { get; set; }
        public string medicine_name { get; set; }
        public int size { get; set; }
        public string medicine_type { get; set; }
        public string packing_size { get; set; }
        public int gst_percentage { get; set; }
        public int quantity { get; set; }
        public int mrp { get; set; }
        public int amount { get; set; }
        public int price { get; set; }
        public string manufacturer_name { get; set; }
        public string order_details_id { get; set; }
        public int discount_percentage { get; set; }
        public string batch { get; set; }
        public int discount { get; set; }
        public string batch_id { get; set; }
        public string expiry { get; set; }
        public int gst { get; set; }
        public string hsn_code { get; set; }
        public int cess { get; set; }
        public int cess_percentage { get; set; }
        public int loose_quantity { get; set; }
    }
}