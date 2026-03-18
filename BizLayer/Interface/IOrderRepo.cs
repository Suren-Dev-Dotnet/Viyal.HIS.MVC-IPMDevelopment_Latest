using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Interface
{
    public interface IOrderRepo
    {

        List<OrderPatient> GetTodayPatients(string StartDatetime, string EndDatetime, long HospitalID, long ClinicID, long StatusID, string Search, int PageIndex, int PageSize, out int RecordCount, long Speciality, long Department);
        List<OrderStatus> GetOrderStatus();
        List<SpecialityMaster> GetAllSpeciality();
        List<DepartmentMaster> GetDepartmentByHospitalID();
        List<OrderTestDetails> GetTestStatusdetails(string OrderId, string HospitalID);
        //List<OrderTestDetails> GetTestStatusdetailsIP(string OrderId, string HospitalID);
        List<OrderPatient> GetTodayPatientsByStatus(string StartDatetime, string EndDatetime, long HospitalID, long StatusID, long ClinicID);
        List<OrderPatient> GetTodayPatientsByRowCount(string StartDatetime, string EndDatetime, long HospitalID, long RowCount, long ClinicID);
        List<OrderPatient> GetTodayPatientsBySearch(string StartDatetime, string EndDatetime, long HospitalID, string Search, long ClinicID, int PageIndex, int PageSize);//SS Add new
        List<OrderCancel> GetTodayOrderCancelPatients(string StartDatetime, string EndDatetime, long HospitalID);
        List<OrderCancel> GetTodayOrderCancelPatientsSearch(string Fromdate, string Todate, string Search, string Days,
            string PatientType, string RowCount, int PageIndex, out int RecordCount, long HospitalID, long ClinicID);
        List<OrderCancel> GetTodayOrderReprintPatients(string StartDatetime, string EndDatetime, long HospitalID, long ClinicID);
        List<OrderCancel> GetTodayOrderReprintPatientsSearch(string Fromdate, string Todate, string Search, string Days,
            string PatientType, string RowCount, long HospitalID, int PageIndex, out int RecordCount, long ClinicID);
        List<MyPatient> GetOrderPatientlist(long OrderID, long HospitalID);
        List<OrderReprint> GetRefundamtforReprint(string Patientid, long OrderID, long HospitalID, long ClinicID);
        List<MyPatient> GetIPPatientlist(string PatientId, long HospitalID);
        bool GetOverallDiscount(long OrderID, long HospitalID, long ClinicID);
        bool GetOverallDiscountPrint(long OrderID, long HospitalID, long ClinicID);
        bool GetCurrentPendingamt(long OrderID, long HospitalID, long ClinicID);
        List<OrderReprint> GetOrderslist(long OrderID, long HospitalID);
        List<DuePatient> GetTodayDuePatients(string StartDatetime, string EndDatetime, string RowCount, int pageIndex, out int RecordCount, long HospitalID, long ClinicID);
        public List<DuePatient> GetTodayDuePatientsSearch(string Fromdate, string Todate, string Search, string Days, string PatientType, string RowCount, int pageIndex, out int RecordCount, long HospitalID, long ClinicID);
        List<RefundPatient> GetTodayRefundPatients(string StartDatetime, string EndDatetime, long HospitalID, long ClinicID, string RowCount, int pageIndex, out int RecordCount);
        List<RefundPatient> GetTodayRefundPatientsSearch(string Fromdate, string Todate, string Search, string Days, string PatientType, string RowCount,int PageIndex,out int RecordCount, long HospitalID, long ClinicID);
        List<TestBinding> GetTestDetails(long HospitalID, long OrderID, string PatientID);
        List<ClinicMaster> GetClinicIsBedCalc(long HospitalID, long ClinicID);
        List<ClinicMaster> GetClinicIsactiveDetails(long HospitalID, long ClinicID);
        List<DueHeader> GetDueOrderslist(long OrderID, long HospitalID);
        List<DueHeader> GetOPDueOrderslist(long OrderID, long HospitalID);
        List<DueHeader> GetIPDueOrderPrintlist(long OrderID, long HospitalID);
        //List<DueHeader> GetIPDueOrderslist(long OrderID, long HospitalID);
        List<DuePatient> GetDuePatients(string StartDate, string EndDate, long HospitalID, long ClinicID, string PatType, string RowCount, int pageIndex, out int RecordCount, string Search);
        List<DuePatient> GetDuePatientsSearch(string StartDate, string EndDate,long HospitalID, string Search, long ClinicID);
        List<IPBillandAdvDtl> GetIpOrderandAdvanceAmtByAdmitID(int AdmintID, long HospitalID);
        List<IPOrderDtl> GetAllIporderDtlbyAdmitID(int AdmintID, long HospitalID);
        List<IPOrderDtl> GetIPOrderDtlByOrderNo(int OrderID);

        #region Raffi
        bool UpdateOrderHeader(OrderHeader order);
        int UpdateOrderDeatils(OrderDetails orderDetails);
        long CheckTestIDExist(long TestID, long OrderID);
        long IPCheckTestIDExist(long TestID, long OrderID);
        int UpdateOrderPayment(OrderPayments orderPayments);
        long CreateNewDueHeader(DueHeader dueHeader);
        long CreateNewDueDetail(DueDetail dueDetail);
        bool UpdateOrderPendngAmt(decimal PendingAmt, long OrderID);
        bool UpdateOrderPendngAmtType(decimal PendingAmt, decimal due_discount, long OrderID, decimal CashReceivedAmt, decimal CreditCardAmt, decimal DebitCardAmt, decimal ThroughBankAmt, decimal ChequeAmt);
        string GetServiceCategory(long TestID, long HospitalID);
        #endregion
        #region OrderEntry Screen
        bool CreateNewOrderHeader(OrderHeader order);
        int CreateNewOrderDeatils(OrderDetails orderDetails);
        int CreateNewOrderPayment(OrderPayments orderPayments);
        List<TestBinding> GetOrderTestBySearch(string SearchTearm, long HospitalID);
        List<TestBinding> GetCorporateOrderTestBySearch(string SearchTearm, long HospitalID);
        List<TestOrderBinding> GetOrderTestByTestID(long TestId, long HospitalID, string Gender);
        List<TestOrderBinding> GetHospitalServiceActive(long TestId, long HospitalID, string Gender);
        List<PatientCurrentPayments> GetOrderDueRefundAmountByPatID(string PatientId);
        List<PackageHeader> GetPackageBySearch(string SearchTearm, long HospitalID);
        List<TestOrderBinding> GetOrderTestByPackageID(long PakckageID, long HospitalID);
        int UpdateAfterOrderCreate(int Staus, int HISOrderID, string VisitID);
        List<TestView> GetTestStatus(long TestID);
        int CreateNewLabOrderDeatils(LaborderDetails orderDetails);
        int CreateNewLandingScreenDeatils(LandingScreen orderDetails);

        int CreateNewNumericResultDeatils(NumericResult orderDetails);

        List<TestView> GetProfileTestDetails(long ProfileID, long HospitalID);
        long GetProfileIDByTestID(long TestID);
        List<TestView> GetPackageTestDetails(long PackageID, long HospitalID);
        bool CheckTestIDExistToday(long TestID, long HospitalID, string StartDate, string EndDate, string PatientID);
        bool CheckTestIDExistTodayIP(long TestID, long HospitalID, string StartDate, string EndDate, string PatientID);
        bool CreateNewIPOrder(IPOrderHeader iPOrder);
        int CreateNewIP_OrderDtl(IPOrderDtl iPOrderDtl);
        int UpdateIP_OrderDtl(IPOrderDtl iPOrderDtl);
        List<AdmissionInfo> GetAdmissionInfoByPatID(string PatientID, long HospitalID);
        List<AdmissionInfo> GetAdmissionInfoByAdmitID(long AdmitID, long HospitalID);
        long GetAdvanceTotalByAdmitID(int AdmitID, long HospitalID);
        long GetIPTotalOrderAmtByAdmitID(int AdmitID, long HospitalID);
        int DeleteOrderByOrderID(int OrderID);
        int UpdateIporderDtlByTransID(IPOrderDtl iPOrderDtl);
        int UpdateIpOrderHdrByOrder(decimal NetAmt, int OrderId);
        int UpdateIporderDtlBy_CshDtlId(IPOrderDtl iPOrderDtl);
        #endregion
        #region Habib
        int UpdateTestCancelDetails(OrderDetails orderDetails, bool IsRefundUpdate);
        int UpdateDueTestCancelDetails(OrderDetails orderDetails, long GroupId, bool IsRefundUpdate);
        int UpdateDueAndRefundAmount(OrderDetails orderDetails);
        int UpdateCancelledTestsInNumericResult(OrderDetails orderDetails, long HospitalID);
        int UpdateLandingScreenForCancelledTests(OrderDetails orderDetails, long HospitalID);
        long UpdateCorporateOrderCancelDetails(long OrderID, long TestID, string CancelReason, long ModifiedBy, string ModifyDt);
        long UpdateCorporateOrderTestCancelDetails(long OrderID, long TestID, string CancelReason, long ModifiedBy, string ModifyDt);

        List<OrderDetails> GetOrderDetails(long OrderId);
        long CreateNewRefund(Refund refund);
        long CreateOrderCancelNewRefund(Refund refund);
        int CreateOrUpdateClinicPin(OrderScreenPin orderScreenPin);
        List<OrderScreenPin> GetPinnedClinic(long UserId);
        List<OrderPatient> GetIPPatients(long HospitalID, long ClinicID, long StatusID, string Search, int PageIndex, int PageSize, out int RecordCount, long Speciality, long Department);
        int UpdateRefundAmountInOrdHeader(long OrderId, decimal RefundCollectedAmt);
        int UpdateDifferenceRefundAmount(long OrderId, decimal RefundCollectedAmt, decimal Amountopay);
        List<OrderHeader> GetOrderHeaderById(long OrderId);
        #endregion
        //List<Refund> GetRefundlist(long OrderID, long HospitalID);
        #region Raffi for Refund
        List<Refund> GetRefundOrderslist(long OrderID, long HospitalID);
        List<Refund> GetCanelledRefundOrderslist(long OrderID, long HospitalID);
        List<Refund> GetIPRefundOrderslist(long OrderID, long HospitalID);
        List<Refund> GetOverallRefundOrderslist(long OrderID, long HospitalID);
        List<Refund> GetIPFinalBillRefundOrderslist(long OrderID, long HospitalID);
        List<RefundPatient> GetRefundPatients(string StartDate, string EndDate, long HospitalID, long ClinicID, string PatType, string RowCount, int pageIndex, out int RecordCount, string Search= null);
        List<RefundPatient> GetRefundPatientsSearch(long HospitalID, string Search, long ClinicID);
        #endregion
        #region Raffi for IPStatement
        List<IPStatementView> GetIPStatementConsolidateView(string PatID, long AdmitID, long HospitalID);
        List<IPStatementView> GetIPStatementDiffConsolidateView(string PatID, long AdmitID, long HospitalID);
        List<IPStatementView> GetIPStatementConsolidateDetail(string PatID, long AdmitID, long HospitalID, int OrderID);
        List<BedDetailsView> GetIPStatementBedDetails(string PatID, long AdmitID, long HospitalID);
        List<BedDetailsView> GetIPStatementNoBedDetails(string PatID, long AdmitID, long HospitalID);
        List<BedDetailsView> GetIPStatementBedDetails_Nongrouped(string PatID, long AdmitID, long HospitalID);
        List<BedDetailsView> GetIPStatementBedDetailsConsolidatedPrint(string PatID, long AdmitID, long HospitalID);
        List<IPStatementView> GetIPStatementServicewiseView(string PatID, long AdmitID, long HospitalID, long ServiceCategoryID);
        List<IPStatementView> GetIPStatementDiffServicewiseView(string PatID, long AdmitID, long HospitalID, long ServiceCategoryID);
        List<IPStatementView> GetIPFinalStatementServicewiseView(string PatID, long AdmitID, long HospitalID, long ServiceCategoryID);
        List<IPStatementView> GetIPFinalDetailedStatementServicewiseView(string PatID, long AdmitID, long HospitalID, long ServiceCategoryID);
        List<IPStatementView> GetIPInsFinalStatementServicewiseView(string PatID, long AdmitID, long HospitalID, long ServiceCategoryID);
        List<IPStatementView> GetIPInsFinalDetailedStatementServicewiseView(string PatID, long AdmitID, long HospitalID, long ServiceCategoryID);
        List<IPStatementView> GetIPFinalDetailedInsuranceStatementServicewiseView(string PatID, long AdmitID, long HospitalID, long ServiceCategoryID);
        List<IPStatementView> GetIPStatementAdvance(string PatID, long AdmitID, long HospitalID);
        List<MyPatient> GetStatementPatientlist(string PatientID, long HospitalID, long AdmitID);
        IPOrderHeader GetIPOrderBy_CshBillNo(long CshBillNo, long HospitalID);
        #endregion


        #region ABdullah
        int CreateNewRadiologyNumericResultDeatils(NumericResult orderDetails);
        int CreateNewRadiologyLandingScreenDeatils(LandingScreen orderDetails);

        #endregion
        #region Referral Order - Habib
        List<TestOrderBinding> GetReferralOrderTestByTestID(long TestId, long HospitalID, string Gender, long ReferredByID);
        #endregion

        List<DueHeader> IsDueVoucherIDExist(string DueVoucherID, long HospitalID);
        List<OrderHeader> IsOPPatOrderIDExist(string PatOrderID, long HospitalID);       
        List<OrderHeader> DuplicateValidation(string OrderPatID, string VisitID, long UserID, string CurrentDateTime, long HospitalID, long ClinicID);
        List<OrderHeader> CorporateDuplicateValidation(long GroupId, long UserID, string CurrentDateTime, long HospitalID, long ClinicID);
        List<OrderHeader> ISPatOrderIDExist(long OrderID, long HospitalID, long ClinicID, string OrderPatID,decimal TotalSum);
        List<IPOrderHeader> IsIPPatOrderIDExist(string PatOrderID, long HospitalID);
        List<Refund> IsRefundVoucherIDExist(string RefundVoucherID, long HospitalID);
        List<TestOrderBinding> GetUnAuthoriseOrderbyID(int OrderID);
        int GetSendToBillOrderByVistID(string VistID);
        List<TestOrderBinding> GetInsuranceTestTestID(long TestId, long HospitalID, string Gender, long ReferredByID, long ClinicID);
        List<TestOrderBinding> GetGroupOrderTestByTestID(long TestId, long HospitalID, string Gender, long GroupId, long ClinicID);
        OrderHeader GetOPOrderIDByIPPatOrderID(string PatOrderID, long HospitalID);
        int ConvertToCompanyIPOrderByAdmitID(IPOrderDtl iPOrderDtl, long HospitalID);
        int ConvertToInsuranceIPOrderByAdmitID(IPOrderDtl iPOrderDtl, long HospitalID);
        List<OrderEditHeader> GetOrderByEdit(string StartDate, string EndDate, long HospitalID, long ClinicID);
        List<OrderEditDtls> GetOrderDtlsByEdit(long OrderID);
        List<OrderEditHeader> GetOrderHdrByEdit(long OrderID);
        int UpdateOrderHdrByID(OrderEditHeader orderEditHeader);
        int UpdateOrderDtlBySeqID(OrderEditDtls orderEditDtls);
        List<OrderReprint> GetCancelledOrderlist(long OrderID, long HospitalID);
        int UpdateOrderPaymentByOrderID(OrderPayments orderPayments);
        List<AdmissionInfo> GetAdmissionInfoByFinalBillAdmitID(int AdmitID, long HospitalID);
        List<IPOrderHeader> GetLastIPOrderByAdmitID(int AdmitID);
        List<IPStatementView> GetInsuranceBedDeatilsByAdmitId(long AdmitId, long HospitalID);
        List<IPStatementView> GetInsurancePatientBedDeatilsByAdmitId(long AdmitId, long HospitalID);
        List<IPStatementView> GetInsuranceBedDeatilsByBedDesc(string BedDesc, long AdmitId, long HospitalID, long BedId);
        List<OrderHeader> GetCorporateOrderHeader(long OrderId, long HospitalID);
        List<OrderHeader> GetCorporateOrderList(string Fromdate, string Todate, string Search, long HospitalID,long ClinicID);
        List<OrderHeader> GetCorporateOrderListDetails(string Fromdate, string Todate, string Search, long HospitalID,long ClinicID);
        void UpdateTestRateInAll(long TestID, decimal Rate);
        //Clinc Mapping
        List<TestOrderBinding> GetClinicRateByTestId(long TestId, long HospitalID, long ClinicID);
        string GetPatOrderID(long OrderID);
        List<IPStatementView> GetIPPharmacybyAdmitID(long AdmitID, long HospitalID);
        List<IPStatementView> GetIPPharmacyDetailsbyAdmitID(long AdmitID, long HospitalID);
        bool CheckIsInsuranceByAdmitID(long AdmitID, long HospitalID);

        List<LaborderDetails> GetTestDetailsForOutsourcedLab(long OrderID, long HospitalID);
        long UpdateDue_VoucherID(long HospitalID, long ClinicID);

        // List<OrderReprint> whatsapp(long OrderID, string PatientID, string PatientName);//Order Reprint Whatsapp

        List<TestView> GetOTTestDetails(string Testname, long HospitalID);
        List<IPStatementView> GetIPManagementDetailsbyPatientID(string PatID, string AdmitID);
        List<IPStatementView> GetIPManagementDetailsbyOrderID(string PatID, string AdmitID,int OrderID);
        List<IPStatementView> GetIPManagementServiceViewByPatientID(string PatID, string AdmitID);
        List<IPStatementView> GetIPManagementServiceDetailsByPatientID(string PatID, string AdmitID,int ServiceID);
       


        List<QueueOrderPatient> GetTodayPatientsQueue(string StartDatetime, string EndDatetime);

        List<OrderHeader> GetOrderDetailsByVisit(string VisitID, string OrderPatID, long HospitalId, long ClinicID);


        
    }
}