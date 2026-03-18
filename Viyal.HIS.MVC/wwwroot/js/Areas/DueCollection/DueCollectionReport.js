$(document).ready(function () {
    DueDateBind();
    GetDCStoreName();
});
function DueDateBind() {
    try {
        var today = new Date();
        var currentyear = today.getFullYear();
        var onetwentyyearback = currentyear - 120;
        var daterange = onetwentyyearback + ':' + currentyear;

        $('#txtDuefromdate').datepicker({
            changeMonth: true,
            changeYear: true,
            yearRange: daterange,
            dateFormat: 'dd/mm/yy',
            endDate: "today",
            maxDate: today,
        });
        $('#txtDuetodate').datepicker({
            changeMonth: true,
            changeYear: true,
            yearRange: daterange,
            dateFormat: 'dd/mm/yy',
            endDate: "today",
            maxDate: today,
        });
        $("#txtDuefromdate").datepicker('setDate', new Date());
        $("#txtDuetodate").datepicker('setDate', new Date());
    }
    catch (e) {

    }
}
function GetDCStoreName() {
    $.ajax({
        url: "/Pharma/Invoice/GetStoreName",
        type: "GET",
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    var HIS_PH_STOREMASTER = response[PCHeader].HIS_PH_STOREMASTER;
                    var HIS_PH_STORENAME = response[PCHeader].HIS_PH_STORENAME;
                    $('#drpDCPharmacy')
                        .append($("<option></option>").val(HIS_PH_STORENAME).html(HIS_PH_STORENAME));
                }
            }
        }
    });
}
function SearchDueCollection() {
    var fromDate = $('#txtDuefromdate').val();
    var toDate = $('#txtDuetodate').val();
    var StoreName = $('#drpDCPharmacy').val();
    $.ajax({
        url: rootUrl + "/api/DueCollection/GetDueCollectionByDate",
        type: "Get",
        contentType: "application/json; charset=utf-8",
        data: {
            StartDt: fromDate, EndDt: toDate, StoreName: StoreName
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        dataType: 'json',
        success: function (response) {
            var html = "";
            var Sno = 0;
            $("#tblDueCollectionReport tbody").empty();
            if (response.Header.length > 0) {
                for (PCHeader = 0; PCHeader < response.Header.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var BillNo = response.Header[PCHeader].BillNo;
                    var PH_CSH_PATID = response.Header[PCHeader].PH_CSH_PATID;
                    var PH_CSH_PATNAME = response.Header[PCHeader].PH_CSH_PATNAME;
                    var TotalAmount = response.Header[PCHeader].TotalAmount;
                    var DueAmount = response.Header[PCHeader].DueAmount;
                    var DueCollectedAmt = response.Header[PCHeader].DueCollectedAmt;
                    var CurrentDue = response.Header[PCHeader].CurrentDue;
                    var CollectedAmt = response.Header[PCHeader].CollectedAmt;
                    var CreatedDate = response.Header[PCHeader].CreatedDate;

                    html += "<tr>";
                    html += "<td>" + BillNo + "</td>";
                    html += "<td>" + CreatedDate + "</td>";
                    html += "<td>" + PH_CSH_PATID + "</td>";
                    html += "<td>" + PH_CSH_PATNAME + "</td>";
                    html += "<td >" + TotalAmount + "</td>";
                    html += "<td >" + DueAmount + "</td>";
                    html += "<td >" + DueCollectedAmt + "</td>";
                    html += "<td >" + CurrentDue + "</td>";
                    html += "<td style='display:none'>" + CollectedAmt + "</td>";
                    html += "</tr>";
                }
                $("#tblDueCollectionReport tbody").append(html);


            }
            else {
                html += "<tr>";
                html += "<td style='text-align:center;font-size:20px;' colspan='12'>No Records Found</td>";
                html += "</tr>";
                $("#tblDueCollectionReport tbody").append(html);
            }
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