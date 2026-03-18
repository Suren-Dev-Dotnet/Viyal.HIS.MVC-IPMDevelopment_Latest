using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Viyal.HIS.DataAccess.Entities;

namespace Viyal.HIS.DataAccess.DataServices.DataSource
{
    public interface IHospitalIprangeDataService
    {
        Task<IEnumerable<HospitalIprange>> CreateAsync(params HospitalIprange[] entity);
        IAsyncEnumerable<HospitalIprange> GetAllAsync();
        Task<HospitalIprange?> GetAsync(int id);
        Task<int> UpdateAsync(HospitalIprange entity);
        Task<int> DeleteAsync(params HospitalIprange[] items);
        IQueryable<HospitalIprange> GetHospitalIPRangebyID(long HospitalID);
    }
}
