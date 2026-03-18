using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using BizLayer.Domain;
namespace BizLayer.Interface
{
    public interface IControlPanelRepo
    {
        List<DoctorControlPanel> GetControlPanelDoctors();
        List<DoctorControlPanel> GetControlPanelDoctorsSearch(string search, string statussearch, string datefrom, string dateto);
        bool ApproveDoctor(long DoctorSeqID, string ApprovedBy);
        List<DoctorMaster> GetDoctorDetails(long Doctorid);
        List<EmailMaster> GetEmailByTitle(string Title);
        bool UpdateProfileRejection(long DoctorID, string Reason, string RejectedBy, string CreatedDatetime);
        List<DoctorPayment> GetDoctorPaymentDetails();
        double GetDoctorPendingAmount(long DoctorSeqID);
        bool UpdateDoctorPaymentDetails(long DoctorSeqID, double PendingAmt, double TotalPaid, double LastPaymentAmt, string LastPayDate);
        bool InsertPaymentHistory(PaymentHistory paymentHistory);
        List<DoctorPayment> GetDoctorPaymentDetailsByDocID(long DoctorSeqID);
        List<LicenceActivation> GetAllPendingLicence();
        List<UserRequirement> GetUserRequirement(long HospitalID);
        List<UserRequirement> GetUserRequirementByLicenceID(long HospitalID, long LicenceID);
        DataSet GetAllMenu();
        List<FeaturesInfo> GetFeaturesByMenus(string MenuList, long RoleId);
        long UpdateLicenceFromControlPanel(LicenceView licenceView);
        int DeleteUserRequirement(long LicenceID);
        bool InsertUserReqLicenceMapping(UserReqLicenceMapping userReqLicenceMapping);
        int CreateNewRole(RoleMasterDetail roleMasterDetail);
        int InsertNewLogin(Login login);
        string GetTerms();
        string GetPrivacyPolicy();
        bool InsertNewTerms(TermsConditions termsConditions);
        bool InsertMenuGroup(MenuGroupDetail menuGroupDetail);
        bool InsertRoleFeartureMapping(RoleFeaturesMapping roleFeaturesMapping);
        DataSet GetAllMenuGroup(long Roleid);
        int DeleteMenugroup(long RoleID);
        int DeleteRoleFeature(long RoleID);

        int InsertNewMachineName(MachineMaster machineMaster);
               
        List<OTUserRolefeature> GetUserRoleFeaturelistbyroleid(long UserSeqid);

        List<OTUserRolefeature> GetOTSUserOTInchargeonly(long? HospitalID);
        List<OTSfeaturelist> GetOTSFeaturelistDetails(string FeatureGroupName);
        List<OTSRolelist> GetOTSRolelists(long? HospitalID);
        List<OTUserRolefeature> GetIPMUserRoleFeaturelistbyroleid(long RoleId);

    }
}
