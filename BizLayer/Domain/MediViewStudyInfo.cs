using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class MediViewStudyInfo
    {
        public int StudySeqID { get; set; }
        public int PatSeqID { get; set; }
        public string StudyInstanceUID { get; set; }
        public string StudyDescription { get; set; }
        public string StudyID { get; set; }
        public DateTime StudyDateTime { get; set; }
        public DateTime? StudyEndDateTime { get; set; }
        public string AccessionNumber { get; set; }
        public string PatientAge { get; set; }
        public string PatientSize { get; set; }
        public string PatientWeight { get; set; }
        public string ReferringPhysician { get; set; }
        public string AdmittingDiagnosesDescription { get; set; }
        public string PatientHistory { get; set; }
        public bool IsEmergency { get; set; }
        public bool IsPreRegistered { get; set; }
        public bool IsClosed { get; set; }
        public bool IsLocked { get; set; }
        public string ProcedureName { get; set; }
        public string Custom1 { get; set; }
        public string Custom2 { get; set; }
        public bool IsActive { get; set; }
    }
}
