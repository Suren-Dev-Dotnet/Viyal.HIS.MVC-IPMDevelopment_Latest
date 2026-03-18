using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using BizLayer.Domain;

namespace BizLayer.Interface
{
    public interface IInvestigationRepo
    {
        Task<IEnumerable<InvestigationMaster>> GetAllInvestigation(long Hospitalid);
        int CreateNewInvestigation(InvestigationMaster investigationMaster);
        int UpdateInvestigation(InvestigationMaster investigationMaster);
        List<InvestPickHeader> GetInvestPickListHeaderSearch(string Search,string IsConnectedHIS,long HospitalId);
        bool GetConnectedHIS();
    }
}
