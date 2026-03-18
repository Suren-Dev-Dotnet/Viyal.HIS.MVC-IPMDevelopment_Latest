using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
   public class CompanyTransactionDetails
    {
        public long BillNO { get; set; }
        public long ReceiveClaimAmt { get; set; }
        public string ClaimType { get; set; }
        public string ClaimTransType { get; set; }
        public string CreateDt { get; set; }
        public long CREATEDBY { get; set; }
        public long HospitalId { get; set; }
       
    }
}
