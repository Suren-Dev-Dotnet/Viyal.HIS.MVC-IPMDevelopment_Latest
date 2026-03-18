using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CorporateMaster
    {
        public long CorporateId { get; set; }
        public string CorporateName { get; set; }
        public string CorporateAddress { get; set; }
        public string CorporateAddress2 { get; set; }
        public string CorporatePinCode { get; set; }
        public string CorporateArea { get; set; }
        public int CorporateCityId { get; set; }
        public int CorporateStateId { get; set; }
        public int CorporateCountryId { get; set; }
        public string CorporateEmailId { get; set; }
        public long CorporateMobileNo { get; set; }
        public string CorporateFax { get; set; }
        public string CorporatePhone { get; set; }
        public string CorporatePanNo { get; set; }
        public string CorporateGST { get; set; }
        public string? CorporatePercentage { get; set; }
        public long CorporateType { get; set; }
        public bool IsBillCredit { get; set; }
        public int CreatedBy { get; set; }
        public string? CreatedDatetime { get; set; }
        public int ModifiedBy { get; set; }
        public string? ModifiedDatetime { get; set; }
        public bool IsActive { get; set; }
        public long  HospitalID { get; set; }
        public string? CityName { get; set; }
        public string? StateName { get; set; }
        public string? CountryName { get; set; }
        
    }
}
