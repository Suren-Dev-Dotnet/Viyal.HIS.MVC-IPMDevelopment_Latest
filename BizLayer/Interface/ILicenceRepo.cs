using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using BizLayer.Domain;

namespace BizLayer.Interface
{
    public interface ILicenceRepo
    {
        string GetHospitalPrefix();
        string RandomvalExist(string Rndnumber);
        long InsertLicence(LicenceView licenceView);
        List<Config> GetConfigDetails();
        Task<IEnumerable<LicenceView>> GetAllLicence();
        bool UpdateLicence(long Licenceid);
        long GetLicenceidByUser(string Username);
        long GetRoleidByUserType(long Usertypeid);
        List<QuestionMaster> GetQuestions();
        List<MenuGroupDetail> GetMenuGroupByRoleid(long Roleid);
        List<EmailMaster> GetEmailByTitle(string Title);
        bool InsertUserReqLicenceMapping(UserReqLicenceMapping userReqLicenceMapping);
        DataSet GetAllMenus();
    }
}
