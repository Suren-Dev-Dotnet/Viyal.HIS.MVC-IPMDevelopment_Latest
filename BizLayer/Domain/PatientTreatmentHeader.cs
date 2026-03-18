using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientTreatmentHeader
    {
        public long SeqID { get; set; }
        public string PatientID { get; set; }
        public string VisitID { get; set; }
        public string Notes { get; set; }
        public string Diet { get; set; }
        public string GeneralRecommendation { get; set; }
        public string ProcedureName { get; set; }
        public DateTime? ProcedureDate { get; set; }
        public string PrecedureNotes { get; set; }
        public string Instruction { get; set; }
        public string InstructionNotes { get; set; }
        public string CreateDate { get; set; }
        public string CreateUser { get; set; }
        public string ModifieDate { get; set; }
        public string ModifieUser { get; set; }
        public bool IsActive { get; set; }
        public string TreatmentDate { get; set; }
        public long HospitalID { get; set; }
    }
}
