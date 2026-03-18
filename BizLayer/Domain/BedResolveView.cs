using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class BedResolveView
    {
        public int AdmitID { get; set; }
        public List<BedResolveDetailView> bedResolveDetail { get; set; }
        public bool IsResolve { get; set; }
    }
    public class BedResolveDetailView
    {
        public int BedID { get; set; }
        public string Date { get; set; }
        public TimeSpan Bed_Out_Time { get; set; }
        public string Bill_Date { get; set; }
        public bool IsSelected { get; set; }
    }
}
