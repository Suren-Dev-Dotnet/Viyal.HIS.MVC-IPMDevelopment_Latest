$(document).keypress(function (event) {
    var keycode = (event.keyCode ? event.keyCode : event.which);
    if (keycode == '13') {
        event.preventDefault();
        return false;
    }
});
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
        var DrugDispenseFeatures = new Array();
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
                            case 'Dispense':
                                $("#liDispense").prop('hidden', false);
                                break;
                            case 'Sales Return Access':
                                $("#liSalesReturn").prop('hidden', false);
                                break;
                            case 'Free Dispense Access':
                                $("#liFreeDispense").prop('hidden', false);
                                break;
                            case 'Bill Cancel':
                                $("#btnDispenseBillCancel").prop('hidden', false);
                                break;
                            case 'OTC Bill Edit':
                                $("#imgOtcEdit").prop('hidden', false);
                                break;
                            case 'Dispense Intent':
                                $("#chkIntent").prop('hidden', false);
                                $("#lblIntentGroup").prop('hidden', false);
                                break;
                            case 'Due Collection':
                                $("#liDueCollection").prop('hidden', false);
                                break;
                            case 'Sales Return Random':
                                $("#divSalesReturnRandom").prop('hidden', false);
                                $("#divDummy").prop('hidden', true);
                                break;
                            case 'Prescription Report':
                                $("#liPrescription").prop('hidden', false);
                                break;
                        }

                        //if (FeatureName == 'Sales Return Access') {
                        //    $("#liSalesReturn").prop('hidden', false);
                        //}
                        //if (FeatureName == 'Free Dispense Access') {
                        //    $("#liFreeDispense").prop('hidden', false);
                        //}
                        //if (FeatureName == 'Bill Cancel') {
                        //    $("#btnDispenseBillCancel").prop('hidden', false);
                        //}
                        //if (FeatureName == 'OTC Bill Edit') {
                        //    $("#imgOtcEdit").prop('hidden', false);
                        //}
                        //if (FeatureName == 'Dispense Intent') {
                        //    $("#chkIntent").prop('hidden', false);
                        //    $("#lblIntentGroup").prop('hidden', false);
                        //}

                        DrugDispenseFeatures[fea] = FeatureName;
                    }

                    sessionStorage.setItem("FeaturesArray", JSON.stringify(DrugDispenseFeatures));
                    //if (DrugDispenseFeatures.includes('Sales Return Access')) {
                    //    $("#liSalesReturn").prop('hidden', false);
                    //}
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