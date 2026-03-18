using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class DoctorPayment
    {
        public long SNO { get; set; }
        public long DoctorSeqID { get; set; }
        public string Doctorname { get; set; }
        public string Registrationno { get; set; }
        public string BankAccountNumber { get; set; }
        public string IFSC_Code { get; set; }
        public string BankName { get; set; }
        public decimal AmountPendingtobepaid { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal LastPaymentAmt { get; set; }
        public string LastPaymentDate { get; set; }
        public string CreatedDatetime { get; set; }
        public bool IsActive { get; set; }
    }
}
