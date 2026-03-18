using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class HospitalMaster
    {
        public long HospitalID { get; set; }
        public string? Hospital_Uniqueno { get; set; }
        public string? HospitalName { get; set; }
        public string? HospitalMobileNo { get; set; }
        public string? HospitalLandlineNo { get; set; }
        public string? HospitalLandlineNo1 { get; set; }
        public string? HospitalAddress { get; set; }
        public string? HospitalAddress1 { get; set; }
        public string? HospitalAddress2 { get; set; }
        public string? City { get; set; }        
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? Pin { get; set; }
        public string? Prefix { get; set; }
        public long TimezoneSeqID { get; set; }
        public long PinCity_Stateid { get; set; }
        public long PinCity_Countryid { get; set; }
        public long PinState_Countryid { get; set; }
        public long PinClinicid { get; set; }
        public byte[]? HospitalLogo { get; set; }
        public byte[]? HospitalOtherLogo { get; set; }
        public string? CreatedDatetime { get; set; }
        public string? ModifiedDatetime { get; set; }
        public string? CreatedUser { get; set; }
        public string? ModifiedUser { get; set; }
        public bool? Isactive { get; set; }
        public long Cityid { get; set; }
        public long Stateid { get; set; }
        public long Countryid { get; set; }
        public virtual string? CityCode { get; set; }
        public virtual string? CountryCode { get; set; }
        public virtual int MobileDigits { get; set; }
        public virtual string? ClinicName { get; set; }
        public virtual long ClinicID { get; set; }
        public decimal GatewayPercentage { get; set; }
        public decimal GatewayAmount { get; set; }
        public string? HospitalLogoUrl { get; set; }
        public string? OtherLogoUrl { get; set; }
        public string? HospitalEmail { get; set; }
        public string? HospitalWebsite { get; set; }
        public byte[]? HospitalSeal { get; set; }
        public string? HospitalSealUrl { get; set; }
        public int NoOfBeds { get; set; }
        public int GraceTime { get; set; }
        public string ICMR { get; set; }
        public string OPOrderPrefix { get; set; }
        public long MaxOPOrderID { get; set; }
        public byte[] LastTimeStamp { get; set; }
        public long MaxDueVoucherID { get; set; }
        public string DueVoucherPrefix { get; set; }
        public long MaxRefundVoucherID { get; set; }
        public string RefundVoucherPrefix { get; set; }
        public string IPOrderPrefix { get; set; }
        public long MaxIPOrderID { get; set; }
        public string IPFinalBillPrefix { get; set; }
        public long MaxIPFinalBillID { get; set; }
        public bool IsPrescription { get; set; }
        public long MaxCompanyInvoiceID { get; set; }
        public string HospitalPanNo { get; set; }
        public string CompanyDisclaimer { get; set; }
        public bool IsLabReportHighLow { get; set; }
        public string LabAuthorized { get; set; }
        public string ClinicAddress { get; set; }
        public string ClinicAddress1 { get; set; }
        public string ClinicAddress2 { get; set; }
        public string ClinicMobileNo { get; set; }
        public string EmailAddress { get; set; }
        public string ClinicPin { get; set; }
        public string ClinicLandlineNo { get; set; }
        public string ClinicLandlineNo1 { get; set; }
        public string ClinicCity { get; set; }  // suren 
        public byte[]? CliniclLogo { get; set; }
        public byte[]? ClinicOtherLogo { get; set; }
        public string? ClinicLogoUrl { get; set; }
        public string? ClinicOtherLogoUrl { get; set; }
        public string Bankname { get; set; }
        public string AccountName { get; set; }
        public string AccountNumber { get; set; } 
        public string IFSC { get; set; }
        public string Swift { get; set; }
        public string UPI { get; set; }
        public string PanNumber { get; set; }
        public string StateName { get; set; }
        public long StateSeqID { get; set; }
        public int ClinicGraceTime { get; set; }
        public string HospitalWebsite1 { get; set; }
        //public byte[] CliniclLogo { get; set; }

        public bool IsBedCalc { get; set; }

        public bool IsAmenity { get; set; }
        public int NoOfOTRoom { get; set; }
    }
}
