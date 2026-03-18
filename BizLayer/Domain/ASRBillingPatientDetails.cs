using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class ASRBillingPatientDetails
    {

        
        public long HospitalID { get; set; }
        public long ClinicID { get; set; }     
        public string TestName { get; set; }
        public string PatientID { get; set; }
        public decimal? Amount { get; set; }
        public int? OTReferenceID { get; set; }
        public int UserID { get; set; }
        public long? DoctorID { get; set; }
        public string? DoctorName { get; set; }
        public string VisitID { get; set; }
        public decimal? CashReceivedAmt { get; set; }
        public decimal? CreditCardAmt { get; set; }
        public decimal? DebitCardAmt { get; set; }
        public decimal? ThroughBankAmt { get; set; }
        public decimal? ChequeAmt { get; set; }
        public int? CreditCardNumber { get; set; }
        public int? DebitCardNumber { get; set; }
        public bool? IsCompanyBill { get; set; }
        public long? GroupId { get; set; }
        public decimal? Currentpendingamount { get; set; }
        public decimal? PENDINGTOPAY { get; set; }
        public decimal? RECIEVEDAMT { get; set; }
        public decimal? Ord_Grandtotal { get; set; }
        public decimal? Ord_nettotal { get; set; }


        public string? CancelReason { get; set; }
    }
}
