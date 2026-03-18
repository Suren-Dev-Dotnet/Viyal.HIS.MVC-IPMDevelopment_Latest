using System;
using System.Collections.Generic;
using System.Text;
using BizLayer.Domain;

namespace BizLayer.Interface
{
  public  interface IDashBoardRepo
    {
        List<DashBoardInfo> GetTotalRevenueByHospitalId(long HospitalID, long ClinicID);//add new clinic base);
        List<DashBoardInfo> GetTotalIPRevenueByHospitalId(long HospitalID, long ClinicID);//add new clinic base);
        List<DashBoardInfo> GetTotalOPRevenueDetailsByHospitalId(long HospitalID, long ClinicID);//add new clinic base
        List<DashBoardInfo> GetTotalIPRevenueDetailsByHospitalId(long HospitalID, long ClinicID);//add new clinic base
        List<DashBoardInfo> GetIPTotalOrderByHospitalId(long HospitalID, long ClinicID);//add new clinic base
        List<DashBoardInfo> GetOPIPPatientCountByHospitalId(long HospitalID, long ClinicID);//add new clinic base
        List<DashBoardInfo> GetOPPatientsTodayVisitTypeByHospitalId(long HospitalID, long ClinicID);//add new clinic base
        List<DashBoardInfo> GetOPPatientsYearVisitTypeByHospitalId(long HospitalID, long ClinicID);//add new clinic base
        List<DashBoardInfo> GetOPPatientsPDayVisitTypeByHospitalId(long HospitalID, long ClinicID);//add new clinic base
        List<DashBoardInfo> GetIPAdmissionCountBYHospitalId(long HospitalID, long ClinicID);//add new clinic base
        List<DashBoardInfo> GetIPDischargeCountBYHospitalId(long HospitalID, long ClinicID);//add new clinic base
        List<DashBoardInfo> GetIPTotalBedCountBYHospitalID(long HospitalID, long ClinicID);//add new clinic base
        List<DashBoardInfo> GetIPBedCountBYHospitalID(long HospitalID, long ClinicID);//add new clinic base
        List<DashBoardInfo> GetTotalRecivableAmountByHospitalId(long HospitalID, long ClinicID);//add new clinic base
        List<DashBoardInfo> GetOPRecivableAmountDetailsByHospitalId(long HospitalID, long ClinicID);//add new clinic base
        List<DashBoardInfo> GetIPRecivableAmountDetailsByHospitalId(long HospitalID, long ClinicID);//add new clinic base
        List<DashBoardInfo> GetCompanyRecivableAmountDetailsByHospitalId(long HospitalID, long ClinicID);//add new clinic base
        List<DashBoardInfo> GetIPYearTotalOrderList(long HospitalID, long ClinicID);//add new clinic base
        List<DashBoardInfo> GetIPYearTotalAdvanceByHospitalId(long HospitalID, long ClinicID);//add new clinic base
        List<DashBoardInfo> GetOPPatientsWeekVisitTypeByHospitalId(long HospitalID);

        List<DashBoardInfo> GetTotalActiveBedsByHospitalId(long HospitalID);
        List<DashBoardInfo> GetTotalOccupiedBedsByHospitalID(long HospitalID);
        List<DashBoardInfo> GetPurchaseValueByHospitalId(long HospitalID);
        List<DashBoardInfo> GetStockValueByHospitalId(long HospitalID);
        List<DashBoardInfo> GetPharmacyRevenueByHospitalId(long HospitalID);

        List<DashBoardInfo> GetIPTotalOrderBedValueByHospitalId(long HospitalID, long ClinicID);//add new clinic base
    }
}
