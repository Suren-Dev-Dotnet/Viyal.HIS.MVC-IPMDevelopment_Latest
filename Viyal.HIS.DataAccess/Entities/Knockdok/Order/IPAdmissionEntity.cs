using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace Viyal.HIS.DataAccess.Entities.Knockdok.Order
{
    public class IPAdmissionEntity
    {
        [Key, Column("AdmissionId")]
       public long? HIS_Pat_AdmissionID { get; set; }
        //public long AdmissionID { get; set; }

        [Column("HospitalID")]
        public long? HospitalId { get; set; }


        [Column("ClinicID")]
        public long? ClinicId { get; set; }

        [Column("HIS_PatientID")]
        public string? HIS_PatientID { get; set; }
    }
}
