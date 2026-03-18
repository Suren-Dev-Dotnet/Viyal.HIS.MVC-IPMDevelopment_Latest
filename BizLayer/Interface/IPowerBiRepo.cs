using BizLayer.Domain;
using System.Collections.Generic;
using System;

namespace BizLayer.Interface
{
    public interface IPowerBiRepo
    {
        List<PowerBiConfigDetails> GetReportId(string WorkspaceID, string ReportName);
        long InsertPowerBiConfigDetails(PowerBiConfigDetails pbiConfigDtls);
        List<PowerBiConfigDetails> CheckReportIdExist(string WorkspaceName, string ReportName);
        long InsertPowerBiReportServerDetails(PowerBiReportServerDetails pbiReportServerDetails);
        List<PowerBiReportServerDetails> GetPowerBiReportServerDetails(string ReportName);
    }
}