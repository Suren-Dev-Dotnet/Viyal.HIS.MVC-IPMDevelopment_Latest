using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Viyal.HIS.DataAccess.Context.Entities.Abstract;

namespace Viyal.HIS.DataAccess.Context.Entities.WhatsApp;

[Table("WhatsAppParameter")]
[Index(nameof(TemplateKeyId), nameof(ForeignKey), IsUnique = true)]
public class WhatsAppParameterEntity : PrimaryKey<long>
{
    public int? TemplateKeyId { get; set; }
    public WhatsAppTemplateKeyEntity? TemplateKey { get; set; }

    [Required, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid RowGuid { get; set; } = Guid.NewGuid();

    public long? ForeignKey { get; set; }
    public string? QueryParams { get; set; }

    public long? HospitalId { get; set; }

    public long? ClinicId { get; set; }



}
