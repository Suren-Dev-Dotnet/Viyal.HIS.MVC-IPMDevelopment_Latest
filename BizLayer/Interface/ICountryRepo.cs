using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using BizLayer.Domain;

namespace BizLayer.Interface
{
    public interface ICountryRepo
    {
        Task<IEnumerable<CountryMaster>> GetAllCountry();
        int CreateNewCountry(CountryMaster countryMaster);
        int UpdateCountry(CountryMaster countryMaster);
        string GetCountryNameByCode(string Countrycode);
        List<CountryMaster> GetCountryByName(string CountryName);
        List<CountryMaster> GetCountryByCode(string CountryCode);
        List<CountryMaster> GetCurrencyCode(string CurrencyCode);
        int InsertnewCountry(string CountryName,string CountryCode,string Userid,string CreatedDatetime,string ModifiedDatetime);
    }
}
