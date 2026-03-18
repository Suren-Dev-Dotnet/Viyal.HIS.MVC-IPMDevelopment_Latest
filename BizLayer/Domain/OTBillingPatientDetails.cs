using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using Newtonsoft.Json;

namespace BizLayer.Domain
{
    public class OTBillingPatientDetails
    {
     
        public string? UHID { get; set; }     
        public string? PatientName { get; set; }     
        public string? StartDateTime { get; set; }    
        public string? EndDateTime { get; set; }     
        public int? OTRoomId { get; set; }   
        public decimal? OTRoomRatePerhour { get; set; }       
        public decimal? OTRoomTotalRate { get; set; }     
        public decimal? TotalRate { get; set; }
        public int? statusId { get; set; }
        public bool? active { get; set; }
        public long? hospitalId { get; set; }
    }
}
