using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Viyal.HIS.DataAccess.DataServices.SQL;
using Viyal.HIS.DataAccess.Entities;
namespace Viyal.HIS.DataAccess.DataServices.DataSource
{

    public class HospitalIprangeDataService : IHospitalIprangeDataService
    {
        private readonly IHISEMR_MCContext _context;
        public HospitalIprangeDataService(IHISEMR_MCContext hISEMR_MC)
        {
            _context = hISEMR_MC;
        }

        public async Task<IEnumerable<HospitalIprange>> CreateAsync(params HospitalIprange[] entity)
        {
            _context.HospitalIpranges.AddRange(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        //public IQueryable<HospitalIprange> GetAll(bool onlyActive = true)
        //{
        //    return _context.HospitalIpranges.ge<HospitalIprange>();
        //}

        public async IAsyncEnumerable<HospitalIprange> GetAllAsync()
        {
            var enumerator = _context.HospitalIpranges.GetAsyncEnumerator();
            while (await enumerator.MoveNextAsync())
                yield return enumerator.Current;
        }

        public async Task<HospitalIprange?> GetAsync(int id)
        {
            return await _context.HospitalIpranges.AsNoTracking().FirstOrDefaultAsync(p => p.HospitalId == id);
        }

        public async Task<int> UpdateAsync(HospitalIprange entity)
        {
            _context.HospitalIpranges.Update(entity);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(params HospitalIprange[] items)
        {
            _context.HospitalIpranges.RemoveRange(items);
            return await _context.SaveChangesAsync();
        }
        /************** Below This Line Custom / Special Logic Implementation  ****************/
        public IQueryable<HospitalIprange> GetHospitalIPRangebyID(long HospitalID)
        {
            return from up in _context.HospitalIpranges.Where(p => p.HospitalId == HospitalID)
                   select up;
        }
    }
}
