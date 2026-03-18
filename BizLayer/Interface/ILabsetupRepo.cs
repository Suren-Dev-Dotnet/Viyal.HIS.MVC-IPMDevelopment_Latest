using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using BizLayer.Domain;

namespace BizLayer.Interface
{
    public interface ILabsetupRepo
    {
        List<ServiceCategory> GetAllServiceCategory(long HospitalID);

       

        //List<TestTypes> GetAllTestTypes(long HospitalID);
        //List<LabSetupTypes> GetAllLabSetupTypes(long HospitalID);
        //List<UnitTypes> GetAllLabUnitTypes(long HospitalID);
        //List<DepartmentMaster> GetAllLabDepartmentTypes(long HospitalID);
        //List<SpecimenMaster> GetAllSpecimen(long HospitalID);
        //List<ContainerMaster> GetAllContainer(long HospitalID);
        //List<GenderMaster> GetAllGender(long HospitalID);
        //List<SampleRunMaster> GetAllCenter(long HospitalID);
        //List<MachineMaster> GetAllMachine(long HospitalID);

       
        int CreateNewServiceCategory(ServiceCategory serviceCategory);
        long IsServiceCategoryExists(string CategoryName, long HospitalId);

        List<OTSRoleName> GetAllRoleName(long HospitalID); 
        List<OTSLogin> OTSRoleNameuserdetails(long Userseqid);
        int CreateNewOTSRoleName(OTSRoleName OTSRoleName); 
        long OTSRoleNameExists(string RoleName, long HospitalId);

