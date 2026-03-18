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
        var PurchaseViewFeatures = new Array();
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
                            case 'Purchase Order':
                                $("#liPurchase").prop('hidden', false);
                                $("#liPOList").prop('hidden', false);

                                var Purchase = document.getElementById('liPurchase');
                                var Purchaseatagclass = Purchase.children[0];
                                Purchaseatagclass.classList.add("active");
                                $("#tabPurchase").addClass('show active');

                                break;
                            case 'DC':
                                $("#liDrugInward").prop('hidden', false);
                                $("#liDCList").prop('hidden', false);
                                break;
                            case 'DC Edit Access':
                                $("#liDcEdit").prop('hidden', false);
                                break;

                        }

                        //if (FeatureName == 'DC Edit Access') {
                        //    $("#liDcEdit").prop('hidden', false);
                        //}

                        PurchaseViewFeatures[fea] = FeatureName;
                    }

                    if (!PurchaseViewFeatures.includes('Purchase Order')) {
                        if ($("#liDirectInvoice").prop('hidden') == false) {
                            var DirectInvoice = document.getElementById('liDirectInvoice');
                            var DIatagclass = DirectInvoice.children[0];
                            DIatagclass.classList.add("active");
                            $("#tabDirectInvoice").addClass('show active');
                        }
                    }

                    sessionStorage.setItem("FeaturesArray", JSON.stringify(PurchaseViewFeatures));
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