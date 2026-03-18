using PharmacyBizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Interface
{
    public interface IOpeningStockRepo
    {
        List<OpeningStockMaster> GetProductListByCategory(long CategoryId,long HospitalId,string Search,int StoreId);
        long CreateNewOpeningBalance(OpeningStockMaster openingStockMaster);
        long CreateNewDraftOpeningStock(DraftOpeningStockHdr openingStockHdr);
        long CreateNewDraftOpeningStockDtl(DraftOpeningStockDtl draftOpeningStockDtl);
        DraftOpeningStockHdr GetDraftHeaderByItemCat_StoreId(int ItemCatId, int StoreId);
        List<DraftOpeningStockDtl> GetDraftDetailsByItemCat_StoreId(int ItemCatId, int StoreId, string Search);
        long DeleteDraftHeaderById(DraftOpeningStockHdr draftOpeningStockHdr);
        long DeleteDraftDetailByHeaderId(DraftOpeningStockDtl draftOpeningStockDtl);
        DraftOpeningStockDtl GetDraftDetailsByDrugCode(int ItemCatId, int StoreId, int DrugCode);
        long UpdateDraftOpeningStockDtl(DraftOpeningStockDtl draftOpeningStockDtl);
        DraftOpeningStockDtl GetDraftDetailsByDrugCodeAndBatch(int ItemCatId, int StoreId, int DrugCode, string BatchNo);
        long CreateNewInstrument_OPBalance(InstrumentOpeningStock instrumentOpeningStock);
    }
}
