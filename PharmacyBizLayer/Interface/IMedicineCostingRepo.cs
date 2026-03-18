using BizLayer.Domain;
using PharmacyBizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Interface
{
    public interface IMedicineCostingRepo
    {
        List<DrugInfo> GetCurrentStockByDrugCodeByCosting(int DrugCode, long HospitalID,long ClinicID);
        List<DrugInfo> GetCurrentStockByDrugandBatchByCosting(int DrugCode,string Batch, long HospitalID, long ClinicID ,string StoreName);
        
        List<DrugInfo> GetLoadMoreCurrentStockByDrugCodeByCosting(int DrugCode, long HospitalID, long ClinicID);
        long CreateNewStockAdjustment(StockAdjustmentHeader adjustmentHeader);
        long CreateNewStockAdjustmentDtl(StockAdjustmentDetails adjustmentDetails);
       long UpdateNewStockAdjustmentDtlForApproval(StockAdjustmentDetails adjustmentDetails); 

        long UpdateCurrentStockCosting(int DrugCode, string CurBatch, string ChBatch, string ExPiry, int Qty, decimal Cost, decimal MRP, string Store, string Remarks,string RefNumber);
        long IsStockAdjustmentExists(int DrugCode, string CurBatch, string Store);
        long UpdateStockAdjustmentHeaderBySeqID(StockAdjustmentHeader adjustmentHeader);
        long DeleteStockadjustmentBySeqID(long SeqID);
        List<StockAdjustmentInfo> GetStockAdjustment(long HospitalId, long ClinicID);
        List<StockAdjustmentInfo> GetStockAdjustmentForApproval(long HospitalId, long ClinicID);
        List<StockAdjustmentInfo> GetStockAdjustmentDetailsByRefNo(long HospitalId, long ClinicID,string RefNo);
        List<StockAdjustmentInfo> GetStockAdjustmentHistoryByDrugCodeAndStore(long HospitalId, long DrugCode, string StoreName, string BatchNo);

        List<StockAdjustmentInfo> IsStockAdjustmentApproved(int DrugCode, string CurBatch, string Store);

        long UpdateIsApproveforStockAdjustmentDetails(int DrugCode,int IsApprove,string ModifiedDatetime,string ModifiedUser,string StoreName,string Status,string BatchNo,string ApproverComments,string RefNumber);

        List<DrugInfo> GetCurrentStockHistoryByDrugCodeByCosting(int DrugCode, long HospitalID, long ClinicID);

        List<DrugFreeSearch> GetDrugFromDrugMasterByclinic(string SearchTearm, long HospitalID,long ClinicID);
        List<DrugFreeSearch> GetDrugFromDrugMasterHistoryByclinic(string SearchTearm, long HospitalID, long ClinicID);
        List<Login> GetUserDetailsForStockAdjustmentByHospitalId(long HospitalID, long ClinicID,long FeatureId);

    }
}
