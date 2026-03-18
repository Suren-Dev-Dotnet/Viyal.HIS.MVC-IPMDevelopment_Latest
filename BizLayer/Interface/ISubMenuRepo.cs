using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using BizLayer.Domain;
namespace BizLayer.Interface
{
    public interface ISubMenuRepo
    {
        List<MainMenuDetail> GetMainmenuList();
        int GetMaxSeqid(long Mainmenuid);
        int CreateNewSubMenu(SubMenuDetail subMenuDetail);
        int UpdateSubMenu(SubMenuDetail subMenuDetail);
        Task<IEnumerable<SubMenuDetail>> GetAllSubMenu();
        int GetPatientScreenSubmenuid();
    }
}
