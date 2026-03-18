using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class LaborderDetails
    {
        public long LIS_OLID { get; set; }
        public long LIS_ORDERID { get; set; }
        public string LIS_VISITID { get; set; }
        public long LIS_TESTID { get; set; }
        public int LIS_PROFILEID { get; set; }
        public int LIS_PACKAGEID { get; set; }
        public int LIS_DEPTID { get; set; }
        public string LIS_BARCODEID { get; set; }
        public int LIS_SAMPLETYPEID { get; set; }
        public int LIS_CONTAINERID { get; set; }
        public bool LIS_SAMPLECOLLECTED { get; set; }
        public string LIS_SAMPLECOLLECTEDBY { get; set; }
        public string LIS_SAMPLECOLLECTEDDTTM { get; set; }
        public int LIS_BARCODEPRINTCOUNT { get; set; }
        public bool LIS_SAMPLERECEIVED { get; set; }
        public string LIS_SAMPLERECEIVEDBY { get; set; }
        public string LIS_SAMPLERECEIVEDDTTM { get; set; }
        public bool LIS_SAMPLEDISCARD { get; set; }
        public string LIS_SAMPLEDISCAREDBY { get; set; }
        public string LIS_SAMPLEDISCAREDDTTM { get; set; }
        public string LIS_SAMPLEDISCARDCOMMENT { get; set; }
        public int LIS_SAMPLESTATUSFLAG { get; set; }
        public bool LIS_ISStat { get; set; }
        public bool LIS_ISSAMPLERECOLLECTED { get; set; }
        public string LIS_SAMPLERECOLLECTDTTM { get; set; }
        public string LIS_SAMPLERECOLLECTEDBY { get; set; }
        public bool LIS_SAMPLECANCELFLAG { get; set; }
        public long HospitalID { get; set; }
        public bool LIS_HistoFlag { get; set; }
        public bool HL7_Generated_Flag { get; set; }
        public bool LIS_Outsource_Flag { get; set; }
        public bool LIS_Micro_Flag { get; set; }
        public string HIS_CreatDt { get; set; }
        public int CreatedBy { get; set; }
        public string HIS_ModifyDt { get; set; }
        public int ModifiedBy { get; set; }
        public string LIS_Status_flag { get; set; }
        public int LIS_HISTOSTATUS { get; set; }
    }
}
