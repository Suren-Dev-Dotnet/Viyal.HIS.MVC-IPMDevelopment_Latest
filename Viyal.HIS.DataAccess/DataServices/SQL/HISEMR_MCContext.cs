using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Configuration;
using Viyal.HIS.DataAccess.Entities;

namespace Viyal.HIS.DataAccess.DataServices.SQL
{
    public partial class HISEMR_MCContext : DbContext, IHISEMR_MCContext
    {

        private readonly IConfiguration _configuration;
        public HISEMR_MCContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public HISEMR_MCContext(DbContextOptions<HISEMR_MCContext> options)
            : base(options)
        {
        }

        public virtual DbSet<HospitalIprange> HospitalIpranges { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(_configuration.GetConnectionString("Emr"));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HospitalIprange>(entity =>
            {
                entity.ToTable("HospitalIPRanges");

                entity.Property(e => e.EndIp)
                    .HasMaxLength(900)
                    .HasColumnName("EndIP");

                entity.Property(e => e.RuleName).HasMaxLength(64);

                entity.Property(e => e.StartIp)
                    .HasMaxLength(900)
                    .HasColumnName("StartIP");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
