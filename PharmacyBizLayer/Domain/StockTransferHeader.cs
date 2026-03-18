using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class StockTransferHeader
    {
        public int PH_TRANSFERID { get; set; }
        public string ?PH_TRAN_PROCESSIDKEY { get; set; }
        public string PH_TRAN_FROMSTORENAME { get; set; }
        public string FromAliasName { get; set; }// suren code 
        public string PH_TRAN_TOSTORENAME { get; set; }
        public string ToAliasName { get; set; } // suren code 
        public string PH_TRAN_PROCESSCOMPLETED { get; set; }
        public string PH_TRAN_TRANSFERDATE { get; set; }
        public string PH_TRAN_USERNAME { get; set; }
        public bool PH_TRAN_ISACTIVE { get; set; }
        public string FromAddress { get; set; }
        public string ToAddress { get; set; }
        public string FromClientName { get; set; } // suren code added 
        public string FromClientAddress2 { get; set; } // suren code added 
        public string FromClientAddress { get; set; } // suren code 
        public string ToClientAddress { get; set; } // suren code 
        public string FromphoneNumber { get; set; } // SUREN CODE 
        public string FromGst { get; set; } // suren code 
        public string FromDLNo2 { get; set; } // suren code 
        public string ToPhoneNumber { get; set; } // suren code
        public string ToGst { get; set; }   // suren code
        public string ToDLNo2 { get; set; } // suren code 
        public string ClientName { get; set; }
        public string ClientAddress { get; set; }
        public string ToClientAddress2 { get; set; }
        public string FromDLNo { get; set; }
        public string ToDLNo { get; set; }
        public long ClinicID { get; set; }


    }
}
