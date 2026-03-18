var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;

$(document).ready(function () {
    onBindCurrentStock();

});

function onclc() {
    $('#open').modal('show');
}

function onBindCurrentStock() {
    var stockName = $('#drpStockName option:selected').text();
    var search = $('#txtDrugSearch').val();
    if (search == "" || search == null) {
        search = ""
    }

    $.ajax({

        type: "Get",
        url: rootUrl + "/api/CurrentStockApi/GetCurrentStockDetailsBySearch?storeName=" + stockName + "&search=" + search,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            var html;
            $("#tblCurrentStock tbody").empty();
            for (i = 0; i < response.length; i++) {
                html += "<tr>";
                html += "<td >" + response[i].RowNumber + "</td>";
                html += "<td>" + response[i].PH_CUR_DRUGBRANDNAME + "</td>";
                html += "<td>" + response[i].PH_CUR_STOCK + "</td>";
                html += "<td>" + response[i].PH_CUR_STOCKUOM + "</td>";
                html += "<td>" + response[i].PH_CUR_STOCK_BATCHNO + "</td>";
                html += "<td>" + response[i].PH_CUR_STOCK_EXPIRYDT + "</td>";
                html += "<td>" + response[i].PH_CUR_STOCK_PURCHCOST + "</td>";
                html += "<td>" + response[i].PH_CUR_STOCK_BILLINGPRICE + "</td>";
                html += "<td>" + response[i].PH_CUR_STOCK_STORENAME + "</td>";
                html += "<tr>";
            }
            $("#tblCurrentStock tbody").append(html);
        },
        complete: function () { $("#loading").css("display", "none"); }

    })


}
function getDrugDetailsbySearch() {
    var StockName = $('#drpStockName option:selected').text();
    var Saerch = $('#txtDrugSearch').val();
}
function GotoLogin() {
    try {
        window.location.href = "/Login/Login";
    }
    catch (e) {
    }
}