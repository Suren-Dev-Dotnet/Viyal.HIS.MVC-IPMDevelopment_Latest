using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class DoctorAmtInfo
    {
        public string? PatientID { get; set; }
        public string? FirstName { get; set; }
        public string? PatOrderID { get; set; }
        public string? BillDate { get; set; }
        public decimal DoctorAmt { get; set; }
        public int OrderId { get; set; }
        public decimal BillAmount { get; set; }
        public string? DoctorName { get; set; }
    }
}
