using Dapper;
using PharmacyBizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using BizLayer.Utilities;
using BizLayer.Interface;
using Microsoft.Extensions.Configuration;
using PharmacyBizLayer.Interface;
using BizLayer.Domain;

namespace PharmacyBizLayer.Repo
{
    public class OpeningStockRepo : IOpeningStockRepo
    {
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;

        public OpeningStockRepo(IConfiguration configuration, IErrorlog errorlog)
        {
            _configuration = configuration;
            _errorlog = errorlog;
        }

        public List<OpeningStockMaster> GetProductListByCategory(long CategoryId, long HospitalId, string Search, int StoreId)
        {
            List<OpeningStockMaster> lstresult = new List<OpeningStockMaster>();
            try
            {
                string SpName = "GetProductListByCategory";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@CategoryId", CategoryId);
                param.Add("@Search", Search);
                param.Add("@StoreId", StoreId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<OpeningStockMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<OpeningStockMaster>();
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            return lstresult;
        }
        public long CreateNewOpeningBalance(OpeningStockMaster openingStockMaster)
        {
            long result = 0;
            try
            {
                string SpName = "CreateNewOpeningBalance";
                var param = new DynamicParameters();
                param.Add("@PH_DRUG_CODE", openingStockMaster.PH_DRUG_CODE);
                param.Add("@PH_OLDDRUGCODE", openingStockMaster.PH_DRUG_CODE);
                param.Add("@PH_DRUGBRANDNAME", openingStockMaster.PH_DRUGBRANDNAME);
                param.Add("@PH_DRUG_OPSTOCK", openingStockMaster.PH_StockQty);
                param.Add("@PH_DRUG_BATCHNO", openingStockMaster.PH_DRUG_BATCHNO);
                param.Add("@PH_DRUG_EXPIRYDT", openingStockMaster.PH_DRUG_EXPIRYDT);
                param.Add("@PH_DRUG_UOM", openingStockMaster.PH_DRUG_UOM);
                param.Add("@PH_DRUG_STOREID", openingStockMaster.PH_DRUG_STOREID);
                param.Add("@PH_DRUG_STOCK_TAKEDATE", openingStockMaster.PH_DRUG_STOCK_TAKEDATE);
                param.Add("@PH_DRUG_DAMAGE_QTY", openingStockMaster.PH_DRUG_DAMAGE_QTY);
                param.Add("@PH_SUBSTORENAME", openingStockMaster.PH_SUBSTORENAME);
                param.Add("@PH_DRUG_MOVEMENT_DONE", openingStockMaster.PH_DRUG_MOVEMENT_DONE);
                param.Add("@PH_ISMAINSTORE", openingStockMaster.PH_ISMAINSTORE);
                param.Add("@PH_DRUG_MOVEMENT_STARTDATE", openingStockMaster.PH_DRUG_MOVEMENT_STARTDATE);
                param.Add("@PH_CreatedUser", openingStockMaster.PH_CreatedUser);
                param.Add("@PH_CreatedDatetime", openingStockMaster.PH_CreatedDatetime);
                param.Add("@HospitalId", openingStockMaster.HospitalId);
                param.Add("@PH_StockQty", openingStockMaster.PH_StockQty);
                param.Add("@PH_StockRate", openingStockMaster.PH_StockRate);
                param.Add("@PH_StockValue", openingStockMaster.PH_StockValue);
                param.Add("@PH_MRP", openingStockMaster.PH_MRP);
                param.Add("@PH_IsActive", openingStockMaster.PH_IsActive);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public long CreateNewDraftOpeningStock(DraftOpeningStockHdr draftOpeningStockHdr)
        {
            long result = 0;
            try
            {
                string SpName = "CreateNewDraftOpeningStockHdr";
                var param = new DynamicParameters();
                param.Add("@ItemCatId", draftOpeningStockHdr.ItemCatId);
                param.Add("@StoreId", draftOpeningStockHdr.StoreId);
                param.Add("@StoreName", draftOpeningStockHdr.StoreName);
                param.Add("@CreatedUser", draftOpeningStockHdr.CreatedUser);
                param.Add("@CreatedDatetime", draftOpeningStockHdr.CreatedDatetime);
                param.Add("@HospitalId", draftOpeningStockHdr.HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public long CreateNewDraftOpeningStockDtl(DraftOpeningStockDtl draftOpeningStockDtl)
        {
            long result = 0;
            try
            {
                string SpName = "CreateNewDraftOpeningStockDtl";
                var param = new DynamicParameters();
                param.Add("@HdrSeqId", draftOpeningStockDtl.HdrSeqId);
                param.Add("@DrugCode", draftOpeningStockDtl.DrugCode);
                param.Add("@DrugBrandName", draftOpeningStockDtl.DrugBrandName);
                param.Add("@DrugBatchNo", draftOpeningStockDtl.DrugBatchNo);
                param.Add("@DrugExpiryDt", draftOpeningStockDtl.DrugExpiryDt);
                param.Add("@DrugUOM", draftOpeningStockDtl.DrugUOM);
                param.Add("@DrugStoreId", draftOpeningStockDtl.DrugStoreId);
                param.Add("@DrugCatName", draftOpeningStockDtl.DrugCatName);
                param.Add("@DrugStrength", draftOpeningStockDtl.DrugStrength);
                param.Add("@StockQty", draftOpeningStockDtl.StockQty);
                param.Add("@StockRate", draftOpeningStockDtl.StockRate);
                param.Add("@StockValue", draftOpeningStockDtl.StockValue);
                param.Add("@MRP", draftOpeningStockDtl.MRP);
                param.Add("@DrugItemBrand", draftOpeningStockDtl.DrugItemBrand);
                param.Add("@DrugSpecNo", draftOpeningStockDtl.DrugSpecNo);
                param.Add("@DrugModel", draftOpeningStockDtl.DrugModel);
                param.Add("@DrugModelNo", draftOpeningStockDtl.DrugModelNo);
                param.Add("@CreatedUser", draftOpeningStockDtl.CreatedUser);
                param.Add("@CreatedDatetime", draftOpeningStockDtl.CreatedDatetime);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("CreateNewDraftOpeningStockDtl " + ex.ToString());
            }
            return result;
        }
        public DraftOpeningStockHdr GetDraftHeaderByItemCat_StoreId(int ItemCatId, int StoreId)
        {
            DraftOpeningStockHdr result = new DraftOpeningStockHdr();
            //long result = 0;
            try
            {
                string SpName = "GetDraftHeaderByItemCat_StoreId";
                var param = new DynamicParameters();
                param.Add("@ItemCatId", ItemCatId);
                param.Add("@StoreId", StoreId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    result = db.QuerySingleOrDefault<DraftOpeningStockHdr>(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetDraftHeaderByItemCat_StoreId " + ex.ToString());
            }

            return result;
        }
        public List<DraftOpeningStockDtl> GetDraftDetailsByItemCat_StoreId(int ItemCatId, int StoreId, string Search)
        {
            List<DraftOpeningStockDtl> lstresult = new List<DraftOpeningStockDtl>();
            try
            {
                string SpName = "GetDraftDetailsByItemCat_StoreId";
                var param = new DynamicParameters();
                param.Add("@ItemCatId", ItemCatId);
                param.Add("@StoreId", StoreId);
                param.Add("@Search", Search);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<DraftOpeningStockDtl>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DraftOpeningStockDtl>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        public long DeleteDraftHeaderById(DraftOpeningStockHdr draftOpeningStockHdr)
        {
            long result = 0;
            try
            {
                string SpName = "DeleteDraftHeaderById";
                var param = new DynamicParameters();
                param.Add("@SeqID", draftOpeningStockHdr.SeqID);
                param.Add("@ModifiedUser", draftOpeningStockHdr.ModifiedUser);
                param.Add("@ModifiedDatetime", draftOpeningStockHdr.ModifiedDatetime);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("DeleteDraftHeaderById " + ex.ToString());
            }
            return result;
        }
        public long DeleteDraftDetailByHeaderId(DraftOpeningStockDtl draftOpeningStockDtl)
        {
            long result = 0;
            try
            {
                string SpName = "DeleteDraftByHeaderId";
                var param = new DynamicParameters();
                param.Add("@HdrSeqId", draftOpeningStockDtl.HdrSeqId);
                param.Add("@DtlSeqId", draftOpeningStockDtl.DtlSeqId);
                param.Add("@ModifiedUser", draftOpeningStockDtl.ModifiedUser);
                param.Add("@ModifiedDatetime", draftOpeningStockDtl.ModifiedDatetime);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("DeleteDraftDetailByHeaderId " + ex.ToString());
            }

            return result;
        }
        public DraftOpeningStockDtl GetDraftDetailsByDrugCode(int ItemCatId, int StoreId, int DrugCode)
        {
            DraftOpeningStockDtl result = new DraftOpeningStockDtl();
            try
            {
                string SpName = "GetDraftDetailsByDrugCode";
                var param = new DynamicParameters();
                param.Add("@ItemCatId", ItemCatId);
                param.Add("@StoreId", StoreId);
                param.Add("@DrugCode", DrugCode);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    result = db.QuerySingleOrDefault<DraftOpeningStockDtl>(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetDraftDetailsByDrugCode " + ex.ToString());
            }

            return result;
        }
        public long UpdateDraftOpeningStockDtl(DraftOpeningStockDtl draftOpeningStockDtl)
        {
            long result = 0;
            try
            {
                string SpName = "UpdateDraftOpeningStockDtl";
                var param = new DynamicParameters();
                param.Add("@HdrSeqId", draftOpeningStockDtl.HdrSeqId);
                param.Add("@DtlSeqId", draftOpeningStockDtl.DtlSeqId);
                param.Add("@DrugCode", draftOpeningStockDtl.DrugCode);
                param.Add("@DrugBrandName", draftOpeningStockDtl.DrugBrandName);
                param.Add("@DrugBatchNo", draftOpeningStockDtl.DrugBatchNo);
                param.Add("@DrugExpiryDt", draftOpeningStockDtl.DrugExpiryDt);
                param.Add("@DrugUOM", draftOpeningStockDtl.DrugUOM);
                param.Add("@DrugStoreId", draftOpeningStockDtl.DrugStoreId);
                param.Add("@DrugCatName", draftOpeningStockDtl.DrugCatName);
                param.Add("@DrugStrength", draftOpeningStockDtl.DrugStrength);
                param.Add("@StockQty", draftOpeningStockDtl.StockQty);
                param.Add("@StockRate", draftOpeningStockDtl.StockRate);
                param.Add("@StockValue", draftOpeningStockDtl.StockValue);
                param.Add("@MRP", draftOpeningStockDtl.MRP);
                param.Add("@ModifiedUser", draftOpeningStockDtl.ModifiedUser);
                param.Add("@ModifiedDatetime", draftOpeningStockDtl.ModifiedDatetime);

                using(IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("UpdateDraftOpeningStockDtl "+ ex.ToString());
            }

            return result;
        }
        public DraftOpeningStockDtl GetDraftDetailsByDrugCodeAndBatch(int ItemCatId, int StoreId, int DrugCode,string BatchNo)
        {
            DraftOpeningStockDtl result = new DraftOpeningStockDtl();
            try
            {
                string SpName = "GetDraftDetailsByDrugCodeBatch";
                var param = new DynamicParameters();
                param.Add("@ItemCatId", ItemCatId);
                param.Add("@StoreId", StoreId);
                param.Add("@DrugCode", DrugCode);
                param.Add("@BatchNo", BatchNo);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    result = db.QuerySingleOrDefault<DraftOpeningStockDtl>(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetDraftDetailsByDrugCodeAndBatch " + ex.ToString());
            }

            return result;
        }
        public long CreateNewInstrument_OPBalance(InstrumentOpeningStock instrumentOpeningStock)
        {
            long Result = 0;
            try
            {
                string SpName = "CreateNewInstrument_OPBalance";
                var param = new DynamicParameters();
                param.Add("@ItemID", instrumentOpeningStock.ItemID);
                param.Add("@ItemCatId", instrumentOpeningStock.ItemCatId);
                param.Add("@ItemName", instrumentOpeningStock.ItemName);
                param.Add("@UOM", instrumentOpeningStock.UOM);
                param.Add("@ExpiryDate", instrumentOpeningStock.ExpiryDate);
                param.Add("@StoreId", instrumentOpeningStock.StoreId);
                param.Add("@SubstoreName", instrumentOpeningStock.SubstoreName);
                param.Add("@StockQty", instrumentOpeningStock.StockQty);
                param.Add("@StockRate", instrumentOpeningStock.StockRate);
                param.Add("@StockValue", instrumentOpeningStock.StockValue);
                param.Add("@MRP", instrumentOpeningStock.MRP);
                param.Add("@IsMainstore", instrumentOpeningStock.IsMainstore);
                param.Add("@Stock_TakeDate", instrumentOpeningStock.Stock_TakeDate);
                param.Add("@Movement_Done", instrumentOpeningStock.Movement_Done);
                param.Add("@Movement_StartDate", instrumentOpeningStock.Movement_StartDate);
                param.Add("@Damage_Qty", instrumentOpeningStock.Damage_Qty);
                param.Add("@HospitalID", instrumentOpeningStock.HospitalID);
                param.Add("@CreatedUser", instrumentOpeningStock.CreatedUser);
                param.Add("@CreatedDatetime", instrumentOpeningStock.CreatedDatetime);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retValue = db.ExecuteScalar(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToInt64(retValue);
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Result;
        }
    }
}