        List<LISLabSetupTypesInfo> GetAllLabSetupTypes(long HospitalID);
        List<TestPropertyInfo> GetAllTestPropertyByHospital(long HospitalID);
        List<LabUnitTypesInfo> GetAllLabUnitTypes(long HospitalID);
        List<SpecimenInfo> GetAllSpecimen(long HospitalID);
        List<TubecontainerInfo> GetAllContainer(long HospitalID);
        List<GenderMaster> GetAllGender();
        List<SampleRunCenterInfo> GetAllSampleRunCenter();
        List<MachineMaster> GetAllMachine(long HospitalID);
        List<ProfileMaster> GetAllProfile(long HospitalID, string Search);
        List<DepartmentMaster> GetAllLabDepartmentTypes(long HospitalID);
        List<LISServiceUom> GetAllServiceUom(long HospitalID);
        int CreateNewProperty(TestPropertyInfo testPropertyInfo);
        long IsLISTestPropertyExists(string PropertyName, long HospitalId);
        int CreateLabUnits(LabUnitTypesInfo labUnitTypesInfo);
        long IsLISTestUnitExists(string Unit, long HospitalId);
        long IsLISServiceUomExists(string Unit, long HospitalId);
        int CreateNewSpecimen(SpecimenInfo specimenInfo);
        long IsSpecimenNameExists(string SpecimenName, long HospitalId);
        int CreateNewTubeContainer(TubecontainerInfo tubecontainerInfo);
        long IsTubeContainerExists(string TubeName, long HospitalId);
        long CreateNewTestMaster(TestInfo testInfo);
        int CreateNewTestParameterRate(TestRateInfo testRateInfo);
        long IsServiceNameExists(string TestName, long HospitalId);
        List<string> TestNameFreeSearch(string SearchTearm, long HospitalID);
        List<string> TestAliasNamesFreeSearch(string SearchTearm, long HospitalID, string ServiceName);
        List<string> TestShortCodeFreeSearch(string SearchTearm, long HospitalID, string ServiceName);
        int CreateNewLisTestUOM(TestUom testUom);
        long IsTestUomExists(string TestUom, long HospitalId);
        List<TestUom> GetTestUomByHospital(long HospitalID);
        List<TestView> GetAllServiceMasterByHospitalID(long HospitalID, string ServiceName);
        List<TestView> GetTestDeatilsByTestId(long TestId);
        int UpdateTestMaster(TestInfo testInfo);
        int UpdateTestRate(decimal OpRate, decimal IpRate, long TestID, decimal RefAmt, decimal PreAmt, decimal HospitalAmt);
        int UpdateTestMasterByDisplayName(TestInfo testInfo);
        List<TestView> GetAllServiceMasterBySearch(long HospitalID, string Search, string Service);
        List<TestView> GetTestDeatilsByDisplayName(string DisplayName);
        List<ModalityMasterInfo> GetModalityMasterByHospitalID(long HospitalID, string ServiceName);
        int AddNewModalityMaster(ModalityMasterInfo modalityMasterInfo);
        long IsModalityExists(string Modality, long HospitalId, string ServiceName);
        List<RadiologyProcedureInfo> GetRadiologyProcByHospital(long HospitalID, string ServiceName);
        int CreateNewRadiologyProc(RadiologyProcedureInfo radiologyProcedure);
        long IsRadiologyProcExists(string ProcName, long HospitalId);
        List<string> ServiceFreeSearch(string SearchTearm, long HospitalID, string ServiceName);
        List<DepartmentMaster> GetAllDepartmentTypes(long HospitalID);
        int CreateNewComboMaster(ComboMasterInfo comboMasterInfo);
        int DeleteComboMaster(long Testid);
        List<ComboInfo> GetComboMasterByTestid(long Testid, long HospitalID);
        int CreateNewMethodMaster(MethodInfo methodInfo);
        long IsMethodExists(string MethodName, long HospitalId);
        List<MethodInfo> GetMethodByHospital(long HospitalID);
        string GetContainerMappingColor(int Container, long HospitalId);
        List<PickListTypeMaster> GetPickListTypeMaster();
        #region Abdullah
        List<TestView> GetTestBySearch(string Search, long HospitalID);
        List<TestView> GetTestDetailsByTestID(long TestID);
        List<ReferenceValueMappings> GetReferenceValueByTestID(long TestID, string Gender, long HospitalId);
        int CreateNewReferenceValue(ReferenceValueMappings referenceValueMappings, long HospitalId);
        List<TestView> GetPickListTestNameByHospitalId(long HospitalId, string Search);
        List<PickList> GetPickListByHospitalId(long HospitalId);
        int CreateNewPickListDetails(long Hospitalid, PickList pickList);
        List<PickList> GetPickListDetailsById(long HospitalId, long pickListId);
        int UpdateNewPickListDetails(long Hospitalid, PickList pickList);
        int CreateNewPickListTestMappings(long PickListId, PickList pickList);
        List<PickList> GetPickListNameDetails(long Hospitalid, string Search, string TestId);
        List<PickList> GetPickListNameDetailsByTestID(long Hospitalid, long TestId);
        List<PickList> GetPickListExistsDetails(string Name, string TestId);
        List<PickList> GetPickDetailsBySearch(long Hospitalid, string Search);
        List<TestView> GetPickListTestNameByHospita(long Hospitalid);
        List<ReferenceValueMappings> GetRefDetailsByTestId(long Hospitalid, long TestId, int MachineId);
        List<ReferenceValueMappings> GetRefNewDetailsByWithoutMacID(long Hospitalid, long TestId);
        List<ReferenceValueMappings> GetRefDetailsByRefId(long Hospitalid, long RefId);
        int UpdateReferenceValue(ReferenceValueMappings referenceValueMappings, long HospitalId);
        List<PickList> GetPickListNameDetails(long Hospitalid);
        List<ReferenceValueMappings> GetReferenceRangeByTestId(long HospitalID, long Testid, long MachineId, string Gender);
        List<PackageMaster> GetAllPackage(long HospitalID);
        List<TestParameter> GetAllPackTestList(long HospitalID);
        #endregion

        #region Habib
        List<TestParameter> GetAllTestList(long HospitalID);
        List<TestParameter> GetTestDetailsById(int ProfileId, int TestId, long HospitalId);
        bool SaveFormulaByTestId(CalculatedParamater calculatedParamater);
        int GetProfileIdByTestId(long TestId, long HospitalId);
        bool InsertProfileTest(ProfileTest profileTest);
        bool IsProfileIdExistsInProfileTest(long ProfileId, long HospitalId);
        bool DeleteProfileTestById(int ProfileID, long HospitalId);
        bool UpdateProfileTest(ProfileTest profileTest);
        bool IsCalcExistsByTestId_ProfileID(int ProfileID, int TestId, long HospitalId);
        bool UpdateFormulaByTestId_ProfileId(CalculatedParamater calculatedParamater);
        List<TestParameter> GetProfileTestDetailsById(int ProfileId, long HospitalId);
        List<CalculatedParamater> GetCalcFormulaByTestId_ProfileId(int ProfileId, int TestId, long HospitalId);
        List<CalculatedParamater> GetFormulaByProfileId(int ProfileId, long HospitalId);
        List<ProfileMaster> GetProfileListByHospitalId(long HospitalID, string Search);
        #endregion

