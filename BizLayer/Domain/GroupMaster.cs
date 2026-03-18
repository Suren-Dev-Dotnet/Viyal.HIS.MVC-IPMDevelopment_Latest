using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class GroupMaster
    {
        public long? GroupId { get; set; }
        public int? GroupTypeId { get; set; }
        public string? GroupName { get; set; }
        public string? GroupAddress1 { get; set; }
        public string? GroupAddress2 { get; set; }
        public string? GroupArea { get; set; }
        public int? GroupCityId { get; set; }
        public string? GroupPincode { get; set; }
        public int? GroupStateId { get; set; }
        public int? GroupCountryId { get; set; }
        public string? GroupEmailId { get; set; }
        public long? GroupMobileNo { get; set; }
        public string? GroupFax { get; set; }
        public string? GroupPhone { get; set; }
        public string? GroupPanNo { get; set; }
        public string? GroupTanNo { get; set; }
        public string? GroupGST { get; set; }
        public string? GroupContactPerson { get; set; }
        public string? GroupAuthPerson { get; set; }
        public string? GroupAuthReference { get; set; }
        public string? GroupAuthDate { get; set; }
        public bool GroupAllowOP { get; set; }
        public bool GroupAllowIP { get; set; }
        public bool GroupAllowPharmacy { get; set; }
        public decimal? GroupCreditLimit { get; set; }
        public string? GroupEffectFrom { get; set; }
        public string? GroupEffectUntil { get; set; }
        public int? LimitExpiry { get; set; }
        public int? LimitClosed { get; set; }
        public string? GroupNotes { get; set; }
        public long ClinicID { get; set; }
        public long HospitalID { get; set; }
        public int CreatedBy { get; set; }
        public string? CreatedDatetime { get; set; }
        public int ModifiedBy { get; set; }
        public string? ModifiedDatetime { get; set; }
        public bool IsActive { get; set; }

        public string? GroupTypeName { get; set; }
        public string? CityName { get; set; }
        public string? StateName { get; set; }
        public string? CountryName { get; set; }
        public int BillCount { get; set; }
        public decimal BillValue { get; set; }
        public decimal? GroupReversedCreditLimit { get; set; }
    }
}
