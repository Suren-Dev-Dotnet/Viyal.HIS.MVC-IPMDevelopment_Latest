using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class StockMovement
    {
        public int PH_RUNNINGTRANSID { get; set; }
        public string PH_RUN_PROCESSIDKEY { get; set; }
        public string PH_RUN_STORENAME { get; set; }
        public int PH_RUN_DRUGCODE { get; set; }
        public decimal PH_RUN_STOCK_TRANSACTVALUE { get; set; }
        public decimal PH_RUN_STOCK_AFTERTRANSACT { get; set; }
        public decimal PH_RUN_STOCK_LEFTOUTINBATCH { get; set; }
        public string PH_RUN_BATCHNO { get; set; }
        public string PH_RUN_EXPIRYDT { get; set; }
        public int PH_RUN_DOC_HDRNO { get; set; }
        public int PH_RUN_DOC_DTLNO { get; set; }
        public string PH_RUN_PROCESSDATE { get; set; }
        public string PH_RUN_FINYEAR { get; set; }
        public bool PH_RUN_TRANSACT_ISACTIVE { get; set; }
        public string PH_RUN_CREATEDUSER { get; set; }
        public string PH_RUN_CREATEDDTTIME { get; set; }
    }
}
