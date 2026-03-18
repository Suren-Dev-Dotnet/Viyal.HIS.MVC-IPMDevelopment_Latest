using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BizLayer.Domain;
using BizLayer.Utilities;
using Dapper;
using System.Data.SqlClient;
using System.Data.Common;
using System.Data;
using BizLayer.Interface;
using Microsoft.Extensions.Configuration;

namespace BizLayer.Utilities
{
    public class Errorlog : IErrorlog
    {
        public string Error { get; set; }
        private readonly IDBConnection _dBConnection;
        private readonly IConfiguration _configuration;
        public Errorlog(IDBConnection dBConnection,IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _configuration = configuration;
        }
        public string LogPath()
        {
            string constring = _configuration.GetConnectionString("LogDirectory");
            return constring;
        }

        public bool WriteErrorLogforPharmacy(string LogMessage)
        {
            bool Status = false;
            string LogDirectory = LogPath();
            DateTime CurrentDateTime = DateTime.Now;
            string CurrentDateTimeString = CurrentDateTime.ToString();
            CheckCreateLogDirectory(LogDirectory);
            string logLine = BuildLogLine(CurrentDateTime, LogMessage);
            LogDirectory = (LogDirectory + "PH_Log_" + LogFileName(DateTime.Now) + ".txt");

            lock (typeof(Errorlog))
            {
                StreamWriter oStreamWriter = null;
                try
                {
                    oStreamWriter = new StreamWriter(LogDirectory, true);
                    oStreamWriter.WriteLine(logLine);
                    Status = true;
                }
                catch
                {

                }
                finally
                {
                    if (oStreamWriter != null)
                    {
                        oStreamWriter.Close();
                    }
                }
            }
            return Status;
        }

        public bool WriteErrorLog(string LogMessage)
        {
            bool Status = false;
            string LogDirectory = LogPath();
            DateTime CurrentDateTime = DateTime.Now;
            string CurrentDateTimeString = CurrentDateTime.ToString();
            CheckCreateLogDirectory(LogDirectory);
            string logLine = BuildLogLine(CurrentDateTime, LogMessage);
            LogDirectory = (LogDirectory + "Log_" + LogFileName(DateTime.Now) + ".txt");

            lock (typeof(Errorlog))
            {
                StreamWriter oStreamWriter = null;
                try
                {
                    oStreamWriter = new StreamWriter(LogDirectory, true);
                    oStreamWriter.WriteLine(logLine);
                    Status = true;
                }
                catch
                {

                }
                finally
                {
                    if (oStreamWriter != null)
                    {
                        oStreamWriter.Close();
                    }
                }
            }
            return Status;
        }

      
        //public bool WriteErrorLogForPharmacy(string LogMessage)
        //{
        //    bool Status = false;
        //    string LogDirectory = LogPath();

        //    // Ensure the log directory exists
        //    CheckCreateLogDirectory(LogDirectory);

        //    // Build the log line
        //    string logLine = BuildLogLine(DateTime.Now, LogMessage);

        //    // Create the log file path
        //    string filePath = Path.Combine(LogDirectory, "Log_" + LogFileName(DateTime.Now) + ".txt");

        //    lock (typeof(Errorlog))
        //    {
        //        try
        //        {
        //            // Use StreamWriter within a using block for proper disposal
        //            using (StreamWriter oStreamWriter = new StreamWriter(filePath, true))
        //            {
        //                oStreamWriter.WriteLine(logLine);
        //                Status = true;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            // Log or handle the exception
        //            Console.WriteLine($"Error while writing log: {ex.Message}");
        //        }
        //    }     

        //    return Status;
        //}





        public bool CheckCreateLogDirectory(string LogPath)
        {
            bool loggingDirectoryExists = false;
            DirectoryInfo oDirectoryInfo = new DirectoryInfo(LogPath);
            if (oDirectoryInfo.Exists)
            {
                loggingDirectoryExists = true;
            }
            else
            {
                try
                {
                    Directory.CreateDirectory(LogPath);
                    loggingDirectoryExists = true;
                }
                catch
                {
                    // Logging failure
                }
            }
            return loggingDirectoryExists;
        }
        public string BuildLogLine(DateTime CurrentDateTime, string LogMessage)
        {
            StringBuilder loglineStringBuilder = new StringBuilder();
            loglineStringBuilder.Append(LogFileEntryDateTime(CurrentDateTime));
            loglineStringBuilder.Append(" \t");
            loglineStringBuilder.Append(LogMessage);
            return loglineStringBuilder.ToString();
        }
        public string LogFileEntryDateTime(DateTime CurrentDateTime)
        {
            return CurrentDateTime.ToString("dd-MM-yyyy HH:mm:ss");
        }
        public string LogFileName(DateTime CurrentDateTime)
        {
            return CurrentDateTime.ToString("dd_MM_yyyy");
        }
    }
}
