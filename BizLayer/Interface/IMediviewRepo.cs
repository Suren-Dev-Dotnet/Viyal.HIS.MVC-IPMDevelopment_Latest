using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BizLayer.Interface
{
    public interface IMediviewRepo
    {
        int CreateNewPatReg(MediviewPatientInfo patientInfo);
        int CreateNewStudy(MediViewStudyInfo mediViewStudy);
        int CreateNewSeries(MediViewSeriesInfo mediViewSeries);
        bool IsPatientExists(string PatientID);
        int GetPatinetSeqIDByID(string PatientID);
        DataTable GetReportsByPatientID(string PatientID);
    }
}
