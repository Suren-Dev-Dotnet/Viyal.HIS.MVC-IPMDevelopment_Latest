using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using BizLayer.Domain;
namespace BizLayer.Interface
{
    public interface ICityRepo
    {
        Task<IEnumerable<CityMaster>> GetAllcity();
        int CreateNewCity(CityMaster cityMaster);
        int UpdateCity(CityMaster cityMaster);
        int InsertnewCity(string CityName, int CountryID,int StateID, string Userid,string CreatedDatetime,string ModifiedDatetime);
        List<CityMaster> GetCityByName(string CityName);
        List<CityMaster> GetCityByCode(string CityCode);
    }
}
