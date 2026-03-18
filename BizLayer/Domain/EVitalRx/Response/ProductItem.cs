using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain.EVitalRx.Response
{
    public class ProductItem
    {
        public string Medicine_id { get; set; }
        public string Medicine_name { get; set; }
        public string Medicine_type { get; set; }
        public string Dosage_type { get; set; }
        public int Loose_quantity { get; set; }
        public int Strip_quantity { get; set; }
        public int Gst_percentage { get; set; }
        public string Manufacturer_name { get; set; }
        public string pack_size { get; set; }
    }

    public class ProductResponse
    {
        public List<ProductItem> Result { get; set; }
    }
}
