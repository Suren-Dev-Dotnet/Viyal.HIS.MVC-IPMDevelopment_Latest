using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IpOrderUpdateView
    {
        public int TransID { get; set; }
        public string PatientID { get; set; }
        public decimal OrderQty { get; set; }
        public decimal OrderPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetAmont { get; set; }
        public int OrderID { get; set; }
        public int AdmitID { get; set; }
        public int TestID { get; set; }
        public int DoctorID { get; set; }
        public bool IsDoctorOnly { get; set; }
        public string UserSeqid { get; set; }

    }
}
