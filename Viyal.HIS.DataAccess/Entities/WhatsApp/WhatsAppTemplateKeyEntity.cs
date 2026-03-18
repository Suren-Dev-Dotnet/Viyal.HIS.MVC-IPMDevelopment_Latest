using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Viyal.HIS.DataAccess.Context.Entities.Abstract;

namespace Viyal.HIS.DataAccess.Context.Entities.WhatsApp
{
    [Table("WhatsAppTemplateHeader")]
    public class WhatsAppTemplateKeyEntity : PrimaryKey<int>
    {
        [MaxLength(16)]
        public string? Key { get; set; }

        public string? WebPath { get; set; }
    }

}
