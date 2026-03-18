$(document).ready(function () {
    GetFeaturesByRole();
});
function GotoLogin() {
    try {
        window.location.href = "/Login/Login";
    }
    catch (e) {
    }
}
function GetFeaturesByRole() {
    try {
        var PharmacyMasterFeatures = new Array();
        var newurl = rootUrl + "/api/UserRoleApi/GetAllFeaturesByRoleID";
        $.ajax({
            url: newurl,
            type: 'GET',
            contentType: "application/json",
            dataType: "json",
            success: function (response) {
                if (response.length > 0) {
                    for (var fea = 0; fea < response.length; fea++) {
                        var FeatureId = response[fea].FeatureId;
                        var FeatureName = response[fea].FeatureName;
                        var FeatureGroupName = response[fea].FeatureGroupName;
                        var IsActive = response[fea].IsActive;

                        PharmacyMasterFeatures[fea] = FeatureName;
                    }

                    sessionStorage.setItem("PharmacyMasterFeaturesArray", JSON.stringify(PharmacyMasterFeatures));
                }

            },
            failure: function (response) {
                alert(response);
            },
            error: function (response) {
                alert(response);
            }
        });
    } catch (e) {
        console.log(e);
    }
}