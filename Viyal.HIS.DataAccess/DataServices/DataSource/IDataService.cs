using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Viyal.HIS.DataAccess.DataServices.DataSource
{
    public interface IDataService<T, TId>
    {
        IQueryable<T> GetAll(bool onlyActive = true);
        IAsyncEnumerable<T> GetAllAsync();

        Task<T?> GetAsync(TId id);
        Task<IEnumerable<T>> CreateAsync(params T[] entity);

        Task<int> UpdateAsync(T entity);
        Task<int> DeleteAsync(params T[] entity);
    }
}
