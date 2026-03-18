using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ClinicMaster
    {
        public long ClinicID { get; set; }
        public long HospitalID { get; set; }
        public string ClinicIdentifier { get; set; }
        public string ClinicName { get; set; }
        public string ClinicMobileNo { get; set; }
        public string ClinicLandlineNo { get; set; }
        public string ClinicLandlineNo1 { get; set; }
        public string ClinicAddress { get; set; }
        public string ClinicAddress1 { get; set; }
        public string ClinicAddress2 { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Pin { get; set; }
        public string Prefix { get; set; }
        public byte[] CliniclLogo { get; set; }
        public byte[] OtherLogo { get; set; }
        public byte[] CliniclSeal { get; set; }
        public bool TeleConsultation { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public bool Isactive { get; set; }
        public string HospitalName { get; set; }
        public long SNO { get; set; }
        public long Cityid { get; set; }
        public long Countryid { get; set; }
        public string Icmr { get; set; }
        public string EmailAddress { get; set; }
        public string EmailPassword { get; set; }
        public int WhatsApp_UserId { get; set; }
        public string WhatsApp_Pwd { get; set; }
        public int WhatsApp_MsgCount { get; set; }
        public string EVitalRxAPIKey { get; set; }
        public string OPPrefix { get; set; }
        public string IPPrefix { get; set; }
        public string State { get; set; }
        public string Bankname { get; set; }
        public string AccountName { get; set; }
        public string AccountNumber { get; set; }
        public string IFSC { get; set; }
        public string Swift { get; set; }
        public string UPI { get; set; }
        public string PanNumber { get; set; }
        public long TimezoneSeqID { get; set; }
        public int ClinicGraceTime { get; set; }
        public string HospitalWebsite1 { get; set; }
        public long StateSeqID { get; set; }
        public string StateName { get; set; }
        public string ClientName { get; set; }
        public string ClinicEmailAddress { get; set; }
        public int NoOfBeds { get; set; }
        public string? Type { get;set; }
        public bool IsBedCalc { get; set; }
        public string PrimaryEmailAddress { get; set; }
        public string SecondaryEmailAddress { get; set; }

        public bool IsAmenity { get; set; }
    }
}
