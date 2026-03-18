var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
$(document).ready(function () {
    GetPurchaseOrderByHospital();

});


//function GetPurchaseOrderByHospital() {
//    $.ajax({

//        type: 'Get',
//        contentType: "application/json; charset=utf-8",
//        dataType: "json",
//        success: function (response) {
//            $("#tblPurchase tbody").empty();
//           var html = "";
//            for (var purchase = 0; purchase < response.length; purchase++) {
//                html += "<tr  style='font-size:13px;font-family:sans-serif;'>";
//                html += "<td >" + response[purchase].PH_SUPPLIERNAME + "</td>";
//                html += "<td>" + response[purchase].PH_ITEM_DRUG_GENERIC + "</td>";
//                html += "<td>" + response[purchase].PH_ITEM_HSNCODE + "</td>";
//                html += "<td></td>";
//                html += "<tr>";
//            }

//            $("#tblPurchase tbody").append(html);

//        },
//        failure: function (response) {
//            alert(response);
//        },
//        error: function (response) {
//            alert(response);
//        }
//    });
//}
function GetPurchaseOrderByHospital() {
    $.ajax({
        url: rootUrl + "/api/PurchaseApi/GetPurchaseOrderByHospitalId",
        type: 'Get',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var html = "";
            $("#tblPurchase tbody").empty();
            for (var purchase = 0; purchase < response.length; purchase++) {
                html += "<tr   style='font-size:13px;font-family:sans-serif;'onclick ='GetSelectedDetails(this);'>";
                html += "<td  style='display:none'>" + response[purchase].PH_ITEM_HEADERID + "</td>";
                html += "<td >" + response[purchase].PH_SUPPLIERNAME + "</td>";
                html += "<td>" + response[purchase].PH_ITEM_HSNCODE + "</td>";
                html += "<td>" + response[purchase].PH_ITEM_CREATEDDATETIME + "</td>";
                html += "<td></td>";
                html += "<tr>";
            }
            $("#tblPurchase tbody").append(html);
        }

    });

}
function GetSelectedDetails(SelectedRow) {
    var row = SelectedRow;
    var PH_ITEM_HEADERID = parseFloat(row.cells[0].innerHTML);
    var PH_SUPPLIERNAME = row.cells[1].innerHTML;
    sessionStorage.setItem("PH_ITEM_HEADERID", PH_ITEM_HEADERID);
    sessionStorage.setItem("PH_SUPPLIERNAME", PH_SUPPLIERNAME);
    window.location.href = "/Pharmacy/Purchase/Purchase";

}
function GotoLogin() {
    try {
        window.location.href = "/Login/Login";
    }
    catch (e) {
    }
}