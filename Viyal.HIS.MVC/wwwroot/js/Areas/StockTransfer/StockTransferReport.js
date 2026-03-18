    $(document).ready(function () {
        dateFunction();
        BindStockTransferStoreNameDetails();
        $('#drpSTFromStoreName').on('change', function (event) {
            ToReportStockTansfer();
        });
    });
    function dateFunction() {
        var objDate = new Date();
    var Presentyear = objDate.getFullYear();
    $("#txtFromDate").datepicker({
        // yearRange: '1900:' + Presentyear,
        changeMonth: true,
    changeYear: true,
    // dateFormat: "mm/dd/yy"
    dateFormat: "dd/mm/yy",
            // maxDate: '-1d'
        });
    $("#txtToDate").datepicker({
        // yearRange: '1900:' + Presentyear,
        changeMonth: true,
    changeYear: true,
    // dateFormat: "mm/dd/yy"
    dateFormat: "dd/mm/yy",
            // maxDate: '-1d'
        });
    }
function ToReportStockTansfer() {
    var Warehouseid = $("#drpSTFromStoreName").val(); 
    $.ajax({
        type: "GET",
        url: rootUrl + "/Pharma/Invoice/GetStoreNameByHospital",
        //GetStoreNameByGST?WarehouseID=" + Warehouseid,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            $("#drpSTToStoreName").empty();
            var FromStock = parseInt($("#drpSTFromStoreName").val());
            $.each(data, function (key, value) {
                if (FromStock !== value.HIS_PH_STOREMASTER)
                    $("#drpSTToStoreName").append($("<option></option>").val(value.HIS_PH_STOREMASTER).html(value.HIS_PH_STORENAME));
            });
        },
        failure: function (response) {
            alert(response);
        },
        error: function (response) {
        }
    });
}
function BindStockTransferStoreNameDetails() {
    var Warehouseid = $("#drpSTFromStoreName").val();
        $.ajax({
            type: "GET",
            url: rootUrl + "/Pharma/Invoice/GetStoreNameByHospital",
            /*GetStoreName",*/
            contentType: "application/json; charset=utf-8",

            dataType: "json",
            success: function (data) {
                $("#drpSTFromStoreName").empty();
                $("#drpSTFromStoreName").append($("<option></option>").val(0).html("--Select--"));
                $.each(data, function (key, value) {
                    $("#drpSTFromStoreName").append($("<option></option>").val(value.HIS_PH_STOREMASTER).html(value.HIS_PH_STORENAME));
                });
                //$("#drpSTToStoreName").empty();
                //$.each(data, function (key, value) {
                //    $("#drpSTToStoreName").append($("<option></option>").val(value.HIS_PH_STOREMASTER).html(value.HIS_PH_STORENAME));
                //});
                
            },
            failure: function (response) {
                alert(response);
            },
            error: function (response) {
            }
        });
    }
    function GetStockTransferReport() {
        var FStoreName = document.getElementById("drpSTFromStoreName").options[document.getElementById('drpSTFromStoreName').selectedIndex].text;
    var TStoreName = document.getElementById("drpSTToStoreName").options[document.getElementById('drpSTToStoreName').selectedIndex].text;
    var StDate = $("#txtFromDate").val();
    var EnDate = $("#txtToDate").val();
    $("#tblStockTransfer tbody").empty();
    $.ajax({
        url: "/api/StockTransfer/GetStockTransferReport",
    type: "GET",
    data: {
        FromStore: FStoreName,
    ToStore: TStoreName,
    StDate: StDate,
    EnDate: EnDate
            },
    dataType: "json",
    beforeSend: function () { $("#loading").css("display", "block"); },
    success: function (response) {
                if (response.length > 0) {
                    var Sno = 0;
    var html = "";
    $("#tblStockTransfer tbody").empty();
    for (PCDetails = 0; PCDetails < response.length; PCDetails++) {
        Sno = Sno + 1;
    var PH_TRAN_BRANDNAME = response[PCDetails].PH_TRAN_BRANDNAME;
    var PH_TRAN_EXPIRYDATE = response[PCDetails].PH_TRAN_EXPIRYDATE;
    var PH_TRAN_BATCH = response[PCDetails].PH_TRAN_BATCH;
    var PH_TRAN_STOCKTOTRANSFER = response[PCDetails].PH_TRAN_STOCKTOTRANSFER;
    var PH_TRAN_STOCKTRANSFER = response[PCDetails].PH_TRAN_STOCKTRANSFER;
    var PH_TRAN_STOCKBALANCE = response[PCDetails].PH_TRAN_STOCKBALANCE;
    var PH_TRAN_PROCESSCOMPLETED = response[PCDetails].PH_TRAN_PROCESSCOMPLETED;
    var PH_TRANSFERID = response[PCDetails].PH_TRANSFERID;
    html += "<tr><td >" + Sno + "</td>";
        html += "<td >" + PH_TRAN_BRANDNAME + "</td>";
        html += "<td>" + PH_TRANSFERID + "</td>";
        html += "<td >" + PH_TRAN_BATCH + "</td>";
        html += "<td >" + PH_TRAN_EXPIRYDATE + "</td>";
        html += "<td >" + PH_TRAN_STOCKTOTRANSFER + "</td>";
        html += "<td >" + PH_TRAN_STOCKTRANSFER + "</td>";
        html += "<td >" + PH_TRAN_STOCKBALANCE + "</td>";
        html += "<td >" + PH_TRAN_PROCESSCOMPLETED + "</td></tr>";
                    }
    $("#tblStockTransfer tbody").append(html);
                }
            },
    complete: function () { $("#loading").css("display", "none"); }
        });
    return false;
    }
    function PrintStockTransferBySeqID() {
        var FStoreName = document.getElementById("drpSTFromStoreName").options[document.getElementById('drpSTFromStoreName').selectedIndex].text;
    var TStoreName = document.getElementById("drpSTToStoreName").options[document.getElementById('drpSTToStoreName').selectedIndex].text;
    // var Address = document.getElementById("ddlStoreAddress").options[document.getElementById('ddlStoreAddress').selectedIndex].text;

    var StDate = $("#txtFromDate").val();
    var EnDate = $("#txtToDate").val();
    $.ajax({
    url: "/api/StockTransfer/GetStockTransferReportPrint",
    type: "GET",
    data: {
        FromStore: FStoreName,
    ToStore: TStoreName,
    StDate: StDate,
    EnDate: EnDate
                
            },
    dataType: "json",
    beforeSend: function () { $("#loading").css("display", "block"); },
    success: function (response) {
                if (response.length > 0) {
                    var Sno = 0;
    var html = "";
    var FromAddress = response[0].FromAddress
    var ToAddress = response[0].ToAddress;
    var FromDLNo = response[0].FromDLNo;
    var ToDLNo = response[0].ToDLNo;

    

    var FromClientName = response[0].FromClientName; 
    var ToClientName = response[0].ToClientName 
    var FromClientAddress = response[0].FromClientAddress 
    var FromClientAddress2 = response[0].FromClientAddress2
    var ToClientAddress = response[0].ToClientAddress 
    var ToClientAddress2 = response[0].ToClientAddress2 
    var FromAliasName = response[0].FromAliasName 

                    var ToAliasName = response[0].ToAliasName 


                    var FromphoneNumber = response[0].FromphoneNumber;
                    var FromGst = response[0].FromGst;
                    var FromDLNo2 = response[0].FromDLNo2;
                    var ToPhoneNumber = response[0].ToPhoneNumber;
                    var ToGst = response[0].ToGst;
                    var ToDLNo2 = response[0].ToDLNo2;


    //Header
    html += "<table style='font-family:sans-serif;font-size: 12px;font-weight: 800;'>";
                    //html += "<tr><td></td><td></td><td></td><td colspan='3' align='center' style='width:641 !important;'>" + response[0].ClientName + "</td></tr>";
                    //html += "<tr><td></td><td></td><td></td><td colspan='3' align='center' style='width:641 !important;'>" + response[0].ClientAddress + "</td></tr>";
                    //html += "<tr><td></td><td></td><td></td><td colspan=3' align='center'style='width:641 !important;'>" + response[0].ClientAddress2 + "</td></tr>";
    html += "<tr><td></td><td></td><td align='center' colspan=3' style='width:641 !important;'>STOCK TRANSFER REPORT</td></tr>";
html += "<tr><td></td><td></td><td colspan=3' align='center'style='width:641 !important;'>Transfer Statement " + StDate + " - " + EnDate + "</td></tr>";

//  html += "<tr><td align='center'>Tranafer Statment</td><td>:</td><td style='width:341px !important;'>" + StDate + "</td>";
//  html += "<td></td><td></td><td style='width:341px !important;' align='left'>" + EnDate + "</td></tr>";

html += "<tr><td style='width:140px !important;'>From</td><td>:</td><td style='width:470px !important;'>" + FromAliasName + "</td>"; // suren code
html += "<td style='width:100px !important;'> To</td><td>:</td><td style='width:341px !important;'>" + ToAliasName + "</td></tr>";   // suren code
                    if (FromClientAddress != "" && FromClientAddress != null) {
                        html += "<tr><td> </td><td></td><td style='width:341px !important;'>" + FromClientAddress + "</td>"; // suren code
                    }
                    else {
                        html += "<tr><td> </td><td></td><td style='width:341px !important;'></td>";

                    }
                    if (FromClientAddress != "" && FromClientAddress != null) {
                        html += "<td> </td><td></td><td style='width:341px !important;'>" + ToClientAddress + "</td></tr>"; // suren code
                    }
                    else {
                        html += "<td> </td><td></td><td style='width:341px !important;'></td></tr>";

                    }
                    if (FromClientAddress2 != "" && FromClientAddress2 != null) {
                        html += "<tr><td> </td><td></td><td style='width:341px !important;'>" + FromClientAddress2 + "</td>";  // suren code
                    }
                    else {
                        html += "<tr><td> </td><td></td><td style='width:341px !important;'></td>";
                    }

                    if (ToClientAddress2 != "" && ToClientAddress2 != null) {
                        html += "<td> </td><td></td><td style='width:341px !important;'>" + ToClientAddress2 + "</td></tr>";  // suren code
                    }
                    else {
                        html += "<td> </td><td></td><td style='width:341px !important;'></td></tr>";
                    }

if (FromphoneNumber != "" && FromphoneNumber != null) {
    html += "<tr><td></td><td></td><td style='width:341px !important;'>" + FromphoneNumber + "</td > "; // suren added DL name
    }
   else {
    html += "<tr><td></td><td></td><td style='width:341px !important;'></td>";
     }
   if (ToPhoneNumber != "" && ToPhoneNumber != null) {
    html += "<td></td><td></td><td style='width:341px !important;'>" + ToPhoneNumber + "</td></tr>"; // suren added DL name
     }
   else {
    html += "<td></td><td></td><td style='width:341px !important;'></td></tr>";
    }



if (FromGst != "" && FromGst != null) {
    html += "<tr><td>GstNo</td><td>:</td><td style='width:341px !important;'>" + FromGst + "</td>"; 
    }
else {
    html += "<tr><td></td><td></td><td style='width:341px !important;'></td>";
    }
if (ToGst != "" && ToGst != null) {
    html += "<td>GstNo</td><td>:</td><td style='width:341px !important;'>" + ToGst + "</td></tr>";
   }
else {
    html += "<td></td><td></td><td style='width:341px !important;'></td></tr>";
   }


if (FromDLNo != "" && FromDLNo != null) {
    html += "<tr><td>DLNo</td><td>:</td><td style='width:341px !important;'>" + FromDLNo + "</td > "; // suren added DL name
}
else {
    html += "<tr><td></td><td></td><td style='width:341px !important;'></td>";
}
if (ToDLNo != "" && ToDLNo != null) {
    html += "<td>DLNo</td><td>:</td><td style='width:341px !important;'>" + ToDLNo + "</td></tr>"; // suren added DL name
}
else {
    html += "<td></td><td></td><td style='width:341px !important;'></td></tr>";
                    }



 if (FromDLNo2 != "" && FromDLNo2 != null) {
  html += "<tr><td>DLNo2</td><td>:</td><td style='width:341px !important;'>" + FromDLNo2 + "</td > "; // suren added DL name
    }
    else {
  html += "<tr><td></td><td></td><td style='width:341px !important;'></td>";
    }
    if (ToDLNo2 != "" && ToDLNo2 != null) {
  html += "<td>DLNo2</td><td>:</td><td style='width:341px !important;'>" + ToDLNo2 + "</td></tr>"; // suren added DL name
    }
    else {
  html += "<td></td><td></td><td style='width:341px !important;'></td></tr>";
    }

html += "</table>";
//Deatils
html += "<table border='1' style='font-family:sans-serif;font-size: 12px;font-weight: 500;border-collapse:collapse;width: 100%;'><tr>";
html += "<td>S.No</td>";
html += "<td>Particular</td>";
html += "<td>Transfer No</td>";
html += "<td>Batch No</td>";
html += "<td>Expiry</td>";
html += " <td>Stock</td>";
html += "<td>Transfer QTY</td>";
html += "<td>Balance QTY</td>";
html += "<td>Status</td></tr>";

for (PCDetails = 0; PCDetails < response.length; PCDetails++) {
    Sno = Sno + 1;
    var PH_TRAN_BRANDNAME = response[PCDetails].PH_TRAN_BRANDNAME;
    var PH_TRAN_EXPIRYDATE = response[PCDetails].PH_TRAN_EXPIRYDATE;
    var PH_TRAN_BATCH = response[PCDetails].PH_TRAN_BATCH;
    var PH_TRAN_STOCKTOTRANSFER = response[PCDetails].PH_TRAN_STOCKTOTRANSFER;
    var PH_TRAN_STOCKTRANSFER = response[PCDetails].PH_TRAN_STOCKTRANSFER;
    var PH_TRAN_STOCKBALANCE = response[PCDetails].PH_TRAN_STOCKBALANCE;
    var PH_TRAN_PROCESSCOMPLETED = response[PCDetails].PH_TRAN_PROCESSCOMPLETED;
    var PH_TRANSFERID = response[PCDetails].PH_TRANSFERID;

    html += "<tr><td style='width: 53px !important;'>" + Sno + "</td>";
    html += "<td style='width: 265px !important;'>" + PH_TRAN_BRANDNAME + "</td>";
    html += "<td align='right' style='width: 63px !important;'>" + PH_TRANSFERID + "</td>";
    html += "<td style='width: 140px !important;'>" + PH_TRAN_BATCH + "</td>";
    html += "<td style='width: 93px !important;'>" + PH_TRAN_EXPIRYDATE + "</td>";
    html += "<td align='right' style='width: 33px !important;'>" + PH_TRAN_STOCKTOTRANSFER + "</td>";
    html += "<td align='right' style='width: 43px !important;'>" + PH_TRAN_STOCKTRANSFER + "</td>";
    html += "<td align='right' style='width: 63px !important;'>" + PH_TRAN_STOCKBALANCE + "</td>";
    html += "<td align='right' style='width: 63px !important;'>" + PH_TRAN_PROCESSCOMPLETED + "</td></tr>";

}
html += "</table>";
sessionStorage.setItem("PrintDetails", html);
openStockTransferRequestedPopup();
                }
            },
complete: function () { $("#loading").css("display", "none"); }
        });

return false;
    }
function openStockTransferRequestedPopup() {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    var url = rootUrl + '/Pharmacy/Dispense/print';
    window.open(url, '_blank');
    sessionStorage.setItem("PrintDetails", "");
}
function GotoLogin() {
    try {
        window.location.href = "/Login/Login";
    }
    catch (e) {
    }
}