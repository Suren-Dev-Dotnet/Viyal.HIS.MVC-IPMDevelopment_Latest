using System;
using System.Collections.Generic;
using System.Text;
using PharmacyBizLayer.Domain;

namespace PharmacyBizLayer.Interface
{
    public interface IIPStatmentRepo
    {
        List<IPStamentHeder> GetIPStamentHeaderByAdmintID(string PatinetID, int AdmintID);
        List<IPStamentTestInfo> GetServiceWiseTestAmount(string ServiceName, int AdmintID);
        List<AdvanceHeader> GetAdvanceByAdmitID(int AdmintID);
        List<BedHeaderInfo> GetBedDeatilsByPatAdmitID(int AdmintID);
        List<BedTansDeatils> GetBedTransDeatilsByAdmitID(int AdmintID);
        List<IPStatmentPatient> GetIpStatmentPatient();
        #region Habib
        List<IPStatmentPatient> GetIpPatientDetails(int AdmitID,string PatientID);
        #endregion
    }
}
