using Microsoft.EntityFrameworkCore;
using Viyal.HIS.DataAccess.Context.DataSource;
using Viyal.HIS.DataAccess.Context.Entities.Abstract;
using Viyal.HIS.DataAccess.Context.Entities.Knockdok;
using Viyal.HIS.DataAccess.Context.Entities.WhatsApp;
using Viyal.HIS.DataAccess.Entities.Knockdok.Order;

namespace Viyal.HIS.DataAccess.Context.SQL;

public class EmrDataSource : DbContext, IEmrSqlDataSource
{
    public EmrDataSource(DbContextOptions<EmrDataSource> options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        //modelBuilder.Ignore<LoginEntity>();
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            var t = entityType.ClrType.BaseType?.Name;
            if (typeof(AuditEntity<>).Name == t)
            {
                var entity = builder.Entity(entityType.Name);
                //entity.Property(nameof(AuditEntity<int>.RowVersion))?.IsRowVersion();
                //entity.Property(nameof(AuditEntity<int>.Active)).HasDefaultValue(true);
                entity.Property(nameof(AuditEntity<int>.RowGuid)).HasDefaultValueSql("NEWID()");

                entity.Property(nameof(AuditEntity<int>.CreatedDate)).HasDefaultValueSql("GETUTCDATE()");
            }
            /* else if (typeof(RowVersionEntity<>).Name == t)
             {

             }*/
            entityType.GetForeignKeys()
                      .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade)
                      .ToList()
                      .ForEach(p => p.DeleteBehavior = DeleteBehavior.Restrict);
        }
    }
    public DbSet<WhatsAppTemplateKeyEntity> WhatsAppTemplateHeader => Set<WhatsAppTemplateKeyEntity>();
    public DbSet<WhatsAppTemplateEntity> WhatsAppTemplate => Set<WhatsAppTemplateEntity>();
    public DbSet<WhatsAppParameterEntity> WhatsAppParameter => Set<WhatsAppParameterEntity>();

    public DbSet<OrderHeaderEntity> OrderHeader => Set<OrderHeaderEntity>();

    public DbSet<IPAdmissionEntity> IPPatAdmissionMain => Set<IPAdmissionEntity>();
  
}
