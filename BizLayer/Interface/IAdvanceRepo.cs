using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Interface
{
    public interface IAdvanceRepo
    {
        int CreateNewOPIPAdvanceEntry(AdvanceInfo advanceInfo);
        long GetTotalAdvanceCollected(string PatientID, int AdmitID,long HospitalID);
        List<AdvanceInfo> GetPrintAdavnceDetailsByAdvanceId(long AdvanceId, long HospitalID);
    }
}
