using System;
using System.Collections.Generic;
using System.Text;
using BizLayer.Domain;

namespace BizLayer.Interface
{
    public interface IIPOrderCancelRepo
    {
        List<IPOrderCancel> GetIPPatientDetailsByHospitalId(long HospitalId, long ClinicID, string Fromdate, string Todate);
        List<IPOrderCancel> GetIPOrderDetails(long HospitalId , long OrderId);
        int IPOrderCancel(IPOrderCancel iPOrderCancel);
       int UpdateIPCancelledTestsInNumericResult(IPOrderCancel iPOrderCancel,long HospitalID);
        int UpdateLandingScreenForIPCancelledTests(IPOrderCancel iPOrderCancel, long HospitalID);
        List<IPOrderCancel> GetIPPatientDetailsBySearch(long HospitalID, string Search, long ClinicID, string Fromdate, string Todate);
    }
}
