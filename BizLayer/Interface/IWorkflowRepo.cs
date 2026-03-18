using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Interface
{
    public interface IWorkflowRepo
    {
        List<WorkFlowInfo> GetAllOrderOnWorkflow(long HospitalID, long ClinicID);
        List<WorkFlowInfo> GetAllRadiologyOrderOnWorkflow(long HospitalID, long ClinicID); //add new parameter T_NO_225 Radiologyworkflow home page
        List<WorkFlowInfo> GetAllOrderOnWorkflowByType(long HospitalID, string Type, string fromdate, string todate, long ClinicID);
        List<TestView> GetTestDeatailsByOrderID(long OrderID);
        List<TestView> GetTestDeatailsByOrderID_Unauth(long OrderID);
        List<TestView> GetRadiologyTestDeatailsByOrderID(long OrderID);
        List<TestView> GetRadiologyQueueTestDeatailsByOrderID(long OrderID);
        List<ResultEntryInfo> GetTestByProfileID(int ProfileID, long HospitalID);
        List<ReferenceValueMappings> GetRefRangeByTestId(long Testid, string Gender, string Method);
        List<PickList> GetPickListDetailsByTestId(long HospitalId, long Testid);
        long SaveResultEntry(ResultValues resultValues);
        long UpdateResultEntry(ResultValues resultValues);
        long UpdateRadiologyResultEntry(ResultValues resultValues);
        long UpdateLandingScreenByOrderID(long ReportedCount, long PendingCount, long OrderID, int Userid, long SampleCount);
        long UpdateRadiologyLandingScreenByOrderID(long ReportedCount, long PendingCount, long OrderID, int Userid, long SampleCount);
        List<NumericResult> GetNumericResultByOrderID(long OrderID, long HospitalID);
        List<NumericResult> GetRadiologyNumericResultByOrderID(long OrderID, long HospitalID);
        List<FormulaInfo> GetCalculatedFormaulaByTestAndProfile(long TestId, int ProfileID);
        #region Raffi
        List<Patient> GetAllPatientListsByHospital(long HospitalID);
        List<WorkFlowInfo> GetLabPatientDetails(long HospitalID, WorkflowSearch workflowSearch, long ClinicID);
        List<WorkFlowInfo> GetRadiologyLabPatientDetails(long HospitalID, WorkflowSearch workflowSearch, long ClinicID); //add new parameter T_NO_225 Radiologyworkflow search part page
        List<TestView> GetAllOrderByOrderID(long HospitalID, string OrderID);
        List<TestView> GetAllRadiologyOrderByOrderID(long HospitalID, string OrderID);
        List<TestView> GetProfileTestDetailsByProfileID(long HospitalID, long ProfileID, string OrderID);
        List<TestView> GetPackageTestDetailsByProfileID(long HospitalID, long PackageID, string OrderID);
        List<TestView> GetRadiologyPackageTestDetailsByProfileID(long HospitalID, long PackageID, string OrderID);
        List<TestView> GetPrintTestDeatailsByOrderID(long OrderID);//, long TestId);
        List<TestView> GetRadiologyPrintTestDeatailsByOrderID(long OrderID);
        List<ResultEntryInfo> GetPrintTestByProfileID(int ProfileID, string OrderID, long HospitalID);
        List<Patient> GetPatientDetailsByOrderID(long OrderID, string VisitID);
       //List<LabReagentMapping> GetTestSampleTestWarehouse(long ClinicId);//Ticket no 425
        List<PickList> GetPrintPickListDetailsByTestId(long HospitalId, long Testid, string OrderID);
        List<PickList> GetRadiologyPrintPickListDetailsByTestId(long HospitalId, long Testid, string OrderID);
        List<ResultEntryInfo> GetTestReults(long TestID, long OrderID);
        List<ResultEntryInfo> GetRadiologyTestReults(long TestID, long OrderID);
        List<NumericResult> GetTestStatusByTestID(long TestID, string OrderID);
        List<NumericResult> GetRadiologyTestStatusByTestID(long TestID, string OrderID);
        List<OrderHeader> GetOrderIDList(string Search, long Hospitalid);
        List<OrderHeader> GetEmptyOrderIDList(string Search, long Hospitalid);
        long UpdateLabPrintHeader(bool IsLabHeader, long HospitalID, string ActionName);
        public long CreateFontSize(FontSize FontSizeInfo, long HospitalID, long ClinicID);
        List<FontSizeDtl> GetFontSize(long HospitalID, long ClinicID);
        public long UpdateFontSize(bool IsFontChecked, int Fontsize, long HospitalID, long ClinicID);
        public long CheckIfFontSizeExists(long HospitalID, long ClinicID);
        bool GetPrintLabHeader(long HospitalID);
        #endregion
        long UpdateSampleCollection(int Pending, int Collect, long OrderID, int Userid);
        long UpdateSampleOrder(int Pending, int Collect, long OrderID, int Userid);
        long UpdateRadiologySampleCollection(int Pending, int Collect, long OrderID, int Userid);
        List<string> SearchMethodByText(string FreeText, long HospitalID);
        //long UpdateSampleCollectionInNumericResultProfile(int TestID, long OrderID, int Userid,string ProfileID);
        long UpdateSampleCollectionInNumericResult(int TestID, long OrderID, int Userid);
        long UpdateRadiologySampleCollectionInNumericResult(int TestID, long OrderID, int Userid);
        List<NumericResult> GetNumericResultBySampleCollection(long OrderID, long HospitalID);
        List<NumericResult> GetRadiologyNumericResultBySampleCollection(long OrderID, long HospitalID);
        List<Patient> GetEMailIdByOrderID(string PatientId, long HospitalID);
        //long GetSampleCollectionCount(long OrderID, int LIS_ProfileID);
        long GetSampleCollectionCount(long OrderID);
        long GetLabReportCollectionCount(long OrderID);//ticket no 432

        long GetLabReportpendingCollectionCount(long OrderID);//ticket no 432 -1
        long GetLabsamplecollectionCount(long OrderID);//ticket no 432 -2

        long GetLabReportedCountcollection(long OrderID);//ticket no 432 -3
        long GetSampleOrderCount(long OrderID);
        long GetReportedCount(long OrderID);
        long GetRadiologySampleCollectionCount(long OrderID);
        List<LandingScreen> GetLandingScreenDetailsByOrderId(long OrderID);
        List<LandingScreen> GetRadiologyLandingScreenDetailsByOrderId(long OrderID);
        List<ResultEntryInfo> GetRadiologyTestByPackageID(int PackageID, long HospitalID);
        List<ResultEntryInfo> GetRadiologyTestDeatilsByPackageID(int PackageID, long HospitalID, long OrderId);
        List<ResultEntryInfo> GetTestByPackageID(int PackageID, long HospitalID);
        List<ResultEntryInfo> GetPrintTestByPackageID(int PackageID, string OrderID, long HospitalID);
        List<ResultEntryInfo> GetPrintRadiologyTestByPackageID(int PackageID, string OrderID, long HospitalID);
        List<ClinicMaster> GetClinicDetailsByClinicId(long PatSeqID);
        string GetSMSContentByIdentifier(string Identifier);
        string GetSMSTempID(int MessageID);
        long UpdateMsgInPatient(long PatSeqId, long HospitalID);
        bool GetMessageSent(long PatSeqId, long HospitalID);
        int CreateNewSMSUser(SMSUsers deatils);
        long UpdateBillingDate(long OrderID, string BillingDate, long HospitalID);
        long UpdateCollectionDate(long OrderID, string CollectionDate, long HospitalID);
        long UpdateReportedDate(long OrderID, string ReportedDate, long HospitalID);
        string GetCollectionDate(long OrderID, long HospitalID);
        string GetReportedDate(long OrderID, long HospitalID);
        string GetBillingDate(long OrderID, long HospitalID);
        string GetAdmitDoctorByPatID(string PatientID);
        string GetDoctorNameByVisitID(string VisitID);
        List<Login> GetuserDetailsByHospitalId(long HospitalID, long ClinicID); // Clinic id added for ticket no 293
        List<Login> GetuserDetailsByUserSeqId(long UserId);
        int CreateNewReportingUser(long OrderId, long UserId, long HospitalID);
        int UpdateNewReportingUser(long OrderId, long UserId, long HospitalID);
        List<Login> GetUserDetailsByOrderId(long OrderID);
        string GetBillNoByOrderID(long OrderID);
        string GetLabAdmitDoctorByOrderId(long OrderID);
        int CreateNewLabEditHistory(LabResultEditHistory labResultEditHistory);
        string GetNumericResultByTest(int OrderID, int TestId);
        int UpdateNumericResultEdit(int OrderID, int TestId, int UserId);
        bool CheckIsInteface(int TestId);
        List<LabReagentMapping> GetTestSampleTestWarehouse(long ClinicId);//Ticket no 425
        string GetSampleCollectionByStorename(long ClinicID);

        // string GetStockMovementBySampleCollection(long SeqId);
        List<LabReagentMapping> GetStockMovementBySampleCollection(long SeqId, long ClinicID);//Ticket no 425

        List<SampleCollectionInfo> GetSampleCollectionbyorderid(long OrderID, long HospitalID);
        string GetSampleCollectionByBatchNo(long SeqId, string StoreName, long TestID, long ClinicID);

        long InsertLabOrdersForOutsourcedLab(long TestID, long OrderID);
    }
}
