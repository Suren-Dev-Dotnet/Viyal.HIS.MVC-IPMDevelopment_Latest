using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Viyal.HIS.DataAccess.Context.Entities.Knockdok;

public class OrderHeaderEntity
{
    [Key, Column("OrderID")]
    public long OrderId { get; set; }

    [Column("HospitalID")]
    public long? HospitalId { get; set; }


    [Column("ClinicID")]
    public long? ClinicId { get; set; }

    [Column("Ord_Grandtotal")]
    public decimal Total { get; set; }


}
