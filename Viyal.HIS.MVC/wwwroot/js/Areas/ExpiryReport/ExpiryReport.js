var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
$(document).ready(function () {
    GetExpiryClientNameDropDown();
});

function GetExpiryClientNameDropDown() {
    $.ajax({
        url: rootUrl + "/api/ClientMaster/GetClinientByClinic",
        type: 'Get',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                $('#drpExpiryClientName').empty();
                $('#drpExpiryClientName').append($("<option></option>").val(0).html('--Select--'));
                for (i = 0; i < response.length; i++) {
                    var ClientName = response[i].ClientName;
                    var ClientID = response[i].SeqID;
                    $('#drpExpiryClientName').append($("<option></option>").val(ClientID).html(ClientName));
                }
            }
        }
    });
}
function GetExpiryWarehouseNameDropDown() {
    var ClientID = $('#drpExpiryClientName').val();
    if (ClientID != "0") {
        $.ajax({
            url: "/api/ExpiryReport/GetWarehouseNameByCilentID",
            type: "GET",
            dataType: "json",
            data: { ClientID: ClientID },
            success: function (response) {
                if (response.length > 0) {
                    $('#drpExpiryPharmacy').empty();
                    $('#drpExpiryPharmacy').append($("<option></option>").val("All").html("All"));
                    for (i = 0; i < response.length; i++) {
                        var WarehouseID = response[i].WarehouseID
                        var WarehouseName = response[i].WarehouseName;
                        $('#drpExpiryPharmacy').append($("<option></option>").val(WarehouseName).html(WarehouseName));
                    }
                    $('#txtExpiryMonth').val(response[0].Expirynotification);
                }
            }
        });
    }
    else {
        $('#drpExpiryPharmacy').empty();
        $('#txtExpiryMonth').val('');
    }
}
function GetExpiryReportBySearch() {

    var ExpiryClientID = $('#drpExpiryClientName').val();
    var ExpiryMonth = $('#txtExpiryMonth').val();
    var ExpiryWarehouse = $('#drpExpiryPharmacy').val();
    if (ExpiryClientID == "0") {
        alert("Please Select The ClientName")
    }
    if (ExpiryClientID != "0" && ExpiryMonth == "" || ExpiryMonth == null) {
        alert("Please Enter The ExpiredDays")
    }
    else {
        var Expiry = parseFloat(ExpiryMonth);

        $.ajax({
            url: rootUrl + "/api/ExpiryReport/GetExpiryDateDetailsBySearch?Search=" + Expiry + "&ClientID=" + ExpiryClientID + "&Warehouse=" + ExpiryWarehouse + "",
            type: "Get",
            contentType: "application/json; charset=utf-8",
            dataType: 'json',
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                BindExpirySupplierDetails(response)
            },
            complete: function () { $("#loading").css("display", "none") },
            failure: function (response) {
                alert(response);
            },
            error: function (response) {
                alert(response);
            }
        });
    }
}
function BindExpirySupplierDetails(response) {
    var html = "";
    var TotalStockValue = 0;
    $("#tblExpiryReport tbody").empty();
    for (i = 0; i < response.length; i++) {
        html += "<tr>";
        html += "<td>" + response[i].PH_CUR_DRUGBRANDNAME + "</td>";
        html += "<td>" + response[i].PH_CUR_STOCK_BATCHNO + "</td>";
        html += "<td>" + response[i].PH_CUR_STOCK_EXPIRYDT + "</td>";
        html += "<td>" + response[i].StockQty + "</td>";
        html += "<td>" + response[i].PH_CUR_STOCK_PURCHCOST + "</td>";
        html += "<td>" + response[i].Stockvalue + "</td>";
        html += "<td>" + response[i].PH_CUR_STOCK_BILLINGPRICE + "</td>";
        html += "<td>" + response[i].PH_CUR_STOCK_STORENAME + "</td>";
        html += "<td>" + response[i].Totaldays + "</td>";
        html += "<tr>";
        TotalStockValue = response[0].TotalStockvalue;
    }
    $("#tblExpiryReport tbody").append(html);
    $("#txtStockvalue").val(TotalStockValue);
}
function ExpiryReportPrint() {
    var html = "";
    var fromDate = $("#txtfromdate").val();
    var toDate = $("#txttodate").val();
    html += "<hr>";
    html += "<div style='text-align: Center;font-size:20px;font-weight:bold;'>Expiry Report</div><br />";
    html += "<hr>";
    html += "<br />";
    html += "<table style='font-size:small;border-collapse: collapse;width: 100%;'>";
    html += "<tbody> ";
    var table = document.getElementById('tblExpiryReport');
    for (var i = 0, row; row = table.rows[i]; i++) {
        console.dir(row.cells)
        html += "<tr>"
        for (var j = 0; j < row.cells.length; j++) {
            html += "<td>" + row.cells[j].textContent + "</td>";
        }
        html += "<tr>";
    }
    html += "</tbody> ";
    html += " </table  > ";
    var table = document.getElementById('review-products');
    sessionStorage.setItem("PrintDetails", html);
    openRequestedPop()
}
function openRequestedPop() {
    var url = rootUrl + "/Pharmacy/CollectionReport/Print";
    window.open(url, '_blank');
    sessionStorage.setItem("PrintDetails", "");
}
function isNumber(evt) {
    evt = (evt) ? evt : window.event;
    var charCode = (evt.which) ? evt.which : evt.keyCode;
    if (charCode > 31 && (charCode < 48 || charCode > 57)) {
        return false;
    }
    return true;
}
function onCancelClickExpiry() {
    $('#txtExpiryMonth').val('');
    $('#txtStockvalue').val('');
    $('#drpExpiryClientName').val('');
    $('#drpExpiryPharmacy').empty();
    $("#tblExpiryReport tbody").empty();
}