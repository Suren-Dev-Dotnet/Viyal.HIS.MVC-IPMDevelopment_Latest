using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using BizLayer.Domain;
namespace BizLayer.Interface
{
    public interface IStateRepo
    {
        Task<IEnumerable<StateMaster>> GetAllstate();
        int CreateNewState(StateMaster stateMaster);
        int UpdateState(StateMaster stateMaster);
        int InsertnewState(string StateName, int CountryID, string Userid,string CreatedDatetime,string ModifiedDatetime);
        List<StateMaster> GetStateByName(string StateName);
    }
}
