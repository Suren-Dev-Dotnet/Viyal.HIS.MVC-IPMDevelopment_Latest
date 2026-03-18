using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using BizLayer.Domain;

namespace BizLayer.Interface
{
    public interface ISettingRepo
    {
        DataTable GetAllReportConfig();
        DataTable GetCollectionReportConfig();
        bool UpdateConfigDetails(long ReportSeqid,string ReportName,bool IsActive);
        bool UpdateAllConfigDetails(long ReportSeqid, string ReportName, bool AllIsActive);
        bool UpdateCollectionConfigDetails(long ReportSeqid, string ReportName, bool AllIsActive);
        DataTable GetAllDiagnosisReportConfig();
        bool GetAllDiagnosisReportConfig(long reportSeqid, string reportName, bool isactive);
    }
}
