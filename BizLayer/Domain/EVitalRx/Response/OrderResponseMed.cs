using BizLayer.Domain.EVitalRx.Request;
using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain.EVitalRx.Response
{
    public class OrderResponseMed
    {
        //EVITAL MS
        public string Id { get; set; }
        public string Order_number { get; set; }
        public string Created_date { get; set; }
        public string Doctor_id { get; set; }
        public string Remark { get; set; }
        public string Order_patient_name { get; set; }
        public int Payment_status { get; set; }
        public string Patient_id { get; set; }
        public List<OrderMedicineDetails> Medicine_details { get; set; }
    }

    public class OrderMedicineDetails
    {
        public string Medicine_id { get; set; }
        public string Medicine_name { get; set; }
        public int Size { get; set; }
        public string Medicine_type { get; set; }
        public string Packing_size { get; set; }
        public double Gst_percentage { get; set; }
        public int Quantity { get; set; }
        public double Mrp { get; set; }
        public double Amount { get; set; }
        public double Price { get; set; }
        public string Manufacturer_name { get; set; }
        public string Order_details_id { get; set; }
        public double Discount_percentage { get; set; }
        public string Batch { get; set; }
        public double Discount { get; set; }
        public string Batch_id { get; set; }
        public string Expiry { get; set; }
        public double Gst { get; set; }
        public string Hsn_code { get; set; }
        public double Cess { get; set; }
        public double Cess_percentage { get; set; }
        public int Loose_quantity { get; set; }
    }
    //EVITAL MS
}
