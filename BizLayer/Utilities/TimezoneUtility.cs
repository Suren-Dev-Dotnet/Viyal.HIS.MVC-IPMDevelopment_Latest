using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Utilities
{
    public class TimezoneUtility
    {
        public string Gettimezone(string timezone)
        {
            string userDateTimeString = "";
            try
            {
                //string timezone = "India Standard Time";
                DateTime serverDateTime = DateTime.Now;
                DateTime dbDateTime = serverDateTime.ToUniversalTime();

                //get date time offset for UTC date stored in the database
                DateTimeOffset dbDateTimeOffset = new
                                DateTimeOffset(dbDateTime, TimeSpan.Zero);

                //get user's time zone from profile stored in the database
                TimeZoneInfo userTimeZone =
                             TimeZoneInfo.FindSystemTimeZoneById(timezone);

                //convert  db offset to user offset
                DateTimeOffset userDateTimeOffset =
                           TimeZoneInfo.ConvertTime
                          (dbDateTimeOffset, userTimeZone);

                //format user offset for display purpose
                string dbDateTimeString =
                                dbDateTimeOffset.ToString
                                ("dd MMM yyyy - HH:mm:ss (zzz)");
                userDateTimeString =
                                userDateTimeOffset.ToString
                                ("yyyy-MM-dd HH:mm:ss");
            }
            catch (Exception ex)
            {
                
            }
            return userDateTimeString;
        }
        public string GetDateBytimezone(string timezone)
        {
            string userDateTimeString = "";
            try
            {
                //string timezone = "India Standard Time";
                DateTime serverDateTime = DateTime.Now;
                DateTime dbDateTime = serverDateTime.ToUniversalTime();

                //get date time offset for UTC date stored in the database
                DateTimeOffset dbDateTimeOffset = new
                                DateTimeOffset(dbDateTime, TimeSpan.Zero);

                //get user's time zone from profile stored in the database
                TimeZoneInfo userTimeZone =
                             TimeZoneInfo.FindSystemTimeZoneById(timezone);

                //convert  db offset to user offset
                DateTimeOffset userDateTimeOffset =
                           TimeZoneInfo.ConvertTime
                          (dbDateTimeOffset, userTimeZone);
                
                userDateTimeString =
                                userDateTimeOffset.ToString
                                ("yyyy-MM-dd");
            }
            catch (Exception ex)
            {

            }
            return userDateTimeString;
        }
        public string GetDateBytimezonetwodays(string timezone)
        {
            string userDateTimeString = "";
            try
            {
                //string timezone = "India Standard Time";
                DateTime serverDateTime = DateTime.Now.AddDays(-1);
                DateTime dbDateTime = serverDateTime.ToUniversalTime();

                //get date time offset for UTC date stored in the database
                DateTimeOffset dbDateTimeOffset = new
                                DateTimeOffset(dbDateTime, TimeSpan.Zero);

                //get user's time zone from profile stored in the database
                TimeZoneInfo userTimeZone =
                             TimeZoneInfo.FindSystemTimeZoneById(timezone);

                //convert  db offset to user offset
                DateTimeOffset userDateTimeOffset =
                           TimeZoneInfo.ConvertTime
                          (dbDateTimeOffset, userTimeZone);

                userDateTimeString =
                                userDateTimeOffset.ToString
                                ("yyyy-MM-dd");
            }
            catch (Exception ex)
            {

            }
            return userDateTimeString;
        }
        public string GetDateBytimezonesevendays(string timezone)
        {
            string userDateTimeString = "";
            try
            {
                //string timezone = "India Standard Time";
                DateTime serverDateTime = DateTime.Now.AddDays(-7);
                DateTime dbDateTime = serverDateTime.ToUniversalTime();

                //get date time offset for UTC date stored in the database
                DateTimeOffset dbDateTimeOffset = new
                                DateTimeOffset(dbDateTime, TimeSpan.Zero);

                //get user's time zone from profile stored in the database
                TimeZoneInfo userTimeZone =
                             TimeZoneInfo.FindSystemTimeZoneById(timezone);

                //convert  db offset to user offset
                DateTimeOffset userDateTimeOffset =
                           TimeZoneInfo.ConvertTime
                          (dbDateTimeOffset, userTimeZone);

                userDateTimeString =
                                userDateTimeOffset.ToString
                                ("yyyy-MM-dd");
            }
            catch (Exception ex)
            {

            }
            return userDateTimeString;
        }

        public string GettimeBytimezone(string timezone)
        {
            string userDateTimeString = "";
            try
            {
                //string timezone = "India Standard Time";
                DateTime serverDateTime = DateTime.Now;
                DateTime dbDateTime = serverDateTime.ToUniversalTime();

                //get date time offset for UTC date stored in the database
                DateTimeOffset dbDateTimeOffset = new
                                DateTimeOffset(dbDateTime, TimeSpan.Zero);

                //get user's time zone from profile stored in the database
                TimeZoneInfo userTimeZone =
                             TimeZoneInfo.FindSystemTimeZoneById(timezone);

                //convert  db offset to user offset
                DateTimeOffset userDateTimeOffset =
                           TimeZoneInfo.ConvertTime
                          (dbDateTimeOffset, userTimeZone);

                userDateTimeString =userDateTimeOffset.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {

            }
            return userDateTimeString;
        }

        //var tzs = TimeZoneInfo.GetSystemTimeZones();
        //TimezoneList = tzs.Select(tz => new SelectListItem()
        //{
        //    Text = tz.DisplayName,
        //    Value = tz.Id
        //}).ToArray();

        //if (TimezoneList.Length > 0)
        //{
        //    for (int i = 0; i < TimezoneList.Length; i++)
        //    {
        //        TimezoneMaster timezoneMaster = new TimezoneMaster();
        //        timezoneMaster.TimezoneID = TimezoneList[i].Value;
        //        timezoneMaster.TimezoneName = TimezoneList[i].Text;
        //        int timezoneResult = _loginrepo.InsertNewTimezone(timezoneMaster);
        //    }
        //}
    }
}
