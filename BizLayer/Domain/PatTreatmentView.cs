using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatTreatmentView
    {
        public long SeqID { get; set; }
        public string PatientID { get; set; }
        public string VisitID { get; set; }
        public string Notes { get; set; }
        public string Diet { get; set; }
        public string GeneralRecommendation { get; set; }
        public string ProcedureName { get; set; }
        public string ProcedureDate { get; set; }
        public string PrecedureNotes { get; set; }
        public string Instruction { get; set; }
        public string InstructionNotes { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateUser { get; set; }
        public DateTime ModifieDate { get; set; }
        public string ModifieUser { get; set; }
        public bool IsActive { get; set; }
        public DrugPickListView[] DrugPickList { get; set; }
        // public PatientFinalDignosisDetails[] FinalDignosis { get; set; }
        public PatientDiagnosisDetail[] DiagDetails { get; set; }
        public string DignosisType { get; set; }
        public string EnteryString { get; set; }
    }
}