        #region TestOrderMapping
        List<DepartmentMaster> GetAllLabDepartment(long HospitalID);
        List<TestView> GetTestOrderlist(long DepartmentID, long HospitalID);
        List<TestView> GetTestOrderlistByDepartment(long DepartmentID, long HospitalID);
        int UpdateTestOrderMapping(int TestID, int TestOrder);
        List<TestView> GetTestOrderlistDtl(int TestID, int TestOrder, long HospitalID);
        List<TestView> GetAllTestOrderBySearch(long HospitalID, string Search);
        List<TestView> GetAllTestOrderByHospital(long HospitalID);
        #endregion

        #region Common Investigation
        List<CommonHISTest> GetAllCommonHISInvestigation();
        long CreateNewTestParameter(CommonHISTest order);
        int CreateNewTestParameterRate(CommonHISTest patHabitDetails);
        int GetTestIdByTestName(string TestName, long HospitalId);
        List<CommonHISTest> GetAllCommonHISInvestigationByTestID(long TestID, long HospitalID);
        int UpdateProfileIdInTestID(long TestID, long HospitalID, int ProfileID);
        #region Habib
        int GetTestIdByDisplayName(string DisplayName, long HospitalId);
        List<ReferenceValueMappings> GetRefDetailsOnlyByTestId(long TestId);
        int IsMachineNameExistsByHospitalId(string MachineName, long HospitalId);
        int InsertNewMachineName(MachineMaster machineMaster);
        List<SpecimenInfo> GetSpecimenDetailsById(int SpecimenId);
        List<TubecontainerInfo> GetContainerDetailsById(int ContainerId);
        int CreateNewDraftCommonTest(DraftCommonTestInfo draftCommonTestInfo);
        long IsDraftCommonTestExists(long Testid, long HospitalId);
        List<DraftCommonTestInfo> GetCommonDraftTestByHospitalID(long HospitalID);
        List<CommonHISTest> GetDraftCommonTestByHospital(long HospitalID);
        List<CommonHISTest> GetDraftCommonTestByHospitalSearch(string SearchTearm);
        int DeleteDrftCommonTestByHospital(long HospitalID);
        #endregion
        #endregion

        #region Package
        List<ServicePackage> GetPackageListByHospitalId(long HospitalID, string Search);
        List<TestParameter> GetPackageTestDetailsById(int PackageId, long HospitalId);
        List<TestParameter> GetPackTestDetailsById(int PackageId, int TestId, long HospitalId);
        long GetOPRate(long PackageId, long HospitalID);
        bool IsPackageIdExistsInPackageTest(long PackageId, long HospitalId);
        bool DeletePackageTestById(int PackageID, long HospitalId);
        bool InsertPackageTest(PackageTest packageTest);
        bool UpdatePackageAmt(int PackageID, long HospitalId, decimal PackageAmt, string DiscountType, decimal DiscountAmt,
            decimal AdjustedAmt, decimal PackageTotAmt, decimal OPPackageAmt, string OPDisType, decimal OPDisAmt, decimal OPAdjAmt);
        List<ServicePackage> GetPackageAmountByHospitalId(long HospitalID, long PackageId);
        #endregion
        #region TestMapping
        List<TestView> GetServicesByHospitalID(long HospitalID);
        List<CorporateMasterDropdown> GetCorporateMasterByHospital(long HospitalID);
        List<CorporateMasterDropdown> GetCorporateMasterSearchByHospital(string Search, long HospitalID);
        int CreateNewCorporateTestMap(CorporateTestMapInfo corporateTestMapInfo);
        long IsCorporateTestExists(long TestId, long CorporateId);
        int UpdateCorporateTestMapbyTestID(CorporateTestMapInfo corporateTestMapInfo);
        List<TestView> GetTestMappingByCompamyID(long HospitalID, long CompanyID);
        int DeleteCorporateService(long CorporateId, long TestId);
        #endregion

