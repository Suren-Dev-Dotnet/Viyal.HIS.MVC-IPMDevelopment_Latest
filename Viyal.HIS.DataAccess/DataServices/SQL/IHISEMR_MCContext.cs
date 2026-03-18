using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Viyal.HIS.DataAccess.Entities;

namespace Viyal.HIS.DataAccess.DataServices.SQL
{
    public interface IHISEMR_MCContext
    {
        DbSet<HospitalIprange> HospitalIpranges { get; }
        EntityEntry<TEntity> Entry<TEntity>(TEntity entity) where TEntity : class;
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
