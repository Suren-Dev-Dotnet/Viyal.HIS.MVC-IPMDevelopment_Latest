using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class ClientDeatilsInfo
    {
        public long SeqID { get; set; }
        public string ClientName { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string MobileNo { get; set; }
        public long HospitalId { get; set; }
        public string Gst { get; set; }
        public string ARNNo { get; set; }
        public bool IsActive { get; set; }
        public string CityName { get; set; }
        public string StateName { get; set; }
        public string CountryName { get; set; }
        public bool BillHeader { get; set; }
        public bool BillRoundOff { get; set; }
        public int NoOfDrug { get; set; }
        public string DLNo { get; set; }
    }
}
