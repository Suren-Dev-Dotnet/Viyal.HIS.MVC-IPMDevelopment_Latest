

$(document).ready(function () {
    BillCanBillDateBind();
    GetCancelBillStoreName();
});
function BillCanBillDateBind() {
    try {
        var today = new Date();
        var currentyear = today.getFullYear();
        var onetwentyyearback = currentyear - 120;
        var daterange = onetwentyyearback + ':' + currentyear;

        $('#txtCanfromdate').datepicker({
            changeMonth: true,
            changeYear: true,
            yearRange: daterange,
            dateFormat: 'dd/mm/yy',
            endDate: "today",
            maxDate: today,
        });
        $('#txtCantodate').datepicker({
            changeMonth: true,
            changeYear: true,
            yearRange: daterange,
            dateFormat: 'dd/mm/yy',
            endDate: "today",
            maxDate: today,
        });
        $("#txtCanfromdate").datepicker('setDate', new Date());
        $("#txtCantodate").datepicker('setDate', new Date());
    }
    catch (e) {
    }
}
function GetLast100CanceledBills() {
    var StoreName = $("#ddlCancelWarehouse option:selected").text();
    $.ajax({
        url: "/Pharma/Dispense/GetLast100CanceledBills",
        type: "GET",
        dataType: "json",
        data: {
            StoreName: StoreName
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            $("#tblCanceledBills tbody").empty();
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var PH_CSH_BILLNO = response[PCHeader].PH_CSH_BILLNO;
                    var BillDt = response[PCHeader].BillDt;
                    var PH_CSH_PATNAME = response[PCHeader].PH_CSH_PATNAME;
                    var PH_CSH_PATSEX = response[PCHeader].PH_CSH_PATSEX;
                    var PH_CSH_PROCESSKEY = response[PCHeader].PH_CSH_PROCESSKEY;
                    var PH_CSH_NETTAMOUNT = response[PCHeader].PH_CSH_NETTAMOUNT;
                    var PH_CSH_ROUNDOFF = response[PCHeader].PH_CSH_ROUNDOFF;
                    var PH_CSH_TAXAMOUNT = response[PCHeader].PH_CSH_TAXAMOUNT;
                    var PH_CSH_CONCESSION = response[PCHeader].PH_CSH_CONCESSION;
                    var PH_CSH_TOTAMOUNT = response[PCHeader].PH_CSH_TOTAMOUNT;
                    var PH_CSH_CASHRECIVEDAMT = response[PCHeader].PH_CSH_CASHRECIVEDAMT;
                    var GenderImageUrl = "";
                    if (PH_CSH_PATSEX == 'Male')
                        GenderImageUrl = "/images/MALE.png";

                    else if (PH_CSH_PATSEX == 'Female')
                        GenderImageUrl = "/images/FEMALE.png";
                    else if (PH_CSH_PATSEX != 'Male' && 'Female')
                        GenderImageUrl = "/images/OTHERS.png";

                    html += "<tr ><td>" + Sno + "</td>";
                    html += "<td>" + PH_CSH_BILLNO + "</td>";
                    html += "<td>" + PH_CSH_PATNAME + "</td>";
                    html += "<td>" + BillDt + "</td>";
                    html += "<td> <img src='" + GenderImageUrl + "' class='deleteicon' title='" + PH_CSH_PATSEX + "'></td>";
                    html += "<td>" + PH_CSH_TOTAMOUNT + "</td>";
                    html += "<td>" + PH_CSH_TAXAMOUNT + "</td>";
                    html += "<td>" + PH_CSH_ROUNDOFF + "</td>";
                    html += "<td>" + PH_CSH_CASHRECIVEDAMT + "</td>";
                    html += "<td style='text-align: center;'>";
                    html += "<button class='btn btn - primary' onclick='SelectBillCancel(this)'>Bill Cancel</button></td>";
                    html += "<td style='display:none;'>" + PH_CSH_PROCESSKEY + "</td></tr>";
                }
                $("#tblCanceledBills tbody").append(html);
            }
            else {
                html += "<tr>";
                html += "<td style='text-align:center;font-size:20px;' colspan='12'>No Records Found</td>";
                html += "</tr>";
                $("#tblCanceledBills tbody").append(html);
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function GetCancelBillStoreName() {
    $.ajax({
        url: "/Pharma/Invoice/GetStoreName",
        type: "GET",
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    var HIS_PH_STOREMASTER = response[PCHeader].HIS_PH_STOREMASTER;
                    var HIS_PH_STORENAME = response[PCHeader].HIS_PH_STORENAME;
                    $('#ddlCancelWarehouse')
                        .append($("<option></option>").val(HIS_PH_STOREMASTER).html(HIS_PH_STORENAME));
                }
            }
        }
    });
}
function GetLast100CanceledBillsByDate() {
    var StoreName = $("#ddlCancelWarehouse option:selected").text();
    var fromDate = $('#txtCanfromdate').val();
    var toDate = $('#txtCantodate').val();
    $.ajax({
        url: "/Pharma/Dispense/GetLast100CanceledBillsByDate",
        type: "GET",
        dataType: "json",
        data: {
            StoreName: StoreName,
            FromDt: fromDate,
            ToDt: toDate
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            $("#tblCanceledBills tbody").empty();
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var PH_CSH_BILLNO = response[PCHeader].PH_CSH_BILLNO;
                    var BillDt = response[PCHeader].BillDt;
                    var PH_CSH_PATNAME = response[PCHeader].PH_CSH_PATNAME;
                    var PH_CSH_PATSEX = response[PCHeader].PH_CSH_PATSEX;
                    var PH_CSH_PROCESSKEY = response[PCHeader].PH_CSH_PROCESSKEY;
                    var PH_CSH_NETTAMOUNT = response[PCHeader].PH_CSH_NETTAMOUNT;
                    var PH_CSH_ROUNDOFF = response[PCHeader].PH_CSH_ROUNDOFF;
                    var PH_CSH_TAXAMOUNT = response[PCHeader].PH_CSH_TAXAMOUNT;
                    var PH_CSH_CONCESSION = response[PCHeader].PH_CSH_CONCESSION;
                    var PH_CSH_TOTAMOUNT = response[PCHeader].PH_CSH_TOTAMOUNT;
                    var PH_CSH_CASHRECIVEDAMT = response[PCHeader].PH_CSH_CASHRECIVEDAMT;
                    var GenderImageUrl = "";
                    if (PH_CSH_PATSEX == 'Male')
                        GenderImageUrl = "/images/MALE.png";
                    else if (PH_CSH_PATSEX == 'Female')
                        GenderImageUrl = "/images/FEMALE.png";
                    else if (PH_CSH_PATSEX != 'Male' && 'Female')
                        GenderImageUrl = "/images/OTHERS.png";
                    html += "<tr>";
                    html += "<td><input type='image' style='width:21px;height:21px;' src='" + rootUrl + "/Images/details_open.png' onclick='javascript:return CheckSelectCancelBill(this)'></td>";//0
                    html += "<td>" + Sno + "</td>";
                    html += "<td>" + PH_CSH_BILLNO + "</td>";
                    html += "<td>" + PH_CSH_PATNAME + "</td>";
                    html += "<td>" + BillDt + "</td>";
                    html += "<td> <img src='" + GenderImageUrl + "' class='deleteicon' title='" + PH_CSH_PATSEX + "'></td>";
                    html += "<td>" + PH_CSH_TOTAMOUNT + "</td>";
                    html += "<td>" + PH_CSH_TAXAMOUNT + "</td>";
                    html += "<td>" + PH_CSH_ROUNDOFF + "</td>";
                    html += "<td>" + PH_CSH_CASHRECIVEDAMT + "</td>";
                    html += "<td style='display:none;'>" + PH_CSH_PROCESSKEY + "</td></tr>";
                }
                $("#tblCanceledBills tbody").append(html);
            }
            else {
                html += "<tr>";
                html += "<td style='text-align:center;font-size:20px;' colspan='12'>No Records Found</td>";
                html += "</tr>";
                $("#tblCanceledBills tbody").append(html);
                
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function CheckSelectCancelBill(SelectedRow) {
    var row = SelectedRow.parentNode.parentNode;
    var myrow = SelectedRow.parentNode.parentNode;
    var rowIndex = row.rowIndex - 1;
    var PSeqID = row.cells[2].innerHTML;

    var className = myrow.cells[0].getElementsByTagName("input")[0].className;
    if (className === "shown") {
        var imgUrl = rootUrl + "/Images/details_open.png";
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('src', imgUrl);
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('class', 'abc');
        $('#tblCanceledBills > tbody > tr').eq(rowIndex).next().remove();
    }
    else {
        var imgUrl = rootUrl + "/Images/details_close.png";
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('src', imgUrl);
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('class', 'shown');

        var arg = parseFloat(PSeqID);
        $.ajax({
            url: "/Pharma/Dispense/GetCancelBillDeatilsByBillNo/?BillNo=" + arg + "",
            type: 'Get',
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                var html = "<table id='myTable1' class='table table-striped  table-hover table-full-width dataTable no-footer'>";
                html += "<tr>";
                html += "<thead><th>Brand Name</th><th>Batch</th><th>Expiry Date</th>";
                html += "<th>Quantity</th><th>Rate</th>";
                html += "<th>Total</th>";
                html += "</thead>";
                html += "</tr>";
                for (SymCount = 0; SymCount < response.length; SymCount++) {
                    html += "<tr>";
                    html += "<td>" + response[SymCount].PH_CUR_DRUGBRANDNAME + "</td>";
                    html += "<td>" + response[SymCount].PH_CSHDTL_DRUGBATCHNO + "</td>";
                    html += "<td>" + response[SymCount].PH_CSHDTL_DRUGEXPIRYDT + "</td>";
                    html += "<td>" + response[SymCount].PH_CSHDTL_DRUG_QTY + "</td>";
                    html += "<td>" + response[SymCount].PH_CSHDTL_DRUG_AMTEACH + "</td>";
                    html += "<td>" + response[SymCount].PH_CSHDTL_DRUG_ROWTOTALAMT + "</td>";
                    html += "</tr>";
                }
                html += "</table></br>";
                var newRow = $('<tr><td></td><td colspan="11">' + html + '</td></tr>');
                $('#tblCanceledBills > tbody > tr').eq(rowIndex).after(newRow);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    return false;
}
