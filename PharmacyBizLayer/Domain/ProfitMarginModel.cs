using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class ProfitMarginModel
    {
        public int ClientID { get; set; } 
        public int WarehouseID { get; set; }
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
        public string? Drugname { get; set; }    
        public int Top { get; set; }
        public string? ClinicID { get; set; }
    }
}
