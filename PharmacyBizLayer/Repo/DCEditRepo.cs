using System;
using PharmacyBizLayer.Domain;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using BizLayer.Utilities;
using BizLayer.Interface;
using Microsoft.Extensions.Configuration;
using PharmacyBizLayer.Interface;
using Dapper;

namespace PharmacyBizLayer.Repo
{
    public class DCEditRepo: IDCEditRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public DCEditRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public List<DcHeaderInfo> GetDcPurchaseBySupplierDCNum(long HospitalId,string DcNumber,long ClinicID)
        {
            List<DcHeaderInfo> lstResult = new List<DcHeaderInfo>();
            try
            {
                string spName = "GetDcPurchaseBySupplierDCNum";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@PH_DC_DOCNO", DcNumber);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DcHeaderInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DcHeaderInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long UpdateCurrentStocDCEdit(int Stock,string Store,int DrugCode,string Batch,string Remarks,string Exp,decimal Purcost,decimal Selling,string NewBatch)
        {
            long Result = 0;
            string spName = "UpdateCurrentStocDCEdit";
            var param = new DynamicParameters();
            param.Add("@PH_CUR_STOCK", Stock);
            param.Add("@PH_CUR_STOCK_STORENAME", Store);
            param.Add("@PH_CUR_STOCK_BATCHNO", Batch);
            param.Add("@PH_CUR_DRUGCODE", DrugCode);
            param.Add("@remarks", Remarks);
            param.Add("@PH_CUR_STOCK_EXPIRYDT", Exp);
            param.Add("@PH_CUR_STOCK_PURCHCOST", Purcost);
            param.Add("@PH_CUR_STOCK_BILLINGPRICE", Selling);
            param.Add("@NewBatch", NewBatch);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
    }
}