        #region Group Test Mapping
        List<TestView> GetTestMappingByGroupId(long GroupId, long HospitalID,long ClinicID);
        #endregion
        int CreateServiceUom(LISServiceUom lisServiceUom);
        int UpdateServiceUom(LISServiceUom lisServiceUom);
        List<TestView> RateServiceFreeSearch(string FreeSearch, long HospitalID);
        List<TestView> GetAllServiceRateByHospitalID(long HospitalID);
        int UpdateOPRateSetupByTestId(RateSetupInfo rateSetupInfo);
        int UpdateIPRateSetupByTestId(RateSetupInfo rateSetupInfo);
        int UpdateIsDoctorOnlyByTestId(int TestId);
        int UpdateRefDoctorByTestId(int TestId);
        List<TestView> GetAllServiceRateByTestId(long HospitalID, int TestID);
        List<TestParameter> GetAllTestListByDeparment(long HospitalID, string Department, string TestSearch);
        List<TestParameter>? GetAllTestListByDeparmentType(int profileId, long hospitalID);
        //Clinc Testmapping
        List<TestView> GetTestMappingByClinicID(long HospitalID, long ClincID);
        int CopyAllTestByClinicID(long HospitalID, long ClincID, int UserseqId);
        int CopyAllTestFromClinic(long HospitalID, long ClincID, long FromClincID, int UserseqId);

        List<LabReagentMapping> GetAllLabReagentWarehouse(long HospitalID);//Ticket no 425
        List<LabReagentMapping> GetBindLabReagentClinicNameandStorename(long ClinicID);  // added by suren for bind the warehouse and clinic in lab reagent mapping screen.

        int GetLabReagentClinicByStorename(long IsReagentWarehouseid, long ClinicID);   // added by suren for update the warehouse id in clinic master.

        List<LabReagentMapping> GetAllTestLabReagentMapping(long WarehouseID, long HospitalID,long ClinicID);//Ticket no 425

        List<LabReagentMapping> GetAllLabReagentByWarehouse(long WarehouseID, long HospitalID,long ClinicID);//Ticket no 425


        List<LabReagentMapping> GetLabReagentmappingBySeqId(long TestId, long ClinicID);//Ticket no 425 labreagent loading page

        int GetSaveLabReagentMapping(LabReagentMapping LabReagentMapping, string CreatedDatetime, long HospitalID,long ClinicID);//Ticket no 425 add 

        List<SurgicalLabReagent1> GetLabReagentNameDrp(long HospitalID);//Ticket no 425 

        List<SurgicalLabReagent1> BindLabReagentNameDrp(long SeqId, long HospitalID);//Ticket no 425

        List<SurgicalLabReagent1> GetLabReagentNameDrp2(long HospitalID);//Ticket no 425 
        List<SurgicalLabReagent1> BindLabReagentNameDrp2(long SeqId, long HospitalID);//Ticket no 425 

        List<SurgicalLabReagent1> BindLabReagentNameDrp3(long SeqId, long HospitalID); //Ticket no 425 

        List<SurgicalLabReagent1> GetLabReagentNameDrp3(long HospitalID);//Ticket no 425 

        List<SurgicalLabReagent1> BindLabReagentUOMvalue(long SeqId, long HospitalID);//Ticket no 425 

        List<SurgicalLabReagent1> BindLabReagentUOMvalue2(long SeqId, long HospitalID);//Ticket no 425 
        List<SurgicalLabReagent1> BindLabReagentUOMvalue3(long SeqId, long HospitalID);//Ticket no 425 

        int GetUpdateLabReagentMapping(LabReagentMapping LabReagentMapping, string modifiedDatetime, long ClinicID);//, long HospitalID);//Ticket no 425

        int DeleteLabReagentmappingBySeqId(int TestId);// long SeqId); //(long SeqId);//Ticket no 425 delete labreaget 
        List<LabReagentMapping> GetReagentmappingBySearch(long Hospitalid, string Search);// ticket no 425 search bar

        int CreateNewStatus(LabReagentMapping LabReagentMapping, long ClinicID);//Ticket no 425 toggle button 
        List<LabReagentMapping> GetReagentStockDetailsbyTestID(long ClinicID, long TestID, long HospitalID, long ReagentName1, long OrderID, long ReagentName2, long ReagentName3, string Batch1, string Batch2, string Batch3);

    }
}
