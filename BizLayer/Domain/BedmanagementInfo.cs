using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class BedmanagementInfo
    {
        public string? Transdate { get; set; }
        public string? TransTime { get; set; }
        public string? PatattmitID { get; set; }
        public string? BedID { get; set; }
        public string? OldBedID { get; set; }
        public string? UserCode { get; set; }
        public string? SelectionType { get; set; }
        public string? SetAsPrimary { get; set; }
        public string? ReleaseBedID { get; set; }
        public string? Comments { get; set; }
    }
}
