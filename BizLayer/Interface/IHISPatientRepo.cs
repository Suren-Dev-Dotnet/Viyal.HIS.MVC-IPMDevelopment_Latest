using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Interface
{
    public interface IHISPatientRepo
    {
        Task<IEnumerable<HISPatient>> GetAllHISPatientByDate(string StdateTime, string Endatetime);
        Task<IEnumerable<HISPatient>> GetTop500HISPatient();
        Task<IEnumerable<HISPatient>> GetAllPatientByPageIndex(int PageIndex, int PageSize,string Fromdate,string Todate);
        List<HISPatient> GetAllPatientByToday(string Fromdate, string Todate,long Doctorid);
        List<HISPatient> GetAllPatientByTodayBySearch(string Fromdate, string Todate, string SearchTerm,long Doctorid);
    }
}
