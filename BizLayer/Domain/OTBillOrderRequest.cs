using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class OTBillOrderRequest
    {
        public long SurgeonID { get; set; }
        public long HospitalID { get; set; }
        public string Rolename { get; set; }
        
        public string? Procedurename { get; set; }
        public string AdmissionID { get; set; }
        public string PatientID { get; set; }
        public decimal Amount { get; set; }

        public int OTReferenceID { get; set; }
        public string? professionName { get; set; }
        public int UserID { get; set; }

    }
}
