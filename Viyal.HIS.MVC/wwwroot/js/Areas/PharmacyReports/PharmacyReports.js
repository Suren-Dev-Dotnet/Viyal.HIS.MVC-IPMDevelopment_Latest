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
        var RoleFeatures = new Array();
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

                        switch (FeatureName) {
                            case 'Collection Report':
                                $("#liCollectionReport").prop('hidden', false);
                                break;
                            case 'Cancelled Bill Report':
                                $("#liCancelledBillReport").prop('hidden', false);
                                break;
                            case 'User wise Collection Report':
                                break;
                            case 'Nearby Expiry Report':
                                $("#liExpiryReport").prop('hidden', false);
                                break;
                            case 'Expired Report':
                                $("#liExpiredReport").prop('hidden', false);
                                break;
                            case 'Schedule Type Report':
                                $("#liScheduleTypeReport").prop('hidden', false);
                                break;
                            case 'Due Collection Report':
                                $("#liDueCollectionReport").prop('hidden', false);
                                break;
                            case 'Invoice Summary Report':
                                $("#liInvoiceSummaryReport").prop('hidden', false);
                                break;
                            case 'GST Report':
                                break;
                            case 'Profit Margin Report':
                                $("#liProfitMarginReport").prop('hidden', false);
                                break;
                        }

                        //if (FeatureName == 'Cancelled Bill Report') {
                        //    $("#liCancelledBillReport").prop('hidden', false);
                        //}

                        RoleFeatures[fea] = FeatureName;
                    }

                    sessionStorage.setItem("FeaturesArray", JSON.stringify(RoleFeatures));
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