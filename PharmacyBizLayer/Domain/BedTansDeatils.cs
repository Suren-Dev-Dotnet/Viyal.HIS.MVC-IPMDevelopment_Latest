using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class BedTansDeatils
    {
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public int Daycount { get; set; }
        public decimal HIS_M_Category_Rate { get; set; }
        public decimal HIS_M_NursCharge_Rate { get; set; }
        public int HIS_M_BEDID { get; set; }
        public string HIS_M_BEDCONCATALL { get; set; }
    }
}
