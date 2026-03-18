using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class PatientDeatils
    {
        public string PH_CSH_PATNAME { get; set; }
        public string PH_CSH_PATSEX { get; set; }
        public long PH_CSH_PHONE { get; set; }
        public string PH_CSH_Relation { get; set; }
        public string PH_REF_DOCTOR { get; set; }
        public string StoreName { get; set; }
        public string PH_CSH_PATTYPE { get; set; }
        public long PH_CSH_BILLNO { get; set; }
        public string PH_CSH_PATID { get; set; }
        public string Age { get; set; }
    }
}
