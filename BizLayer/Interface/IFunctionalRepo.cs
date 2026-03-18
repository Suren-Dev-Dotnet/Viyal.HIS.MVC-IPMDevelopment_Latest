using System;
using System.Collections.Generic;
using System.Text;
using BizLayer.Domain;

namespace BizLayer.Interface
{
    public interface IFunctionalRepo
    {
        int CreateNewFunctionalStatus(FunctionalStatusMaster functionalStatus);
        List<FunctionalStatusMaster> GetAllFunctionalStatus(long HospitalId);
        bool AddNewFunPicLstHdr(FunPickListHeader pickListHeader);
        int AddNewFuncationlDtl(FunPickListDetails pickListDetails);
        List<FunPickListDetails> GetFunctionalStatusByPickListName(string DefaultValue, long Hospitalid);
        int DeleteFunPickLstDtl(long HeaderseqID);
    }
}
