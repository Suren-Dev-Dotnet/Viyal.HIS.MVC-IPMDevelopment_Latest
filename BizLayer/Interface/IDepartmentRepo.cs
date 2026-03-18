using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using BizLayer.Domain;

namespace BizLayer.Interface
{
    public interface IDepartmentRepo
    {
        Task<IEnumerable<DepartmentMaster>> GetAllDepartment();
        int CreateNewDepartment(DepartmentMaster departmentMaster);
        int UpdateDepartment(DepartmentMaster departmentMaster);
        List<DepartmentMaster> GetDepartmentByName(string DeptName);
    }
}
