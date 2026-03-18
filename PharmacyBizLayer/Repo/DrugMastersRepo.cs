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
    public class DrugMastersRepo : IDrugMastersRepo
    {
        private readonly IErrorlog _errorlog;
        private readonly IPHDBConnection _IdBConnection;
        private readonly IConfiguration _configuration;
        public DrugMastersRepo(IPHDBConnection idBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _IdBConnection = idBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public List<DrugUom> GetDrugUomBySearch(string Search)
        {
            List<DrugUom> lstResult = new List<DrugUom>();
            try
            {
                string spName = "GetDrugUomBySearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugUom>(spName, param,commandType: CommandType.StoredProcedure).AsList<DrugUom>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<GenericName> GetGenericNameBySearch(string Search)
        {
            List<GenericName> lstResult = new List<GenericName>();
            try
            {
                string spName = "GetGenericNameBySearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<GenericName>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<GenericName>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DrugUom> GetDrugUoms()
        {
            List<DrugUom> lstResult = new List<DrugUom>();
            try
            {
                string spName = "GetDrugUomByHospitalId";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugUom>(spName, null,
                    commandType: CommandType.StoredProcedure).AsList<DrugUom>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<GenericName> GetGenericNameByHospitalId()
        {
            List<GenericName> lstResult = new List<GenericName>();
            try
            {
                string spName = "GetGenericNameByHospitalId";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<GenericName>(spName, null,
                     commandType: CommandType.StoredProcedure).AsList<GenericName>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DrugCategory> GetDrugCategoryByHospitalId(long Hospitalid)
        {
            List<DrugCategory> lstResult = new List<DrugCategory>();
            try
            {
                string spName = "GetDrugCategoryByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", Hospitalid);
                lstResult = SqlMapper.Query<DrugCategory>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<DrugCategory>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public int UpdateDrugCategory(DrugCategory drugCategory)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateDrugCategory";
                var param = new DynamicParameters();
                param.Add("@PH_ItemCatID", drugCategory.PH_ItemCatID);
                param.Add("@PH_ItemCatName", drugCategory.PH_ItemCatName);
                param.Add("@PH_ItemCatShortCode", drugCategory.PH_ItemCatShortCode);
                param.Add("@PH_ItemCatIsActive", drugCategory.PH_ItemCatIsActive);
                param.Add("@PH_ItemCatHeadID", drugCategory.PH_ItemCatHeadID);

                retValue = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                {
                    _errorlog.WriteErrorLog(ex.ToString());
                }
            }
            return retValue;
        }
        public List<DrugCategory> GetDrugCategoryBySearch(string Search)
        {
            List<DrugCategory> lstResult = new List<DrugCategory>();
            try
            {
                string spName = "GetDrugCategoryBySearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                lstResult = SqlMapper.Query<DrugCategory>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<DrugCategory>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int SaveDrugCategory(DrugCategory drugCategory, long Hospitalid)
        {
            int retValue = 0;

            try
            {
                string PH_ItemCatShortCode = drugCategory.PH_ItemCatName.Substring(0, 3);

                string spName = "CreateDrugCategory";
                var param = new DynamicParameters();
                param.Add("@HospitalId", Hospitalid);
                param.Add("@PH_ItemCatName", drugCategory.PH_ItemCatName);
                param.Add("@PH_ItemCatShortCode", PH_ItemCatShortCode);
                param.Add("@PH_ItemCatIsActive", drugCategory.PH_ItemCatIsActive);
                param.Add("@PH_ItemCatHeadID", drugCategory.PH_ItemCatHeadID = "PHARMA");

                object value = SqlMapper.ExecuteScalar<object>(_IdBConnection.Connection(), spName,
               param, commandType: CommandType.StoredProcedure);
                if (value != null)
                {
                    retValue = Convert.ToInt32(value);
                }

            }
            catch (Exception ex)
            {
                {
                    _errorlog.WriteErrorLog(ex.ToString());
                }
            }
            return retValue;
        }
        public int CreateDrugUom(DrugUom DrugUom, long Hospitalid)
        {
            int retValue = 0;
            try
            {
                string spName = "CreateDrugUom";
                var param = new DynamicParameters();
                param.Add("@HospitalId", Hospitalid);
                param.Add("@PH_UOMDESC", DrugUom.PH_UOMDESC);
                param.Add("@PH_ISUOMACTIVE", DrugUom.PH_ISUOMACTIVE);

                retValue = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                {
                    _errorlog.WriteErrorLog(ex.ToString());
                }
            }
            return retValue;
        }

        public int UpdateDrugUom(DrugUom DrugUom)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateDrugUom";
                var param = new DynamicParameters();
                param.Add("@PH_UOMID", DrugUom.PH_UOMID);
                param.Add("@PH_UOMDESC", DrugUom.PH_UOMDESC);
                param.Add("@PH_ISUOMACTIVE", DrugUom.PH_ISUOMACTIVE);

                retvalue = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                {
                    _errorlog.WriteErrorLog(ex.ToString());
                }
            }
            return retvalue;
        }
        public List<SubstanceMaster> GetSubstanceNameBySearch()
        {
            List<SubstanceMaster> lstResult = new List<SubstanceMaster>();
            try
            {
                string spName = "GetSubstanceFormulaBySearch";
                lstResult = SqlMapper.Query<SubstanceMaster>(_IdBConnection.Connection(), spName, null,
                    commandType: CommandType.StoredProcedure).AsList<SubstanceMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SubstanceMaster> GetSubstanceDetailsBySearch(long SubstanceSeqId)
        {
            List<SubstanceMaster> lstResult = new List<SubstanceMaster>();
            try
            {
                string spName = "GetSubstanceDetailsBySearch";
                var param = new DynamicParameters();
                param.Add("@SubstanceSeqId", SubstanceSeqId);
                lstResult = SqlMapper.Query<SubstanceMaster>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<SubstanceMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;


        }
        public long CreateDrugMaster(DrugMaster drugMaster, long Hospitalid)
        {
            bool isResult = false;
            long DrugSeqId = 0;
            //drugMaster.PH_ITEM_DRUG_VAT = drugMaster.PH_ITEM_GST;
            //if (drugMaster.PH_ITEM_DRUG_VAT == "")
            //{
            //    drugMaster.PH_ITEM_DRUG_VAT = null;
            //    drugMaster.PH_ITEM_GST = null;
            //}
            if (drugMaster.PH_ITEM_GST == "" || drugMaster.PH_ITEM_GST == null)
            {
                drugMaster.PH_ITEM_DRUG_VAT = 0;
            }
            else
            {
                drugMaster.PH_ITEM_DRUG_VAT = Convert.ToDecimal(drugMaster.PH_ITEM_GST);
            }

            try
            {
                string spName = "CreateNewDrugMaster";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                param.Add("@PH_ITEM_DRUGNAME_BRAND", drugMaster.PH_ITEM_DRUGNAME_BRAND);
                param.Add("@PH_ITEM_DRUG_GENERIC", drugMaster.PH_ITEM_DRUG_GENERIC);
                param.Add("@PH_ITEM_DRUG_UOM", drugMaster.PH_ITEM_PACKAGE);
                param.Add("@PH_ITEM_PACKAGE", drugMaster.PH_ITEM_PACKAGE);
                param.Add("@PH_ITEM_DRUG_FORM", drugMaster.PH_ITEM_DRUG_FORMId);
                param.Add("@PH_ITEM_DRUG_QTY", drugMaster.PH_ITEM_DRUG_QTY);
                param.Add("@PH_ITEM_DRUG_MIN_QTY", drugMaster.PH_ITEM_DRUG_MIN_QTY);
                param.Add("@PH_ITEM_HSNCODE", drugMaster.PH_ITEM_HSNCODE);
                param.Add("@PH_ITEM_GST", drugMaster.PH_ITEM_GST);
                param.Add("@PH_ITEM_DRUG_VAT", drugMaster.PH_ITEM_DRUG_VAT);
                param.Add("@PH_ITEM_MANUFACTURE", drugMaster.PH_ITEM_MANUFACTURE);
                param.Add("@PH_ITEM_DRUG_CatID", drugMaster.PH_ITEM_DRUG_CatID);
                param.Add("@PH_ITEM_DRUG_CATEGORY", drugMaster.PH_ITEM_DRUG_CATEGORY);
                param.Add("@PH_ITEM_SCHEDULETYPE", drugMaster.PH_ITEM_SCHEDULETYPE);
                param.Add("@PH_ITEM_STRENGTH", drugMaster.PH_ITEM_STRENGTH);
                param.Add("@PH_ITEM_STRENGTH_VALUE", drugMaster.PH_ITEM_STRENGTH_VALUE);
                param.Add("@PH_ITEM_RACK", drugMaster.PH_ITEM_RACK);
                param.Add("@PH_ITEM_NOTES", drugMaster.PH_ITEM_NOTES);
                object retValue = SqlMapper.ExecuteScalar<object>(_IdBConnection.Connection(), spName,
                param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    isResult = true;
                    DrugSeqId = Convert.ToInt64(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return DrugSeqId;
        }
        public long CreateFormulaMapping(SubstanceMapping substanceMapping)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateSubstanceMapiing";
                var param = new DynamicParameters();
                param.Add("@DrugSeqId", substanceMapping.DrugSeqId);
                param.Add("@FormulaSeqId", substanceMapping.FormulaSeqId);
                param.Add("@IsActive", substanceMapping.IsActive = true);
                retvalue = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;

        }
        public List<DrugUom> GetDrugUomsByName(string Name)
        {
            List<DrugUom> lstResult = new List<DrugUom>();
            try
            {
                string spName = "GetDrugUomByName";
                var param = new DynamicParameters();
                param.Add("@Name", Name);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugUom>(spName, param,
                   commandType: CommandType.StoredProcedure).AsList<DrugUom>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<GenericName> GetGenericNameByName(string Name)
        {
            List<GenericName> lstResult = new List<GenericName>();
            try
            {
                string spName = "GetGenericNameByName";
                var param = new DynamicParameters();
                param.Add("@Name", Name);
                lstResult = SqlMapper.Query<GenericName>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<GenericName>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateGenericName(GenericName genericName)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateGenericName";
                var param = new DynamicParameters();
                param.Add("@PH_DRUG_GENERICNAME", genericName.PH_DRUG_GENERICNAME);
                param.Add("@PH_DRUG_GENERIC_ISACTIVE", genericName.PH_DRUG_GENERIC_ISACTIVE);

                retvalue = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public long CreateManufactureMaster(ManufactureMaster manufactureMaster)
        {
            long ManufactureSeqID = 0;
            try
            {
                string spName = "CreateManuFactureMaster";
                var param = new DynamicParameters();
                param.Add("@PH_ManufactureName", manufactureMaster.PH_ManufactureName);
                param.Add("@PH_MANF_Isactive", manufactureMaster.PH_MANF_Isactive);
                param.Add("@PH_MF_ShortCode", manufactureMaster.PH_ManufactureName);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retvalue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retvalue != null)
                    {
                        ManufactureSeqID = Convert.ToInt64(retvalue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return ManufactureSeqID;
        }
        public List<ManufactureMaster> GetManufactureByName(string Name)
        {
            List<ManufactureMaster> lstResult = new List<ManufactureMaster>();
            try
            {
                string spName = "GetManufactureByName";
                var param = new DynamicParameters();
                param.Add("@Name", Name);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ManufactureMaster>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<ManufactureMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ManufactureMaster> GetManufactureBySearch(string Search)
        {
            List<ManufactureMaster> lstResult = new List<ManufactureMaster>();
            try
            {
                string spName = "GetManufactureBySearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                lstResult = SqlMapper.Query<ManufactureMaster>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<ManufactureMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreatesubstanceFormula(SubstanceMaster substanceMaster)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateSubstanceFormulaDetails";
                var param = new DynamicParameters();
                param.Add("@FormulaName", substanceMaster.FormulaName);
                param.Add("@IsActive", substanceMaster.IsActive = true);


                retvalue = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public List<DrugMaster> GetDrugMasterDetailsByHospitalID(long Hospitalid)
        {
            List<DrugMaster> lstresult = new List<DrugMaster>();
            try
            {
                string spName = "GetDrugMasterDetailsByHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalId", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<DrugMaster>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<DrugMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<DrugMaster> GetDrugMasterDetailsByDrugCode(long PH_ITEM_DrugCode)
        {
            List<DrugMaster> lstresult = new List<DrugMaster>();
            try
            {
                string spName = "GetDrugMasterDetailsByDrugCode";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_DrugCode", PH_ITEM_DrugCode);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<DrugMaster>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<DrugMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<SubstanceMapping> GetSubstanceMappingByCodeId(long PH_ITEM_DrugCode)
        {
            List<SubstanceMapping> lstresult = new List<SubstanceMapping>();
            try
            {
                string spName = "GetDrugMappingByCodeId";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_DrugCode", PH_ITEM_DrugCode);
                lstresult = SqlMapper.Query<SubstanceMapping>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<SubstanceMapping>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public long UpdateDrugMaster(DrugMaster drugMaster)
        {
            bool isResult = false;
            long DrugSeqId = 0;
            long retValue = 0;
            //drugMaster.PH_ITEM_DRUG_VAT = drugMaster.PH_ITEM_GST;
            //if (drugMaster.PH_ITEM_DRUG_VAT == "")
            //{
            //    drugMaster.PH_ITEM_DRUG_VAT = null;
            //    drugMaster.PH_ITEM_GST = null;
            //}
            if (drugMaster.PH_ITEM_GST == "" || drugMaster.PH_ITEM_GST == null)
            {
                drugMaster.PH_ITEM_DRUG_VAT = 0;
            }
            else
            {
                drugMaster.PH_ITEM_DRUG_VAT = Convert.ToDecimal(drugMaster.PH_ITEM_GST);
            }

            try
            {
                string spName = "UpdateDrugMaster";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_DrugCode", drugMaster.PH_ITEM_DrugCode);
                param.Add("@PH_ITEM_DRUGNAME_BRAND", drugMaster.PH_ITEM_DRUGNAME_BRAND);
                param.Add("@PH_ITEM_DRUG_GENERIC", drugMaster.PH_ITEM_DRUG_GENERIC);
                param.Add("@PH_ITEM_DRUG_UOM", drugMaster.PH_ITEM_PACKAGE);
                param.Add("@PH_ITEM_PACKAGE", drugMaster.PH_ITEM_PACKAGE);
                param.Add("@PH_ITEM_DRUG_FORM", drugMaster.PH_ITEM_DRUG_FORMId);
                param.Add("@PH_ITEM_DRUG_QTY", drugMaster.PH_ITEM_DRUG_QTY);
                param.Add("@PH_ITEM_DRUG_MIN_QTY", drugMaster.PH_ITEM_DRUG_MIN_QTY);
                param.Add("@PH_ITEM_HSNCODE", drugMaster.PH_ITEM_HSNCODE);
                param.Add("@PH_ITEM_GST", drugMaster.PH_ITEM_GST);
                param.Add("@PH_ITEM_DRUG_VAT", drugMaster.PH_ITEM_DRUG_VAT);
                param.Add("@PH_ITEM_MANUFACTURE", drugMaster.PH_ITEM_MANUFACTURE);
                param.Add("@PH_ITEM_DRUG_CatID", drugMaster.PH_ITEM_DRUG_CatID);
                param.Add("@PH_ITEM_DRUG_CATEGORY", drugMaster.PH_ITEM_DRUG_CATEGORY);
                param.Add("@PH_ITEM_SCHEDULETYPE", drugMaster.PH_ITEM_SCHEDULETYPE);
                param.Add("@PH_ITEM_STRENGTH", drugMaster.PH_ITEM_STRENGTH);
                param.Add("@PH_ITEM_STRENGTH_VALUE", drugMaster.PH_ITEM_STRENGTH_VALUE);
                param.Add("@PH_ITEM_RACK", drugMaster.PH_ITEM_RACK);
                param.Add("@PH_ITEM_NOTES", drugMaster.PH_ITEM_NOTES);
                retValue = SqlMapper.Execute(_IdBConnection.Connection(), spName,
                param, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public int DeletesubstanceFormula(long DrugSeqId, long FormulaSeqId)
        {
            int retvalue = 0;
            try
            {
                string spName = "DeleteSubstanceMapping";
                var param = new DynamicParameters();
                param.Add("@DrugSeqId", DrugSeqId);
                param.Add("@FormulaSeqId", FormulaSeqId);



                retvalue = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public long DeleteDrugMasterByDrugCode(long PH_ITEM_DrugCode)
        {
            int retvalue = 0;
            try
            {
                string spName = "DeleteDrugMasterDetailsByDrugCode";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_DrugCode", PH_ITEM_DrugCode);
                retvalue = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        //public List<DrugMaster> GetDrugMasterbySearch(string Search)
        //{
        //    List<DrugMaster> lstResult = new List<DrugMaster>();
        //    try
        //    {
        //        string spName = "GetDrugMasterBySearch";
        //        var param = new DynamicParameters();
        //        param.Add("@Search", Search);
        //        lstResult = SqlMapper.Query<DrugMaster>(_IdBConnection.Connection(), spName, param,
        //            commandType: CommandType.StoredProcedure).AsList<DrugMaster>();
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return lstResult;
        //}

        public int CreateSurgicalDisposable(SurgicalDisposable surgicalDisposable, string CreatedDatetime, long HospitalID)
        {
            int retvalue = 0;
            try
            {
                decimal qty = Convert.ToDecimal(surgicalDisposable.PH_Qty);



                string spName = "CreateSurgicalDisposable";
                var param = new DynamicParameters();
                param.Add("@PH_Name", surgicalDisposable.PH_Name);
                param.Add("@PH_Spec", surgicalDisposable.PH_Spec);
                param.Add("@PH_Package", surgicalDisposable.PH_Package);
                param.Add("@PH_Qty", Convert.ToDecimal(surgicalDisposable.PH_Qty));
                param.Add("@PH_Manufacture", surgicalDisposable.PH_Manufacture);
                param.Add("@PH_BrandName", surgicalDisposable.PH_BrandName);
                param.Add("@PH_HSNCode", surgicalDisposable.PH_HSNCode);
                param.Add("@PH_Rack", surgicalDisposable.PH_Rack);
                param.Add("@PH_Gst", surgicalDisposable.PH_Gst);
                param.Add("@PH_Notes", surgicalDisposable.PH_Notes);
                param.Add("@CreatedDatetime", CreatedDatetime);
                param.Add("@IsActive", surgicalDisposable.IsActive = true);
                param.Add("@hospitalId", HospitalID);

                retvalue = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public int UpdateSurgicalDisposable(SurgicalDisposable surgicalDisposable, string modifiedDatetime)
        {
            int retvalue = 0;
            try
            {
                decimal qty = Convert.ToDecimal(surgicalDisposable.PH_Qty);



                string spName = "UpdateSurgicalDisposable";
                var param = new DynamicParameters();
                param.Add("@SeqId", surgicalDisposable.SeqId);
                param.Add("@PH_Name", surgicalDisposable.PH_Name);
                param.Add("@PH_Spec", surgicalDisposable.PH_Spec);
                param.Add("@PH_Package", surgicalDisposable.PH_Package);
                param.Add("@PH_Qty", Convert.ToDecimal(surgicalDisposable.PH_Qty));
                param.Add("@PH_Manufacture", surgicalDisposable.PH_Manufacture);
                param.Add("@PH_BrandName", surgicalDisposable.PH_BrandName);
                param.Add("@PH_HSNCode", surgicalDisposable.PH_HSNCode);
                param.Add("@PH_Rack", surgicalDisposable.PH_Rack);
                param.Add("@PH_Gst", surgicalDisposable.PH_Gst);
                param.Add("@PH_Notes", surgicalDisposable.PH_Notes);
                param.Add("@ModifiedDatetime", modifiedDatetime);


                retvalue = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }

        public List<SurgicalDisposable> GetSurgicalDisposableByHospitalId(long HospitalID)
        {
            List<SurgicalDisposable> lstResult = new List<SurgicalDisposable>();
            try
            {
                string spName = "GetSurgicalDisposableByHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalID);
                lstResult = SqlMapper.Query<SurgicalDisposable>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<SurgicalDisposable>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SurgicalDisposable> GetDisposableBySeqId(long SeqId)
        {
            List<SurgicalDisposable> lstResult = new List<SurgicalDisposable>();
            try
            {
                string spName = "GetSurgicalDisposableBySeqId";
                var param = new DynamicParameters();
                param.Add("@SeqId", SeqId);
                lstResult = SqlMapper.Query<SurgicalDisposable>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<SurgicalDisposable>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateSurgicalInstruments(SurgicalInstruments surgicalInstruments, string CreatedDatetime, long HospitalID)
        {
            int retvalue = 0;
            try
            {


                string spName = "CreateSurgicalInstruments";
                var param = new DynamicParameters();
                param.Add("@PH_Name", surgicalInstruments.PH_Name);
                param.Add("@PH_Model", surgicalInstruments.PH_Model);
                param.Add("@PH_ModelNo", surgicalInstruments.PH_ModelNo);
                param.Add("@PH_Package", surgicalInstruments.PH_Package);
                param.Add("@PH_Qty", surgicalInstruments.PH_Qty);
                param.Add("@PH_Manufacture", surgicalInstruments.PH_Manufacture);
                param.Add("@PH_BrandName", surgicalInstruments.PH_BrandName);
                param.Add("@PH_HSNCode", surgicalInstruments.PH_HSNCode);
                param.Add("@PH_Gst", surgicalInstruments.PH_Gst);
                param.Add("@PH_Notes", surgicalInstruments.PH_Notes);
                param.Add("@PH_Rack", surgicalInstruments.PH_Rack);
                param.Add("@CreatedDatetime", CreatedDatetime);
                param.Add("@IsActive", surgicalInstruments.IsActive = true);
                param.Add("@hospitalId", HospitalID);

                retvalue = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public int UpdateSurgicalInstruments(SurgicalInstruments surgicalInstruments, string modifiedDatetime)
        {
            int retvalue = 0;
            try
            {

                string spName = "UpdateSurgicalInstruments";
                var param = new DynamicParameters();
                param.Add("@SeqId", surgicalInstruments.SeqId);
                param.Add("@PH_Name", surgicalInstruments.PH_Name);
                param.Add("@PH_Model", surgicalInstruments.PH_Model);
                param.Add("@PH_ModelNo", surgicalInstruments.PH_ModelNo);
                param.Add("@PH_Package", surgicalInstruments.PH_Package);
                param.Add("@PH_Qty", surgicalInstruments.PH_Qty);
                param.Add("@PH_Manufacture", surgicalInstruments.PH_Manufacture);
                param.Add("@PH_BrandName", surgicalInstruments.PH_BrandName);
                param.Add("@PH_HSNCode", surgicalInstruments.PH_HSNCode);
                param.Add("@PH_Gst", surgicalInstruments.PH_Gst);
                param.Add("@PH_Notes", surgicalInstruments.PH_Notes);
                param.Add("@PH_Rack", surgicalInstruments.PH_Rack);
                param.Add("@ModifiedDatetime ", modifiedDatetime);


                retvalue = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public List<SurgicalInstruments> GetSurgicalInstrumentsByHospitalId(long HospitalID)
        {
            List<SurgicalInstruments> lstResult = new List<SurgicalInstruments>();
            try
            {
                string spName = "GetSurgicalInstrumentByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalID);
                lstResult = SqlMapper.Query<SurgicalInstruments>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<SurgicalInstruments>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        // Ticket no 425 lab reagent 
        public List<DrugMaster> GetLabReagentByHospitalId(long HospitalID)
        {
            List<DrugMaster> lstResult = new List<DrugMaster>();
            try
            {
                string spName = "GetLabReagentDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalID);
                lstResult = SqlMapper.Query<DrugMaster>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<DrugMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }


        public int CreateLabreagentDrugMaster(DrugMaster drugMaster, string CreatedDatetime, long HospitalID)
        {

            // bool isResult = false;
            //long DrugSeqId = 0;
            int retvalue = 0;

            //if (drugMaster.PH_ITEM_GST == "" || drugMaster.PH_ITEM_GST == null)
            //{
            //    drugMaster.PH_ITEM_DRUG_VAT = 0;
            //}
            //else
            //{
            //    drugMaster.PH_ITEM_DRUG_VAT = Convert.ToDecimal(drugMaster.PH_ITEM_GST);
            //}


            try
            {
                //string spName = "CreateLabreagent1";
                string spName = "CreateLabreagentDrugMaster";
                var param = new DynamicParameters();


                param.Add("@Hospitalid", HospitalID);
                param.Add("@PH_ITEM_DRUGNAME_BRAND", drugMaster.PH_ITEM_DRUGNAME_BRAND);
                param.Add("@PH_BrandName", drugMaster.PH_BrandName);
                param.Add("@PH_ITEM_DRUG_UOM", drugMaster.PH_ITEM_DRUG_UOM);
                param.Add("@PH_ITEM_PACKAGE", drugMaster.PH_ITEM_PACKAGE);
                param.Add("@PH_ITEM_DRUG_QTY", drugMaster.PH_ITEM_DRUG_QTY);
                param.Add("@PH_ITEM_HSNCODE", drugMaster.PH_ITEM_HSNCODE);
                param.Add("@PH_ITEM_GST", drugMaster.PH_ITEM_GST);
                param.Add("@PH_ITEM_DRUG_VAT", drugMaster.PH_ITEM_DRUG_VAT);
                param.Add("@PH_ITEM_MANUFACTURE", drugMaster.PH_ITEM_MANUFACTURE);
                param.Add("@PH_ITEM_RACK", drugMaster.PH_ITEM_RACK);
                param.Add("@PH_ITEM_NOTES", drugMaster.PH_ITEM_NOTES);
                param.Add("@PH_ITEM_ISACTIVE", drugMaster.PH_ITEM_ISACTIVE);
                param.Add("@IsReagent", drugMaster.IsReagent);
                param.Add("@PH_ITEM_NOTES", drugMaster.PH_ITEM_NOTES);
                param.Add("@CreatedDatetime", CreatedDatetime);
                param.Add("@PH_ITEM_ISACTIVE", drugMaster.PH_ITEM_ISACTIVE = true);
                // param.Add("@PH_UOM", drugMaster.PH_UOM);

                retvalue = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }

        //Ticket no 425 update labreaget code

        public int UpdateLabReagent(DrugMaster drugMaster, string modifiedDatetime, long HospitalID)
        {
            bool isResult = false;
            int DrugSeqId = 0;
            int retValue = 0;
            //drugMaster.PH_ITEM_DRUG_VAT = drugMaster.PH_ITEM_GST;
            //if (drugMaster.PH_ITEM_DRUG_VAT == "")
            //{
            //    drugMaster.PH_ITEM_DRUG_VAT = null;
            //    drugMaster.PH_ITEM_GST = null;
            //}

            try
            {
                string spName = "UpdateByLabReagent";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_DrugCode", drugMaster.PH_ITEM_DrugCode);
                param.Add("@Hospitalid", HospitalID);
                param.Add("@PH_ITEM_DRUGNAME_BRAND", drugMaster.PH_ITEM_DRUGNAME_BRAND);
                param.Add("@PH_BrandName", drugMaster.PH_BrandName);
                param.Add("@PH_ITEM_DRUG_UOM", drugMaster.PH_ITEM_DRUG_UOM);
                param.Add("@PH_ITEM_PACKAGE", drugMaster.PH_ITEM_PACKAGE);
                param.Add("@PH_ITEM_DRUG_QTY", drugMaster.PH_ITEM_DRUG_QTY);
                param.Add("@PH_ITEM_HSNCODE", drugMaster.PH_ITEM_HSNCODE);
                param.Add("@PH_ITEM_GST", drugMaster.PH_ITEM_GST);
                param.Add("@PH_ITEM_DRUG_VAT", drugMaster.PH_ITEM_DRUG_VAT);
                param.Add("@PH_ITEM_MANUFACTURE", drugMaster.PH_ITEM_MANUFACTURE);
                param.Add("@PH_ITEM_RACK", drugMaster.PH_ITEM_RACK);
                param.Add("@PH_ITEM_NOTES", drugMaster.PH_ITEM_NOTES);
                param.Add("@PH_ITEM_ISACTIVE", drugMaster.PH_ITEM_ISACTIVE);
                param.Add("@IsReagent", drugMaster.IsReagent);
                param.Add("@PH_ITEM_NOTES", drugMaster.PH_ITEM_NOTES);
                param.Add("@ModifiedDatetime ", modifiedDatetime);
                param.Add("@PH_ITEM_ISACTIVE", drugMaster.PH_ITEM_ISACTIVE = true);
                retValue = SqlMapper.Execute(_IdBConnection.Connection(), spName,
                param, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        //Ticket no 425 Labreagent loading page

        // public List<DrugMaster> GetLabReagentBySeqId(long SeqId)
        public List<DrugMaster> GetLabReagentBySeqId(long seqId)
        {
            List<DrugMaster> lstResult = new List<DrugMaster>();
            try
            {
                string spName = "GetLabReagentByDrugCode";
                var param = new DynamicParameters();
                param.Add("@SeqId", seqId);
                lstResult = SqlMapper.Query<DrugMaster>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<DrugMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        //Ticket no 425 delete labreagent

        public int DeleteLabReagentBySeqId(long PH_ITEM_DrugCode)
        {
            int i = 0;
            try
            {
                string spName = "DeleteLabReagentByDrugCode";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_DrugCode", PH_ITEM_DrugCode);
                i = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return i;
        }

        //Ticket no 425 labreagent search

        public List<DrugMaster> GetSLabReagentBySearch(string Search, string Search1, string ItemMaster, long HospitalId)
        {
            List<DrugMaster> lstResult = new List<DrugMaster>();
            try
            {

                string spName = "GetItemDeatilsBySearch";
                var param = new DynamicParameters();
                param.Add("@ItemName", ItemMaster);
                param.Add("@Search", Search);
                param.Add("@Search1", Search1);
                param.Add("@HospitalId", HospitalId);

                lstResult = SqlMapper.Query<DrugMaster>(_IdBConnection.Connection(), spName, param,
                     commandType: CommandType.StoredProcedure).AsList<DrugMaster>();
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }

        //Ticket no 425 labreagent master exit data

        public List<DrugMaster> GetExistLabReagentByHospitalId(long Hospitalid, int DrugCode, string Reagentname)
        {
            List<DrugMaster> lstResult = new List<DrugMaster>();
            try
            {
                string spName = "GetExistLabReagentByHospitalId";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_DRUGNAME_BRAND", Reagentname);
                //param.Add("@PH_ITEM_DRUG_CATEGORY", drugCategory);
                //param.Add("@PH_ITEM_STRENGTH", Strength);
                param.Add("@HospitalId", Hospitalid);
                param.Add("@PH_ITEM_DrugCode", DrugCode);

                lstResult = SqlMapper.Query<DrugMaster>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<DrugMaster>();

            }
            catch (Exception ex)
            {
                {
                    _errorlog.WriteErrorLog(ex.ToString());
                }
            }
            return lstResult;
        }

        public List<SurgicalInstruments> GetInstrumentsBySeqId(long SeqId)
        {
            List<SurgicalInstruments> lstResult = new List<SurgicalInstruments>();
            try
            {
                string spName = "GetSurgicalInstrumentsBySeqId";
                var param = new DynamicParameters();
                param.Add("@SeqId", SeqId);
                lstResult = SqlMapper.Query<SurgicalInstruments>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<SurgicalInstruments>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateSurgicalOthers(SurgicalOthers surgicalOthers, string CreatedDatetime, long HospitalID)
        {
            int retvalue = 0;
            try
            {

                string spName = "CreateSurgicalOthers";
                var param = new DynamicParameters();
                param.Add("@PH_Name", surgicalOthers.PH_Name);
                param.Add("@PH_Package", surgicalOthers.PH_Package);
                param.Add("@PH_Qty", surgicalOthers.PH_Qty);
                param.Add("@PH_Manufacture", surgicalOthers.PH_Manufacture);
                param.Add("@PH_BrandName", surgicalOthers.PH_BrandName);
                param.Add("@PH_HSNCode", surgicalOthers.PH_HSNCode);
                param.Add("@PH_Gst", surgicalOthers.PH_Gst);
                param.Add("@PH_Notes", surgicalOthers.PH_Notes);
                param.Add("@PH_Rack", surgicalOthers.PH_Rack);
                param.Add("@CreatedDatetime", CreatedDatetime);
                param.Add("@IsActive", surgicalOthers.IsActive = true);
                param.Add("@hospitalId", HospitalID);

                retvalue = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public int UpdateSurgicalOthers(SurgicalOthers surgicalOthers, string modifiedDatetime)
        {
            int retvalue = 0;
            try
            {

                string spName = "UpdateSurgicalOthers";
                var param = new DynamicParameters();
                param.Add("@SeqId", surgicalOthers.SeqId);
                param.Add("@PH_Name", surgicalOthers.PH_Name);
                param.Add("@PH_Package", surgicalOthers.PH_Package);
                param.Add("@PH_Qty", surgicalOthers.PH_Qty);
                param.Add("@PH_Manufacture", surgicalOthers.PH_Manufacture);
                param.Add("@PH_BrandName", surgicalOthers.PH_BrandName);
                param.Add("@PH_HSNCode", surgicalOthers.PH_HSNCode);
                param.Add("@PH_Gst", surgicalOthers.PH_Gst);
                param.Add("@PH_Notes", surgicalOthers.PH_Notes);
                param.Add("@PH_Rack", surgicalOthers.PH_Rack);
                param.Add("@ModifiedDatetime ", modifiedDatetime);

                retvalue = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public List<SurgicalOthers> GetSurgicalOthersByHospitalId(long HospitalID)
        {
            List<SurgicalOthers> lstResult = new List<SurgicalOthers>();
            try
            {
                string spName = "GetSurgicalOthersByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalID);
                lstResult = SqlMapper.Query<SurgicalOthers>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<SurgicalOthers>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SurgicalOthers> GetOthersBySeqId(long SeqId)
        {
            List<SurgicalOthers> lstResult = new List<SurgicalOthers>();
            try
            {
                string spName = "GetSurgicalOthersBySeqId";
                var param = new DynamicParameters();
                param.Add("@SeqId", SeqId);
                lstResult = SqlMapper.Query<SurgicalOthers>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<SurgicalOthers>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int DeleteSurgicalDisposableBySeqId(long SeqId)
        {
            int i = 0;
            try
            {
                string spName = "DeleteSurgicalDisposableBySeqId";
                var param = new DynamicParameters();
                param.Add("@SeqId", SeqId);
                i = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return i;
        }
        public int DeleteSurgicalInstrumentsBySeqId(long SeqId)
        {
            int i = 0;
            try
            {
                string spName = "DeleteSurgicalInstrumentsBySeqId";
                var param = new DynamicParameters();
                param.Add("@SeqId", SeqId);
                i = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return i;
        }
        public int DeleteSurgicalOthersBySeqId(long SeqId)
        {
            int i = 0;
            try
            {
                string spName = "DeleteSurgicalOthersBySeqId";
                var param = new DynamicParameters();
                param.Add("@SeqId", SeqId);
                i = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return i;
        }
        public List<DrugMaster> GetDrugMasterBySearch(string Search, string Search1, string ItemMaster, long HospitalId)
        {
            List<DrugMaster> lstResult = new List<DrugMaster>();
            {
                try
                {
                    string spName = "GetItemDeatilsBySearch";
                    var param = new DynamicParameters();
                    param.Add("@ItemName", ItemMaster);
                    param.Add("@Search", Search);
                    param.Add("@Search1", Search1);
                    param.Add("@HospitalId", HospitalId);

                    lstResult = SqlMapper.Query<DrugMaster>(_IdBConnection.Connection(), spName, param,
                         commandType: CommandType.StoredProcedure).AsList<DrugMaster>();
                }
                catch (Exception ex)
                {
                    _errorlog.WriteErrorLog(ex.ToString());
                }

                return lstResult;

            }


        }
        public List<SurgicalDisposable> GetSDisposableBySearch(string Search, string Search1, string ItemMaster, long HospitalId)
        {
            List<SurgicalDisposable> lstResult = new List<SurgicalDisposable>();
            try
            {

                string spName = "GetItemDeatilsBySearch";
                var param = new DynamicParameters();
                param.Add("@ItemName", ItemMaster);
                param.Add("@Search", Search);
                param.Add("@Search1", Search1);
                param.Add("@HospitalId", HospitalId);

                lstResult = SqlMapper.Query<SurgicalDisposable>(_IdBConnection.Connection(), spName, param,
                     commandType: CommandType.StoredProcedure).AsList<SurgicalDisposable>();
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<SurgicalInstruments> GetSInstrumentsBySearch(string Search, string Search1, string ItemMaster, long HospitalId)
        {
            List<SurgicalInstruments> lstResult = new List<SurgicalInstruments>();
            try
            {

                string spName = "GetItemDeatilsBySearch";
                var param = new DynamicParameters();
                param.Add("@ItemName", ItemMaster);
                param.Add("@Search", Search);
                param.Add("@Search1", Search1);
                param.Add("@HospitalId", HospitalId);

                lstResult = SqlMapper.Query<SurgicalInstruments>(_IdBConnection.Connection(), spName, param,
                     commandType: CommandType.StoredProcedure).AsList<SurgicalInstruments>();
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<SurgicalOthers> GetSOthersBySearch(string Search, string Search1, string ItemMaster, long HospitalId)
        {
            List<SurgicalOthers> lstResult = new List<SurgicalOthers>();
            try
            {

                string spName = "GetItemDeatilsBySearch";
                var param = new DynamicParameters();
                param.Add("@ItemName", ItemMaster);
                param.Add("@Search", Search);
                param.Add("@Search1", Search1);
                param.Add("@HospitalId", HospitalId);

                lstResult = SqlMapper.Query<SurgicalOthers>(_IdBConnection.Connection(), spName, param,
                     commandType: CommandType.StoredProcedure).AsList<SurgicalOthers>();
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<DrugCategory> GetDrugMasterDetailsByName(string Name)
        {
            List<DrugCategory> lstresult = new List<DrugCategory>();
            try
            {
                string spName = "GetDrugCategoryByName";
                var param = new DynamicParameters();
                param.Add("@Name", Name);
                lstresult = SqlMapper.Query<DrugCategory>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<DrugCategory>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<RackMaster> GetRackMasterDetailsByName(string Name)
        {
            List<RackMaster> lstresult = new List<RackMaster>();
            try
            {
                string spName = "GetRackDetailsByName";
                var param = new DynamicParameters();
                param.Add("@Name", Name);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<RackMaster>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<RackMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<RackMaster> GetRackMasterDetailsBySearch(string Search)
        {
            List<RackMaster> lstresult = new List<RackMaster>();
            try
            {
                string spName = "GetRackDetailsBySearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                lstresult = SqlMapper.Query<RackMaster>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<RackMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public long CreateRackMaster(RackMaster rackMaster, long Hospitalid)
        {
            long retValue = 0;
            try
            {
                string spName = "CreateNewRackMaster";
                var param = new DynamicParameters();
                param.Add("@HospitalId", Hospitalid);
                param.Add("@PH_Rack_Name", rackMaster.PH_Rack_Name);
                param.Add("@PH_Rack_IsActive", rackMaster.PH_Rack_IsActive);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                {
                    _errorlog.WriteErrorLog(ex.ToString());
                }
            }
            return retValue;
        }
        public List<DrugForm> GetDrugFormDetailsByName(string Name)
        {
            List<DrugForm> lstresult = new List<DrugForm>();
            try
            {
                string spName = "GetDrugFormByName";
                var param = new DynamicParameters();
                param.Add("@Name", Name);
                lstresult = SqlMapper.Query<DrugForm>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<DrugForm>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<DrugForm> GetDrugFormDetailsBySearch(string Search)
        {
            List<DrugForm> lstresult = new List<DrugForm>();
            try
            {
                string spName = "GetDrugFormBySearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                lstresult = SqlMapper.Query<DrugForm>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<DrugForm>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public long CreateDrugForm(DrugForm drugForm, long Hospitalid)
        {
            long retValue = 0;
            try
            {
                string spName = "CreateNewDrugForm";
                var param = new DynamicParameters();
                param.Add("@HospitalId", Hospitalid);
                param.Add("@PH_DrugFormName", drugForm.PH_DrugFormName);
                param.Add("@PH_IsActive", drugForm.PH_IsActive);

                object value = SqlMapper.ExecuteScalar<object>(_IdBConnection.Connection(), spName,
               param, commandType: CommandType.StoredProcedure);
                if (value != null)
                {
                    retValue = Convert.ToInt64(value);
                }

            }
            catch (Exception ex)
            {
                {
                    _errorlog.WriteErrorLog(ex.ToString());
                }
            }
            return retValue;
        }

        public List<DrugMaster> GetExistDrugData(string DrugName, string drugCategory, string Strength, long Hospitalid, int DrugCode)
        {
            List<DrugMaster> lstResult = new List<DrugMaster>();
            try
            {
                string spName = "GetExistDrugDataByHospitalId";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_DRUGNAME_BRAND", DrugName);
                param.Add("@PH_ITEM_DRUG_CATEGORY", drugCategory);
                param.Add("@PH_ITEM_STRENGTH", Strength);
                param.Add("@HospitalId", Hospitalid);
                param.Add("@PH_ITEM_DrugCode", DrugCode);

                lstResult = SqlMapper.Query<DrugMaster>(_IdBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<DrugMaster>();

            }
            catch (Exception ex)
            {
                {
                    _errorlog.WriteErrorLog(ex.ToString());
                }
            }
            return lstResult;
        }
        #region Habib
        public List<ItemCategoryMaster> GetItemCategoryList()
        {
            List<ItemCategoryMaster> lstresult = new List<ItemCategoryMaster>();
            try
            {
                string SpName = "GetItemCategoryList";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<ItemCategoryMaster>(SpName, null, commandType: CommandType.StoredProcedure).AsList<ItemCategoryMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        public List<ScheduleTypeMaster> GetScheduleTypeList(long HospitalId)
        {
            List<ScheduleTypeMaster> lstResult = new List<ScheduleTypeMaster>();
            try
            {
                string SpName = "GetScheduleTypeList";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ScheduleTypeMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<ScheduleTypeMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetScheduleTypeList " + ex.ToString());
            }

            return lstResult;
        }
        #endregion

        #region Habib CurrentStock_Update Migration
        public List<DrugMaster> GetAllDrugListByHospitalId(long HospitalId)
        {
            List<DrugMaster> lstResult = new List<DrugMaster>();
            try
            {
                string SpName = "GetAllDrugListByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DrugMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DrugMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public bool UpdateCurrentStockWithDrugCode(long DrugCode, long OldDrugCode, long HospitalId)
        {
            try
            {
                string SpName = "UpdateCurrentStockWithDrugCode";
                var param = new DynamicParameters();
                param.Add("@DrugCode", DrugCode);
                param.Add("@OldDrugCode", OldDrugCode);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    int retValue = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue > 0)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return false;
        }
        public bool UpdateDrugMaster_WithDrugCategory(long DrugCatId, long OldDrugCatId, long HospitalId)
        {
            try
            {
                string SpName = "UpdateDrugMaster_WithDrugCategory";
                var param = new DynamicParameters();
                param.Add("@DrugCatId", DrugCatId);
                param.Add("@OldDrugCatId", OldDrugCatId);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    int retValue = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue > 0)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return false;
        }
        #endregion
    }
}


