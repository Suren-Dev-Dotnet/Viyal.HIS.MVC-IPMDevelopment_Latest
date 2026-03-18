using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class BedCategoryMasterInfo
    {
        public int HIS_M_BedCategoryID { get; set; }
        public string HIS_M_BedCategoryName { get; set; }
        public decimal HIS_M_Category_Rate { get; set; }
        public bool HIS_M_isCategoryActive { get; set; }
        public string HIS_BED_CREATEDBY { get; set; }
        public string HIS_BED_CREATEDTTM { get; set; }
        public string HIS_BED_MODIFIEDBY { get; set; }
        public string HIS_BED_MODIFIEDTTM { get; set; }
        public long HospitalID { get; set; }
        public long ClinicID { get; set; }
    }
}
