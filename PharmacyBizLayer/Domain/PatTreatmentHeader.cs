using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class PatTreatmentHeader
    {
        public long SeqID { get; set; }
        public string PatientID { get; set; }
        public string CreateDate { get; set; }
        public string DoctorName { get; set; }
    }
}
