using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class BedResolve
    {
        public int HIS_IP_BEDID1 { get; set; }
        public int HIS_IP_BEDID2 { get; set; }
        public string HIS_IP_BED_INDATE { get; set; }
        public string HIS_IP_BED_OUTDATE { get; set; }
        public string Bed1 { get; set; }
        public string Bed2 { get; set; }
        public decimal BedRate1 { get; set; }
        public decimal BedRate2 { get; set; }
        public string Trans_OutTime { get; set; }
        public string Bill_Date { get; set; }
    }
}
