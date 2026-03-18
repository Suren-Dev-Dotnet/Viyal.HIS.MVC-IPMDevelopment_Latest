using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Viyal.HIS.DataAccess.Context.Entities.Abstract;

namespace Viyal.HIS.DataAccess.Context.Entities.WhatsApp
{
    [Table("WhatsAppTemplate")]
    [Index(nameof(HospitalId), nameof(ClinicId), nameof(TemplateKeyId), IsUnique = true)]
    public class WhatsAppTemplateEntity : PrimaryKey<int>
    {
        [Required]
        public long? HospitalId { get; set; }

        public long? ClinicId { get; set; }

        [Required]
        public int? TemplateKeyId { get; set; }
        public WhatsAppTemplateKeyEntity? TemplateKey { get; set; }

        [MaxLength(2048)]
        public string? FormatString { get; set; }
    }
}
