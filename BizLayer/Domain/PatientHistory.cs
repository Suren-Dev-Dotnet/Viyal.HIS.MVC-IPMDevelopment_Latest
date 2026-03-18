using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientHistory
    {
        public long HistorySeqID { get; set; }
        public string PatientID { get; set; }
        public string VisitID { get; set; }
        public string SimilarEpisodes { get; set; }
        public string Duration { get; set; }
        public string TreatmentTaken { get; set; }
        public bool BloodTransfusion { get; set; }
        public string ReactionComments { get; set; }
        public string GenitalReproductiveHistory { get; set; }
        public string Gravida { get; set; }
        public string Para { get; set; }
        public string Abortion { get; set; }
        public string Proterm { get; set; }
        public string FullTerm { get; set; }
        public string LivingChildren { get; set; }
        public string MenstrualHistory { get; set; }
        public bool Menopause { get; set; }
        public string MenopauseText { get; set; }
        public DateTime LMPDate { get; set; }
        public bool ASNSAD { get; set; }
        public bool COX2 { get; set; }
        public bool Insulin { get; set; }
        public bool Anticoagulant { get; set; }
        public bool AntibioticProphylaxis { get; set; }
        public string RelevantHistory { get; set; }
        public string SurgicalHistory { get; set; }
        public string Createdatetime { get; set; }
        public string CreateUser { get; set; }
        public string Modifiedatetime { get; set; }
        public string ModifiedUser { get; set; }
        public bool IsActive { get; set; }
        public long HospitalID { get; set; }
    }
}
