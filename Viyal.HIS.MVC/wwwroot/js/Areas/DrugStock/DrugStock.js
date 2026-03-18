var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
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
        var DrugStockFeatures = new Array();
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
                            case 'Opening Stock Management':
                                $("#liOpeningStock").prop('hidden', false);

                                var OpeningStock = document.getElementById('liOpeningStock');
                                var OpeningStockatagclass = OpeningStock.children[0];
                                OpeningStockatagclass.classList.add("active");
                                $("#tabOpeningStock").addClass('show active');

                                break;
                            case 'Stock Statement':
                                $("#liStockStatement").prop('hidden', false);
                                break;
                            case 'Stock Adjustment':
                                $("#liStockAdjustment").prop('hidden', false);
                                break;
                            case 'Stock Transfer':
                                $("#liStockTransfer").prop('hidden', false);
                                break;
                            case 'Stock Statement Print':
                                $("#btnStockStatementPrint").prop('hidden', false);
                                break;
                            case 'Stock Transfer Report':
                                $("#liStockTransferReport").prop('hidden', false);
                                break;
                            case 'Stock Movement Register':
                                $("#liStockMovements").prop('hidden', false);
                                break;
                            case 'Due Collection':
                                $("#liDueCollection").prop('hidden', false);
                                break;
                        }

                        //if (FeatureName == 'Stock Adjustment') {
                        //    $("#liStockAdjustment").prop('hidden', false);
                        //}
                        //if (FeatureName == 'Stock Transfer') {
                        //    $("#liStockTransfer").prop('hidden', false);
                        //}
                        //if (FeatureName == 'Stock Statement Print') {
                        //    $("#btnStockStatementPrint").prop('hidden', false);
                        //}

                        DrugStockFeatures[fea] = FeatureName;
                    }

                    if (!DrugStockFeatures.includes('Opening Stock Management')) {
                        if (!($("#liStockRecevier").prop('hidden'))) {
                            var StockReceiver = document.getElementById('liStockRecevier');
                            var StockReceiveratagclass = StockReceiver.children[0];
                            StockReceiveratagclass.classList.add("active");
                            $("#tabStockRecevier").addClass('show active');
                        }
                    }

                    sessionStorage.setItem("FeaturesArray", JSON.stringify(DrugStockFeatures));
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