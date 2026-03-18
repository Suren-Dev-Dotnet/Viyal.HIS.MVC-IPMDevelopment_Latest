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
    public class DCPurchaseRepo : IDCPurchaseRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public DCPurchaseRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public long CreateNewDcHeader(DcHeaderInfo dcHeaderInfo)
        {
            long Result = 0;
            string spName = "CreateNewDcHeader";
            var param = new DynamicParameters();
            param.Add("@PH_DC_DOCNO", dcHeaderInfo.PH_DC_DOCNO);
            param.Add("@PH_DC_SUPID", dcHeaderInfo.PH_DC_SUPID);
            param.Add("@PH_DC_POREFNO", dcHeaderInfo.PH_DC_POREFNO);
            param.Add("@PH_DC_UniqueKey", dcHeaderInfo.PH_DC_UniqueKey);
            param.Add("@PH_DC_ENTRYDATE", dcHeaderInfo.PH_DC_ENTRYDATE);
            param.Add("@PH_DC_ITEMCOUNT", dcHeaderInfo.PH_DC_ITEMCOUNT);
            param.Add("@PH_DC_ISTOINVOICEDONE", dcHeaderInfo.PH_DC_ISTOINVOICEDONE);
            param.Add("@PH_DC_INVOiCENO", dcHeaderInfo.PH_DC_INVOiCENO);
            param.Add("@PH_DC_SUPP_INVNO", dcHeaderInfo.PH_DC_SUPP_INVNO);
            param.Add("@PH_DC_INV_CONVERTDT", dcHeaderInfo.PH_DC_INV_CONVERTDT);
            param.Add("@PH_DC_TOTAL_AMOUNT", dcHeaderInfo.PH_DC_TOTAL_AMOUNT);
            param.Add("@PH_DC_CreatedUser", dcHeaderInfo.PH_DC_CreatedUser);
            param.Add("@PH_DC_ModifiedBy", dcHeaderInfo.PH_DC_ModifiedBy);
            param.Add("@PH_DC_ModifiedDTtime", dcHeaderInfo.PH_DC_ModifiedDTtime);
            param.Add("@PH_DC_InvoiceAmt", dcHeaderInfo.PH_DC_InvoiceAmt);
            param.Add("@PH_DC_InvoiceTax", dcHeaderInfo.PH_DC_InvoiceTax);
            param.Add("@PH_DC_InvoiceTotalAmt", dcHeaderInfo.PH_DC_InvoiceTotalAmt);
            param.Add("@DCTaxType", dcHeaderInfo.DcTaxType);
            param.Add("@WareHouse", dcHeaderInfo.WareHouse);
            param.Add("@HospitalID", dcHeaderInfo.HospitalID);
            param.Add("@ClinicID", dcHeaderInfo.ClinicID);

            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    dcHeaderInfo.PH_DC_SEQID = Convert.ToInt64(RetValue);
                    Result = dcHeaderInfo.PH_DC_SEQID;
                }
            }
            return Result;
        }
        public long CreateNewDcDeatils(DcDeatilsInfo dcDeatilsInfo)
        {
            long Result = 0;
            string spName = "CreateNewDcDeatils";
            var param = new DynamicParameters();
            param.Add("@PH_DC_SEQID", dcDeatilsInfo.PH_DC_SEQID);
            param.Add("@PH_DCDTL_DOCNO", dcDeatilsInfo.PH_DCDTL_DOCNO);
            param.Add("@PH_DCDTL_DRUGCODE", dcDeatilsInfo.PH_DCDTL_DRUGCODE);
            param.Add("@PH_DCDTL_DRUGUOM", dcDeatilsInfo.PH_DCDTL_DRUGUOM);
            param.Add("@PH_DCDTL_DRUGBATCHNO", dcDeatilsInfo.PH_DCDTL_DRUGBATCHNO);
            param.Add("@PH_DCDTL_DRUGEXPIRY", dcDeatilsInfo.PH_DCDTL_DRUGEXPIRY);
            param.Add("@PH_DCDTL_RECVDQTY", dcDeatilsInfo.PH_DCDTL_RECVDQTY);
            param.Add("@PH_DCDTL_BONUSQTY", dcDeatilsInfo.PH_DCDTL_BONUSQTY);
            param.Add("@PH_DCDTL_RATEEACH", dcDeatilsInfo.PH_DCDTL_RATEEACH);
            param.Add("@PH_DCDTL_AMOUNT", dcDeatilsInfo.PH_DCDTL_AMOUNT);
            param.Add("@PH_DCDTL_MOVEDTO_CSTOCK", dcDeatilsInfo.PH_DCDTL_MOVEDTO_CSTOCK);
            param.Add("@PH_DCDTL_POBYREF", dcDeatilsInfo.PH_DCDTL_POBYREF);
            param.Add("@PH_DCDTL_ISACTIVE", dcDeatilsInfo.PH_DCDTL_ISACTIVE);
            param.Add("@PH_DCDTL_COMPANY", dcDeatilsInfo.PH_DCDTL_COMPANY);
            param.Add("@MRP", dcDeatilsInfo.MRP);
            param.Add("@IsMovedInvoice", dcDeatilsInfo.IsMovedInvoice);
            param.Add("@DiscountPrec", dcDeatilsInfo.DiscountPrec);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public long UpdateDcHeaderByDCNumber(DcHeaderInfo dcHeaderInfo)
        {
            long Result = 0;
            string spName = "UpdateDcHeaderByDCNumber";
            var param = new DynamicParameters();
            param.Add("@PH_DC_DOCNO", dcHeaderInfo.PH_DC_DOCNO);
            param.Add("@PH_DC_SUPID", dcHeaderInfo.PH_DC_SUPID);
            param.Add("@PH_DC_ModifiedBy", dcHeaderInfo.PH_DC_ModifiedBy);
            param.Add("@PH_DC_ModifiedDTtime", dcHeaderInfo.PH_DC_ModifiedDTtime);
            param.Add("@PH_DC_InvoiceAmt", dcHeaderInfo.PH_DC_InvoiceAmt);
            param.Add("@PH_DC_InvoiceTax", dcHeaderInfo.PH_DC_InvoiceTax);
            param.Add("@PH_DC_InvoiceTotalAmt", dcHeaderInfo.PH_DC_InvoiceTotalAmt);
            param.Add("@PH_DC_GstType", dcHeaderInfo.DcTaxType);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    dcHeaderInfo.PH_DC_SEQID = Convert.ToInt64(RetValue);
                    Result = dcHeaderInfo.PH_DC_SEQID;
                }
            }
            return Result;
        }
        public long UpdateDcDrugDeatilsBySeqID(DcDeatilsInfo dcDeatilsInfo)
        {
            long Result = 0;
            string spName = "UpdateDcDrugDeatilsBySeqID";
            var param = new DynamicParameters();
            param.Add("@PH_DCDTL_SEQID", dcDeatilsInfo.PH_DCDTL_SEQID);
            param.Add("@PH_DCDTL_DRUGBATCHNO", dcDeatilsInfo.PH_DCDTL_DRUGBATCHNO);
            param.Add("@PH_DCDTL_DRUGEXPIRY", dcDeatilsInfo.PH_DCDTL_DRUGEXPIRY);
            param.Add("@PH_DCDTL_RECVDQTY", dcDeatilsInfo.PH_DCDTL_RECVDQTY);
            param.Add("@PH_DCDTL_BONUSQTY", dcDeatilsInfo.PH_DCDTL_BONUSQTY);
            param.Add("@PH_DCDTL_RATEEACH", dcDeatilsInfo.PH_DCDTL_RATEEACH);
            param.Add("@PH_DCDTL_AMOUNT", dcDeatilsInfo.PH_DCDTL_AMOUNT);
            param.Add("@MRP", dcDeatilsInfo.MRP);
            param.Add("@DiscountPrec", dcDeatilsInfo.DiscountPrec);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public long IsSupplierDcPurchaseExist(string DcPurchaseNumber,long HospitalId)
        {
            long Result = 0;
            string spName = "IsSupplierDcPurchaseExist";
            var param = new DynamicParameters();
            param.Add("@PH_DC_DOCNO", DcPurchaseNumber);
            param.Add("@HospitalId", HospitalId);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt64(RetValue);
                }
            }
            return Result;
        }
        public List<DcHeaderInfo> GetTop100DcPurchase(long HospitalId,long ClinicID)
        {
            List<DcHeaderInfo> lstResult = new List<DcHeaderInfo>();
            try
            {
                string spName = "GetTop100DcPurchase";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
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
        public List<DcDeatilsInfo> GetDcDrugDeatilsBySeqID(long SeqID)
        {
            List<DcDeatilsInfo> lstResult = new List<DcDeatilsInfo>();
            try
            {
                string spName = "GetDcDrugDeatilsBySeqID";
                var param = new DynamicParameters();
                param.Add("@PH_DC_SEQID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DcDeatilsInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DcDeatilsInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DcDeatilsInfo> GetDCDrugDeatilsBySupplier(int SeqID)
        {
            List<DcDeatilsInfo> lstResult = new List<DcDeatilsInfo>();
            try
            {
                string spName = "GetDCDrugDeatilsBySupplier";
                var param = new DynamicParameters();
                param.Add("@PH_DC_SUPID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DcDeatilsInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DcDeatilsInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DcDeatilsInfo> GetDCDrugDeatilsByDcSeqIDList(string SeqIDList)
        {
            List<DcDeatilsInfo> lstResult = new List<DcDeatilsInfo>();
            try
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append(@"Select   
                PH_ItemCatShortCode+'.'+PH_ITEM_DRUGNAME_BRAND as PH_ITEM_DRUGNAME_BRAND,  
                PH_DCDTL_DRUGBATCHNO,  
                PH_DCDTL_SEQID,  
                a.PH_DC_SEQID,  
                PH_DCDTL_DOCNO,  
                PH_DCDTL_DRUGCODE,  
                PH_DCDTL_DRUGUOM,  
                PH_DCDTL_DRUGBATCHNO,  
                Convert(varchar,PH_DCDTL_DRUGEXPIRY,103)PH_DCDTL_DRUGEXPIRY,  
                PH_DCDTL_RECVDQTY,  
                PH_DCDTL_BONUSQTY,  
                PH_DCDTL_RATEEACH,  
                PH_DCDTL_AMOUNT,  
                PH_DCDTL_MOVEDTO_CSTOCK,  
                PH_DCDTL_POBYREF,  
                PH_DCDTL_ISACTIVE,  
                PH_DCDTL_COMPANY,  
                PH_ITEM_DRUG_VAT as GST,  
                b.PH_DC_SUPID,
                b.PH_DC_DOCNO as DcNumber,
                PH_DCDTL_SEQID,
                MRP,
                ISNULL(DiscountPrec,0)DiscountPrec
                from HIS_PH_T_DCDOC_DTL as a   
                inner join HIS_PH_T_DCDOC_HDR as b on a.PH_DC_SEQID=b.PH_DC_SEQID  
                inner join PH_M_DRUGMASTER as c on a.PH_DCDTL_DRUGCODE=c.PH_ITEM_DrugCode  
                inner join HIS_PH_M_ItemCategory as d on c.PH_ITEM_DRUG_CatID=d.PH_ItemCatID ");
                stringBuilder.Append("where b.PH_DC_SEQID in(" + SeqIDList + ") and a.IsMovedInvoice=0 ");
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DcDeatilsInfo>(stringBuilder.ToString(), null, commandType: CommandType.Text).AsList<DcDeatilsInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long UpdateDCDrugDtlBySeqID(long SeqID)
        {
            long Result = 0;
            string spName = "UpdateDCDrugDtlBySeqID";
            var param = new DynamicParameters();
            param.Add("@PH_DCDTL_SEQID", SeqID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public List<DcDeatilsInfo> GetDCDrugDeatilsBySupplierAndDrug(int SeqID, string SearchTream)
        {
            List<DcDeatilsInfo> lstResult = new List<DcDeatilsInfo>();
            try
            {
                string spName = "GetDCDrugDeatilsBySupplierAndDrug";
                var param = new DynamicParameters();
                param.Add("@PH_DC_SUPID", SeqID);
                param.Add("@PH_ITEM_DRUGNAME_BRAND", SearchTream);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DcDeatilsInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<DcDeatilsInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DcHeaderInfo> GetSupplierTop100DcPurchase(long SupplierID,long ClinicID)
        {
            List<DcHeaderInfo> lstResult = new List<DcHeaderInfo>();
            try
            {
                string spName = "GetSupplierTop100DcPurchase";
                var param = new DynamicParameters();
                param.Add("@SupplierID", SupplierID);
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
        public int GetInvoiceCountByDcSeqID(long DcSeqID)
        {
            int Result = 0;
            string spName = "GetInvoiceCountByDcSeqID";
            var param = new DynamicParameters();
            param.Add("@PH_DC_SEQID", DcSeqID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt32(RetValue);
                   
                }
            }
            return Result;
        }
        public List<PurchaseCostInfo> GetPrevoiusPurchaseCost(int DrugCode)
        {
            List<PurchaseCostInfo> lstResult = new List<PurchaseCostInfo>();
            try
            {
                string spName = "GetPrevoiusPurchaseCost";
                var param = new DynamicParameters();
                param.Add("@PH_DCDTL_DRUGCODE", DrugCode);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<PurchaseCostInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<PurchaseCostInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DCDrugCost> GetPrevoiusDcPurchaseCostByDrug(int DrugCode)
        {
            List<DCDrugCost> lstResult = new List<DCDrugCost>();
            try
            {
                string spName = "GetPrevoiusDcPurchaseCostByDrug";
                var param = new DynamicParameters();
                param.Add("@PH_DCDTL_DRUGCODE", DrugCode);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DCDrugCost>(spName, param, commandType: CommandType.StoredProcedure).AsList<DCDrugCost>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        #region ABdullah
        public List<DcHeaderInfo> GetDcNumberDetailsBySearch(long HospitalId, string Search, long SupplierId,long ClinicID)
        {
            List<DcHeaderInfo> lstResult = new List<DcHeaderInfo>();
            try
            {
                string spName = "GetDcNumberDetailsBySearch";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@Search", Search);
                param.Add("@SupplierId", SupplierId);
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
        #endregion
    }
}