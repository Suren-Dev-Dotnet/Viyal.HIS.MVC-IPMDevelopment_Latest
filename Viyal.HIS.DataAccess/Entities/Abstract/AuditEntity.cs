using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
//using Viyal.Knockdok.POC.Data.Entities.Abstract;
//using Viyal.HIS.DataAccess.Context.Entities.Knockdok;

namespace Viyal.HIS.DataAccess.Context.Entities.Abstract
{

    public class AuditEntity<T> : PrimaryKey<T>
    {
        [Required, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid? RowGuid { get; set; }
        [Required]
        public int? CreatedBy { get; set; } = 1;
        [Required]
        public DateTime? CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }

}
