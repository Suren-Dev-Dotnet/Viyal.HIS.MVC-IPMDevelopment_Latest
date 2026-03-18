using Microsoft.EntityFrameworkCore;
using Viyal.HIS.DataAccess.Context.Entities.Knockdok;
using Viyal.HIS.DataAccess.Context.Entities.WhatsApp;
using Viyal.HIS.DataAccess.Entities.Knockdok.Order;
//using Viyal.HIS.DataAccess.Entities.Knockdok.IPAdmissions;
namespace Viyal.HIS.DataAccess.Context.DataSource;

public interface IEmrSqlDataSource
{
    DbSet<WhatsAppTemplateKeyEntity> WhatsAppTemplateHeader { get; }
    DbSet<WhatsAppTemplateEntity> WhatsAppTemplate { get; }
    DbSet<OrderHeaderEntity> OrderHeader { get; }
    
    DbSet<IPAdmissionEntity> IPPatAdmissionMain { get; }
    DbSet<WhatsAppParameterEntity> WhatsAppParameter { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
