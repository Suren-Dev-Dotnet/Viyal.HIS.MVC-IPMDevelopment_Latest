using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Interface
{
    public interface IMobileUserRepo
    {
        int CreateNewMobileUser(MobileUserInfo mobileUser);
        bool IsUserAlreadyExist(long MobileNo);
        MobileUserInfo GetMobileUserInfoByMobile(long MobileNo);
        bool CheckMobileUserLogin(long MobileNo);
    }
}
