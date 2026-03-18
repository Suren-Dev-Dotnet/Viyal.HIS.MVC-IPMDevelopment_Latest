using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using BizLayer.Domain;
namespace BizLayer.Interface
{
    public interface IMainMenuRepo
    {
        int GetMaxSeqid();
        int CreateNewMenu(MainMenuDetail mainMenuDetail);
        int UpdateMenu(MainMenuDetail mainMenuDetail);
        Task<IEnumerable<MainMenuDetail>> GetAllMainMenu();
    }
}
