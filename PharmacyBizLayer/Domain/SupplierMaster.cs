using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class SupplierMaster
    {
        public long PH_SupplierID { get;  set; }
        public string? PH_SupplierName { get;  set; }
        public string? PH_Supplier_Address1 { get;  set; }
        public string? PH_Supplier_Address2 { get;  set; }
        public long PH_Supplier_CityId { get;  set; }
        public string? CityName { get;  set; }
        public long PH_Supplier_StateId { get;  set; }
        public string? PH_Supplier_State { get;  set; }
        public string? CountryName { get;  set; }
        public long PH_Supplier_CountryId { get;  set; }
        public string? PH_Supplier_Office_Contact1 { get;  set; }
        public string? PH_Supplier_Office_Contact2 { get;  set; }
        public string? PH_Supplier_EmailId { get;  set; }
        public string? PH_Supplier_GSTRegNo { get;  set; }
        public string? PH_Supplier_Url { get;  set; }
        public string? PH_SupplierContact_Person { get;  set; }
        public string? PH_SupplierContact_Designation { get;  set; }
        public string? PH_SupplierContact_Person_Phone { get;  set; }
        public string? PH_SupplierContact_Person_Phone2 { get;  set; }
        public string? PH_SupplierContact_Person_EmailId { get;  set; }
        public string? StateName { get;  set; }
        public bool PH_Supplier_Isactive { get;  set; }
        public long PH_ContactDetailId { get;  set; }
        public int OTP {  get; set; }
        public string? Type { get; set; }
        public string? ButtonType { get; set; }
        //public List<UpdatedFieldDtls>? UpdatedFieldsArray { get; set; }

        //public class UpdatedFieldDtls
        //{
        //    public string? SupplierId { get; set; }
        //    public string? SupplierName { get; set; }
        //public string? Address1 { get; set; }
        //public string? Address2 { get; set; }
        //public string? State {  get; set; }
        //public string? TelephoneNo1 { get; set; }
        //public string? TelephoneNo2 { get; set; }
        //public string? EmailId { get; set; }
        //public string? GSTRegNo { get; set; }
        //public string? Url { get; set; }
        //public string? Country { get; set; }
        //public string? City { get; set; }
        //}
    }
}
