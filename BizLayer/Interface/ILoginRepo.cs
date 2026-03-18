using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BizLayer.Interface
{
    public interface ILoginRepo
    {
        bool InsertNewUser(Login login);
        bool GetLogin(string Userid, string Password);
        List<Login> GetUserDetails(string Userid,string CurrentDatetime);
        DataSet GetUserDetailsByUserid(long Roleid, long Userid);
        bool UpdateUser(Login login);
        bool UpdatePassword(string OldPassword,string Password);
        int GetUserCount(long Licenceid);
        int GetUserByHospital(long Hospitalid);
        bool IsUserNameExists(string UserName);
        bool UpdateActivationKey(string UserName,string rdnvalue);
        bool UpdateTempPassword(string Userid, string Password, string TempPassword);
        bool UpdateLoginPassword(string OldPassword, string Password,long Userseqid);
        long CheckUserExist(long UserSeqid,string Password);
        long GetTrialPeriod();
        List<Login> GetUserDetailsByID(long UserSeqid, string CurrentDatetime);
        int InsertNewSpeciality(SpecialityMaster specialityMaster);
        int InsertNewTimezone(TimezoneMaster timezoneMaster);
        #region Raffi
        bool CheckMobileNoExist(long Mobileno);
        string Get_Message();
        string Get_Api();
        List<Config> Get_SMSConfig();
        bool UpdateOTP(long Mobileno, int OTP);
        string GetOTP(long Mobileno);
        bool CreateNewSMSUser(SMSUsers sMSUsers);
        int InsertNewLogin(Login login);
        string GetTerms();
        string GetPrivacyPolicy();
        bool InsertNewTerms(TermsConditions termsConditions);
        long GetDoctorID(string Emailid, long HospitalID);
        string MobileUserExist(string Email,long Mobileno);
        bool InsertNewNotification(NotificationList notificationList);

        #endregion
        #region Habib
        List<MessageMaster> GetMessageInfo(string Identifier);
        string SendPushNotification(string Heading, string Content, long Mobileno);
        bool IsUserIdExistsInHospital(string UserID, long HospitalID);
        //Suspend User - 21/10/2021
        bool SuspendUser(Login login);
        int GetExtraUsersCount(long Licenceid);
        bool InActiveUser(Login login);
        bool UpdateIsLoggedIn(long UserSeqid, bool IsLoggedIn);
        #endregion
    }
}
