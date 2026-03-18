using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class IntentDetails
    {
        public long SeqId { get; set; }
        public string PH_IntentName { get; set; }
        public string PH_IntentAddress1 { get; set; }
        public string PH_IntentAddress2 { get; set; }
        public string PH_IntentCity { get; set; }
        public long PH_IntentCityId { get; set; }
        public string PH_IntentState { get; set; }
        public long PH_IntentStateId { get; set; }
        public string PH_IntentCountry { get; set; }
        public long PH_IntentCountryId { get; set; }
        public string PH_IntentEmail { get; set; }
        public long PH_IntentTel { get; set; }
        public long PH_Mobile { get; set; }
        public string CreatedDateTime { get; set; }
        public string ModifiedDatetime { get; set; }
        public bool IsActive { get; set; }
    }
}
