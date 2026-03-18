using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPMedStatementView
    {
        //EVITAL
        public int SNO { get; set; }
        public string? medicine_name { get; set; }
        public string? batch { get; set; }
        public double mrp { get; set; }
        public int loose_quantity { get; set; }
        public string? packing_size { get; set; }
        public double discount { get; set; }
        public double Subamount { get; set; }
        public string? PharmacyType { get; set; }
        //EVITAL

    }
}
