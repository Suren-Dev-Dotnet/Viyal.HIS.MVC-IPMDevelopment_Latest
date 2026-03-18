using System;
using System.Collections.Generic;
using PharmacyBizLayer.Domain;
using System.Text;


namespace PharmacyBizLayer.Interface
{
    public interface IDrugMastersRepo
    {
        List<DrugUom> GetDrugUomBySearch(string Search);
        List<DrugUom> GetDrugUoms();
        List<DrugUom> GetDrugUomsByName(string Name);
        List<GenericName> GetGenericNameByName(string Name);
        List<GenericName> GetGenericNameBySearch(string Search);
        List<GenericName> GetGenericNameByHospitalId();
        List<DrugCategory> GetDrugCategoryByHospitalId(long Hospitalid);
        int UpdateDrugCategory(DrugCategory drugCategory);
        int SaveDrugCategory(DrugCategory drugCategory, long Hospitalid);
        List<DrugCategory> GetDrugCategoryBySearch(string Search);
        int CreateDrugUom(DrugUom DrugUom, long Hospitalid);
        int UpdateDrugUom(DrugUom DrugUom);
        List<SubstanceMaster> GetSubstanceNameBySearch();
        List<SubstanceMaster> GetSubstanceDetailsBySearch(long SubstanceSeqId);
        long CreateDrugMaster(DrugMaster drugMaster, long Hospitalid);
        long CreateFormulaMapping(SubstanceMapping substanceMapping);
        int CreateGenericName(GenericName genericName);
        long CreateManufactureMaster(ManufactureMaster manufactureMaster);
        List<ManufactureMaster> GetManufactureByName(string Name);
        List<ManufactureMaster> GetManufactureBySearch(string Search);
        int CreatesubstanceFormula(SubstanceMaster substanceMaster);
        int DeletesubstanceFormula(long DrugSeqId, long FormulaSeqId);
        List<DrugMaster> GetDrugMasterDetailsByHospitalID(long Hospitalid);
        List<DrugMaster> GetDrugMasterDetailsByDrugCode(long PH_ITEM_DrugCode);
        List<SubstanceMapping> GetSubstanceMappingByCodeId(long PH_ITEM_DrugCode);
        long UpdateDrugMaster(DrugMaster drugMaster);
        long DeleteDrugMasterByDrugCode(long PH_ITEM_DrugCode);
        //List<DrugMaster> GetDrugMasterbySearch(string Search);
        int CreateSurgicalDisposable(SurgicalDisposable surgicalDisposable, string CreatedDatetime, long HospitalID);
        List<SurgicalDisposable> GetSurgicalDisposableByHospitalId(long HospitalID);
        List<SurgicalDisposable> GetDisposableBySeqId(long SeqId);
        int CreateSurgicalInstruments(SurgicalInstruments surgicalInstruments, string CreatedDatetime, long HospitalID);
        List<SurgicalInstruments> GetSurgicalInstrumentsByHospitalId(long HospitalID);
        List<SurgicalInstruments> GetInstrumentsBySeqId(long SeqId);
        int CreateSurgicalOthers(SurgicalOthers surgicalOthers,string CreatedDatetime, long HospitalID);
        List<SurgicalOthers> GetSurgicalOthersByHospitalId(long HospitalID);
        List<SurgicalOthers> GetOthersBySeqId(long SeqId);
        int DeleteSurgicalInstrumentsBySeqId(long SeqId);
        int DeleteSurgicalOthersBySeqId(long SeqId);
        int DeleteSurgicalDisposableBySeqId(long SeqId);
        int UpdateSurgicalDisposable(SurgicalDisposable surgicalDisposable, string modifiedDatetime);
        int UpdateSurgicalInstruments(SurgicalInstruments surgicalInstruments, string modifiedDatetime);
        int UpdateSurgicalOthers(SurgicalOthers surgicalOthers, string modifiedDatetime);
        List<DrugMaster> GetDrugMasterBySearch(string Search, string Search1, string ItemMaster, long HospitalId);
        List<SurgicalDisposable> GetSDisposableBySearch(string Search, string Search1, string ItemMaster, long HospitalId);
        List<SurgicalInstruments> GetSInstrumentsBySearch(string Search, string Search1, string ItemMaster, long HospitalId);
        List<SurgicalOthers> GetSOthersBySearch(string Search, string Search1, string ItemMaster, long HospitalId);
        List<DrugCategory> GetDrugMasterDetailsByName(string Name);
        List<RackMaster> GetRackMasterDetailsBySearch(string Search);
        List<RackMaster> GetRackMasterDetailsByName(string Name);
        long CreateRackMaster(RackMaster rackMaster , long HospitalId);
        List<DrugForm> GetDrugFormDetailsByName(string Name);
        List<DrugForm> GetDrugFormDetailsBySearch(string Search);
        long CreateDrugForm(DrugForm drugForm, long Hospitalid);
        List<DrugMaster> GetExistDrugData(string DrugName, string drugCategory, string Strength, long Hospitalid,int DrugCode);

        List<DrugMaster> GetLabReagentByHospitalId(long HospitalID);// Add ticket no 425

        int CreateLabreagentDrugMaster(DrugMaster drugMaster, string CreatedDatetime, long HospitalID);//Ticket no 425 add  version 2
        List<DrugMaster> GetLabReagentBySeqId(long seqId);//Ticket no 425 labreagent loading page
        int DeleteLabReagentBySeqId(long PH_ITEM_DrugCode);
        int UpdateLabReagent(DrugMaster drugMaster, string modifiedDatetime, long HospitalID);//Ticket no 425 
        List<DrugMaster> GetSLabReagentBySearch(string Search, string Search1, string ItemMaster, long HospitalId);//Ticket no 425 
        List<DrugMaster> GetExistLabReagentByHospitalId(long Hospitalid, int DrugCode, string Reagentname);//Ticket no 425 exit work


        #region Habib
        List<ItemCategoryMaster> GetItemCategoryList();
        List<ScheduleTypeMaster> GetScheduleTypeList(long HospitalId);
        #endregion

        #region Habib CurrentStock_Update Migration
        List<DrugMaster> GetAllDrugListByHospitalId(long HospitalId);
        bool UpdateCurrentStockWithDrugCode(long DrugCode,long OldDrugCode,long HospitalId);
        bool UpdateDrugMaster_WithDrugCategory(long DrugCatId, long OldDrugCatId, long HospitalId);
        #endregion
    }
}
