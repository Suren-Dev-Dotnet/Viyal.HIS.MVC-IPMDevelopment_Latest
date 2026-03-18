using PharmacyBizLayer.Domain;
using System;
using System.Collections.Generic;

namespace PharmacyBizLayer.Interface
{
    public interface IPrescriptionReportRepo
    {
        List<PrescriptionReportInfo> GetPrescriptionReportDetails(String Warehouse, long HospitalId);
        List<PrescriptionReportInfo> GetPrescriptionReportDetailsBySearch(String FromDate, String ToDate, String Warehouse, String PatientType, long HospitalId,long ClinicID);
    }
}

