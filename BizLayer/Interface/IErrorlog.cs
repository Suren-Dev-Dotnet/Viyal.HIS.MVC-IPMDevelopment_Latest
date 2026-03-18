using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Interface
{
    public interface IErrorlog
    {
        string LogPath();
        bool WriteErrorLog(string LogMessage);
        bool WriteErrorLogforPharmacy(string LogMessage);
        bool CheckCreateLogDirectory(string LogPath);
        string BuildLogLine(DateTime CurrentDateTime, string LogMessage);
        string LogFileEntryDateTime(DateTime CurrentDateTime);
        string LogFileName(DateTime CurrentDateTime);
    }
}
