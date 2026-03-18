var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;

$(document).ready(function () {
    GetItemCategoryList();
});

function GetItemCategoryList() {
    try {
        var Urlpath = rootUrl + "/api/DrugMastersApi/GetItemCategoryList";

        $.ajax({
            url: Urlpath,
            type: "GET",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response.length > 0) {
                    for (var i = 0; i < response.length; i++) {
                        var ItemSeqId = response[i].ItemSeqId;
                        var ItemName = response[i].ItemName;
                        $('#drpItemCat').append($("<option></option>").val(ItemSeqId).html(ItemName));
                    }
                    GetWareHouseList();
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    catch (e) { console.log(e); }
}
function GetWareHouseList() {
    try {
        var Urlpath = "/Pharma/Invoice/GetStoreName";
        $.ajax({
            url: Urlpath,
            type: "GET",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response.length > 0) {
                    $("#ddlWarehouse").empty();
                    $('#drpWarehouse').append($("<option></option>").val(0).html('All'));
                    for (var i = 0; i < response.length; i++) {
                        var SeqId = response[i].HIS_PH_STOREMASTER;
                        var Name = response[i].HIS_PH_STORENAME;
                        $('#drpWarehouse').append($("<option></option>").val(SeqId).html(Name));
                    }
                    GetProductStatementList();
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });

    }
    catch (e) { console.log(e); }
}

function GetProductStatementList() {

    try {
        var ItemCatId = $("#drpItemCat").val();
        var StoreId = $("#drpWarehouse").val();
        var StoreName = $("#drpWarehouse option:selected").text();
        var Search = $("#txtSearch").val();
        if (isNumeric(ItemCatId)) {
            ItemCatId = parseInt(ItemCatId);
        }
        if (isNumeric(StoreId)) {
            StoreId = parseInt(StoreId);
        }

        var Urlpath = rootUrl + "/api/CurrentStockApi/GetStockStatementProductList?ItemCatId=" + ItemCatId + "&Search=" + Search + "&StoreName=" + StoreName;
        $.ajax({
            url: Urlpath,
            type: "GET",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: BindStockStatementOnSuccess,
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    catch (e) { console.log(e); }
}
function GetLoadMoreStockStatementProductList() {

    try {

        var ItemCatId = $("#drpItemCat").val();
        var StoreId = $("#drpWarehouse").val();
        var StoreName = $("#drpWarehouse option:selected").text();
        var Search = $("#txtSearch").val();
        if (isNumeric(ItemCatId)) {
            ItemCatId = parseInt(ItemCatId);
        }
        if (isNumeric(StoreId)) {
            StoreId = parseInt(StoreId);
        }

        var Urlpath = rootUrl + "/api/CurrentStockApi/GetLoadMoreStockStatementProductList?ItemCatId=" + ItemCatId + "&Search=" + Search + "&StoreName=" + StoreName;
        $.ajax({
            url: Urlpath,
            type: "GET",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: BindStockStatementOnSuccess,
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    catch (e) { console.log(e); }
}
function BindStockStatementOnSuccess(response) {
    try {
        var ItemCatId = $("#drpItemCat").val();
        var ItemCatName = $("#drpItemCat option:selected").text();

        var html = "";
        var NetTotalValue = 0;
        var NetValue = 0;
        var NetTotalQty = 0;
        $("#tblMedicines tbody").empty();
        $("#tblSurDisposable tbody").empty();
        $("#tblSurInstruments tbody").empty();
        $("#tblOthers tbody").empty();
        $("#tblreagent tbody").empty();
        if (response.length > 0) {
            NetTotalQty = response[0].GrandQty;
            NetTotalValue = response[0].GrandValue;
            switch (ItemCatName) {
                case "Medicines":
                    $("#tblMedicines").prop('hidden', false);
                    $("#tblSurDisposable").prop('hidden', true);
                    $("#tblSurInstruments").prop('hidden', true);
                    $("#tblreagent").prop('hidden', true);
                    $("#tblOthers").prop('hidden', true);

                    for (var med = 0; med < response.length; med++) {
                        var sno = med + 1;
                        var DrugCode = response[med].PH_CUR_DRUGCODE;
                        var DrugName = response[med].PH_CUR_DRUGBRANDNAME;
                        var AvgPurCost = response[med].AvgPurchaseCost;
                        var TotalQty = response[med].TotalQty;
                        var AvgValue = 0;
                        var DtlBtn = "";
                        if (isNumeric(AvgPurCost) && isNumeric(TotalQty)) {
                            TotalQty = parseFloat(TotalQty);
                            AvgPurCost = parseFloat(AvgPurCost);

                            //if (TotalQty != 0 && AvgPurCost != 0) {
                            var Value = TotalQty * AvgPurCost;
                            AvgValue = response[med].TotalPrice; //Math.round((Value + Number.EPSILON) * 100) / 100

                            //}

                            //  NetValue = NetValue + AvgValue; *** changed

                            // 
                        }

                        //  NetTotalValue = Math.round(NetValue);
                        html += "<tr>";
                        html += "<td style='display:none;'>" + DrugCode + "</td>";
                        html += "<td >" + sno + "</td>";
                        html += "<td>" + DrugName + "</td>";
                        html += "<td >" + TotalQty + "</td>";
                        html += "<td >" + AvgPurCost + "</td>";
                        html += "<td >" + AvgValue + "</td>";
                        html += "<td style='display:none;'><button class='btn btn-outline-primary' onclick='GetStockMovementDetails(this)'>Details</button></td>";
                        html += "</tr>";
                    }

                    $("#tblMedicines tbody").append(html);

                    break;
                case "Surgical Disposable":
                    $("#tblMedicines").prop('hidden', true);
                    $("#tblSurDisposable").prop('hidden', false);
                    $("#tblSurInstruments").prop('hidden', true);
                    $("#tblreagent").prop('hidden', true);
                    $("#tblOthers").prop('hidden', true);
                    break;
                case 'Surgical Instruments':
                    $("#tblMedicines").prop('hidden', true);
                    $("#tblSurDisposable").prop('hidden', true);
                    $("#tblSurInstruments").prop('hidden', false);
                    $("#tblreagent").prop('hidden', true);
                    $("#tblOthers").prop('hidden', true);

                    for (var ins = 0; ins < response.length; ins++) {
                        var sno = ins + 1;
                        var ItemID = response[ins].ItemID;
                        var ItemName = response[ins].ItemName;
                        var Model = response[ins].PH_Model;
                        var ModelNo = response[ins].PH_ModelNo;
                        var AvgPurCost = response[ins].AvgPurchaseCost;
                        var TotalQty = response[ins].TotalQty;
                        var AvgValue = 0;

                        if (isNumeric(AvgPurCost) && isNumeric(TotalQty)) {
                            TotalQty = parseFloat(TotalQty);
                            AvgPurCost = parseFloat(AvgPurCost);

                            //if (TotalQty != 0 && AvgPurCost != 0) {
                            var Value = TotalQty * AvgPurCost;
                            AvgValue = Math.round((Value + Number.EPSILON) * 100) / 100
                            //}
                        }
                        NetTotalValue = NetTotalValue + AvgValue;
                        NetTotalQty = NetTotalQty + TotalQty;
                        html += "<tr>";
                        html += "<td style='display:none;'>" + ItemID + "</td>";
                        html += "<td>" + sno + "</td>";
                        html += "<td>" + ItemName + "</td>";
                        html += "<td>" + Model + "</td>";
                        html += "<td>" + ModelNo + "</td>";
                        html += "<td>" + TotalQty + "</td>";
                        html += "<td>" + AvgPurCost + "</td>";
                        html += "<td>" + AvgValue + "</td>";
                        html += "</tr>";
                    }
                    $("#tblSurInstruments tbody").append(html);

                    break;
                case 'Others':
                    $("#tblMedicines").prop('hidden', true);
                    $("#tblSurDisposable").prop('hidden', true);
                    $("#tblSurInstruments").prop('hidden', true);
                    $("#tblOthers").prop('hidden', false);
                    break;
                case "LabReagent":
                    $("#tblreagent").prop('hidden', false);
                    $("#tblMedicines").prop('hidden', true);
                    $("#tblSurDisposable").prop('hidden', true);
                    $("#tblSurInstruments").prop('hidden', true);
                    $("#tblOthers").prop('hidden', true);

                    for (var med = 0; med < response.length; med++) {
                        var sno = med + 1;
                        var DrugCode = response[med].PH_CUR_DRUGCODE;
                        var DrugName = response[med].PH_CUR_DRUGBRANDNAME;
                        var AvgPurCost = response[med].AvgPurchaseCost;
                        var TotalQty = response[med].TotalQty;
                        var AvgValue = 0;
                        var DtlBtn = "";
                        if (isNumeric(AvgPurCost) && isNumeric(TotalQty)) {
                            TotalQty = parseFloat(TotalQty);
                            AvgPurCost = parseFloat(AvgPurCost);

                            //if (TotalQty != 0 && AvgPurCost != 0) {
                            var Value = TotalQty * AvgPurCost;
                            AvgValue = response[med].TotalPrice; //Math.round((Value + Number.EPSILON) * 100) / 100

                            //}

                            //  NetValue = NetValue + AvgValue; *** changed

                            // 
                        }

                        //  NetTotalValue = Math.round(NetValue);
                        html += "<tr>";
                        html += "<td style='display:none;'>" + DrugCode + "</td>";
                        html += "<td>" + sno + "</td>";
                        html += "<td>" + DrugName + "</td>";
                        html += "<td>" + TotalQty + "</td>";
                        html += "<td>" + AvgPurCost + "</td>";
                        html += "<td>" + AvgValue + "</td>";
                        html += "<td style='display:none;'><button class='btn btn-outline-primary' onclick='GetStockMovementDetails(this)'>Details</button></td>";
                        html += "</tr>";
                    }

                    $("#tblreagent tbody").append(html);
                    break;
            }
            $("#divTotal").prop('hidden', false);
        }
        else {
            $("#divTotal").prop('hidden', true);
        }

        //NetTotalValue = Math.round((NetTotalValue + Number.EPSILON) * 100) / 100
        //$("#txtTotalQty").val(NetTotalQty);
        //$("#txtTotalValue").val(NetTotalValue);
        $("#lblTotalQty").text(NetTotalQty);
        $("#lblTotalValue").text(NetTotalValue);
    }
    catch (e) { console.log(e); }
}
function GetStockMovementDetails(SelectedRow) {
    try {
        $('#modal-DrugStockMovementDtl').modal({ backdrop: 'static', keyboard: false });
        var row = SelectedRow.parentNode.parentNode;
        var StockDrugCode = row.cells[0].innerHTML;
        var DrugName = row.cells[2].innerHTML;
        $("#lblStockDrugName").text(DrugName);
        if (StockDrugCode != null && StockDrugCode != "") {
            StockDrugCode = parseInt(StockDrugCode);
            $.ajax({
                url: rootUrl + '/api/CurrentStockApi/GetStockMovementDetailsByDrugCode',
                type: "GET",
                contentType: "application/json; charset=utf-8",
                data: { DrugCode: StockDrugCode },
                dataType: "json",
                beforeSend: function () { $("#loading").css("display", "block"); },
                success: BindStockMovementDetails,
                complete: function () { $("#loading").css("display", "none"); }
            });
        }

    }
    catch (e) { console.log(e); }
}
function BindStockMovementDetails(response) {
    try {
        var html = "";
        $("#tblDrugMovementDtl tbody").empty();
        if (response.length > 0) {
            for (var dtl = 0; dtl < response.length; dtl++) {
                var sno = dtl + 1;
                var DrugName = response[dtl].DrugName;
                var StockMovementId = response[dtl].ID;
                var DrugCode = response[dtl].DrugCode;
                var BatchNo = response[dtl].BatchNum;
                var InWard = response[dtl].InWard;
                var OutWard = response[dtl].OutWard;
                var NewStock = response[dtl].NewStock;
                var StoreName = response[dtl].StoreName;
                var Action = response[dtl].Action;
                var Createdatetime = response[dtl].Createdatetime;
                html += "<tr>";
                html += "<td style='display:none;'>" + StockMovementId + "</td>";
                html += "<td style='display:none;'>" + DrugCode + "</td>";
                html += "<td >" + sno + "</td>";
                html += "<td >" + Createdatetime + "</td>";
                html += "<td >" + DrugName + "</td>";
                html += "<td >" + BatchNo + "</td>";
                html += "<td >" + Action + "</td>";
                html += "<td >" + StoreName + "</td>";
                html += "<td >" + InWard + "</td>";
                html += "<td>" + OutWard + "</td>";
                html += "<td >" + NewStock + "</td>";
                html += "</tr>";
            }
            $("#tblDrugMovementDtl tbody").append(html);
        }
    }
    catch (e) { console.log('BindStockMovementDetails ' + e); }
}
function StockExportToExcel() {
    try {
        var tab_text = "<table border='2px'><tr>";
        var a = document.createElement('a');
        var tab = document.getElementById('tblMedicines');// id of table
        var data_type = 'data:application/vnd.ms-excel';
        var filename = "StockStatementExport";
        for (j = 0; j < tab.rows.length; j++) {
            tab_text = tab_text + tab.rows[j].innerHTML + "</tr>";
        }
        tab_text = tab_text.trim() + "</table><br />";

        //var tab_text1 = "<table border='2px'><tr>";

        //var tab1 = document.getElementById('tblInvoiceSummary');// id of table
        //for (z = 0; z < tab1.rows.length; z++) {
        //    tab_text1 = tab_text1 + tab1.rows[z].innerHTML + "</tr>";
        //}
        //tab_text1 = tab_text1.trim() + "</table>";
        //tab_text = tab_text + tab_text1;
        a.href = data_type + ', ' + encodeURIComponent(tab_text);
        a.download = filename + '.xls';
        a.click();
    }
    catch (e) {
        alert('No Data Found');
    }

}

function PrintStockStatement() {
    var ItemCatId = $("#drpItemCat").val();
    var StoreId = $("#drpWarehouse").val();
    var StoreName = $("#drpWarehouse option:selected").text();
    var Search = $("#txtSearch").val();
    var Urlpath = rootUrl + "/api/CurrentStockApi/CreateStockStatementByPrint?ItemCatId=" + ItemCatId + "&Search=" + Search + "&StoreName=" + StoreName;
    $.ajax({
        url: Urlpath,
        type: "GET",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {

            var html = "";
            html += "<hr>";
            html += "<div style='text-align: Center;font-size:20px;font-weight:bold;'>Stock Statement</div><br/>";
            html += "<hr>";
            //html += "<br/>";
            if (response.lstResult.length > 0) {
                html += "<table style='font-size:small;border-collapse: collapse;'>";
                html += "<thead>";
                html += "<tr style='font-weight:bold;'>";
                html += "<td style='padding-right: 10px;'>Item Name</td> ";
                html += "<td style='padding-right: 10px;'> Batch No </td> ";
                html += "<td style='padding-right: 10px;'> Expiry Date </td> ";
                html += "<td style='padding-right: 10px;'> Qty </td> ";
                html += "<td style='padding-right: 10px;'> Value </td> ";
                html += "</tr> ";
                html += "</thead> ";
                html += "<tbody> ";
                for (var i = 0; i < response.lstResult.length; i++) {
                    html += "<tr>"
                    html += "<td>" + response.lstResult[i].PH_CUR_DRUGBRANDNAME + "</td>";
                    html += "<td>" + response.lstResult[i].PH_CUR_STOCK_BATCHNO + "</td>";
                    html += "<td>" + response.lstResult[i].PH_CUR_STOCK_EXPIRYDT + "</td>";
                    html += "<td>" + response.lstResult[i].PH_CUR_STOCK + "</td>";
                    //html += "<td>" + response[i].AvgPurchaseCost + "</td>";
                    html += "<td>" + response.lstResult[i].TotalValue + "</td>";

                    html += "</tr>";

                }
                html += "<tr>";
                html += "<td><b>Total</b></td>";
                html += "<td></td>";
                html += "<td></td>";
                html += "<td></td>";

                html += "<td><b>" + response.lstResult[0].GrandValue + "</b></td>";
                html += "</tr>";
                html += "</tbody> ";
                html += " </table  > ";
            }

            var table = document.getElementById('review-products');

            sessionStorage.setItem("PrintDetails", html);

            openRequestedPopup()

        },

        complete: function () { $("#loading").css("display", "none"); }
    });
}
function isNumeric(n) {
    return !isNaN(parseFloat(n)) && isFinite(n);
}
function GotoLogin() {
    try {
        window.location.href = "/Login/Login";
    }
    catch (e) {
    }
}