using BizLayer.Domain;
using PharmacyBizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PharmacyBizLayer.Interface
{
    public interface ISupplierMasterRepo
    {
        long CreateSupplierMaster(SupplierMaster supplierMaster, long Hospitalid);
        long UpdateSupplierMaster(SupplierMaster supplierMaster, long Hospitalid);
        List<SupplierMaster> GetSupplierDetails(long HospitalId);
        List<SupplierMaster> GetSupplierDetailsBySeqId(long SupplierId);
        List<CountryMaster> GetCountryByName( string Country);
        List<StateMaster> GetStateByName(string State);
        List<CityMaster> GetCityByName(string CityId);
        List<SupplierMaster> GetSupplierContactDetails(long SupplierId);
        List<SupplierMaster> GetSupplierContactDetailsById(long PH_ContactDetailId);
        long CreateContactDetails(SupplierMaster supplierMaster); 
        long UpdateContactDetails(SupplierMaster supplierMaster);
        int DeletSupplierDetail(long PH_SupplierID);
        int DeletContactDetail(long PH_ContactDetailId);
        List<SupplierMaster> SearchSupplierBySupplierName(string Search,long HospitalId);
        #region Habib
        List<SupplierMaster> IsSupplierExists(string SupplierName, string CityName, string GstNo,string Address1,string Address2,long SupplierId);
        #endregion
        int CheckSupplierMasterOTPExists(SupplierOtpInfo supplierOtpInfo);
        long GenerateOtpforSupplierMaster(SupplierOtpInfo supplierOtpInfo);
        long ValidateSupplierOTP(SupplierOtpInfo supplierOtpInfo);
    }
}
