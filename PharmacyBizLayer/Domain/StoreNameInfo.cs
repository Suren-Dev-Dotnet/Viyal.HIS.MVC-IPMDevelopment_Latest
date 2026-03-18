using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class StoreNameInfo
    {
        public int HIS_PH_STOREMASTER { get; set; }
        public string? HIS_PH_STORENAME { get; set; }
        public string? HIS_PH_STORELOCATION { get; set; }
        public string? HIS_PH_STORESTARTDATE { get; set; }
        public bool HIS_PH_SUBSTORE { get; set; }
        public int HIS_PH_LINKEDMAINSTORE { get; set; }
        public string? HIS_PH_STORETYPE_DEFAULT { get; set; }
        public bool HIS_PH_ISBIILING { get; set; }
        public bool HIS_PH_ISGENERAL { get; set; }
        public long HospitalID { get; set; }
        public string? HIS_PH_Address { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? AliasName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? MobileNo { get; set; }
        public string? ARNNo { get; set; }
        public string? DLNo { get; set; }
        public string? Gst { get; set; }
        public string? CityName { get; set; }
        public long CityID { get; set; }
        public long StateID { get; set; }
        public string? StateName { get; set; }
        public long CountryID { get; set; }
        public string? CountryName { get; set; }

        public bool? IsReagent { get; set; }
        public string? MappingType { get;set; }

    }
}
