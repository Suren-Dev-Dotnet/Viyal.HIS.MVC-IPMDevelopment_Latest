$(document).ready(function () {
    dateStockMoveFunction();
    GetStockMoveStoreName();
});
function dateStockMoveFunction() {
    var objDate = new Date();
    var Presentyear = objDate.getFullYear();
    $("#txtStockMoveFromDate").datepicker({
        // yearRange: '1900:' + Presentyear,
        changeMonth: true,
        changeYear: true,
        // dateFormat: "mm/dd/yy"
        dateFormat: "dd/mm/yy"
        //maxDate: '0d'
    });
    $("#txtStockMoveToDate").datepicker({
        // yearRange: '1900:' + Presentyear,
        changeMonth: true,
        changeYear: true,
        // dateFormat: "mm/dd/yy"
        dateFormat: "dd/mm/yy"
        //  minDate: '-0D',
        // maxDate: '+48M',
    });
}
function SearchStockmoveDrug() {
    $("#txtStockMoveBrandName").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/Pharma/Invoice/GetDrugFromDrugMaster",
                type: "GET",
                data: {
                    SearchTearm: request.term
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el.PH_CUR_DRUGBRANDNAME,
                            value: el.PH_CUR_DRUGCODE
                        };
                    }));
                }
            });
        },
        focus: function (event, ui) {
            event.preventDefault();
            $("#txtStockMoveBrandName").val(ui.item.label);


        },
        select: function (event, ui) {
            // $("#txtDrugSearch").prop('disabled', true);
            $("#txtStockMoveBrandName").val(ui.item.label);
            $("#hidDrugCode").val(ui.item.value);
            return false;
        },
        minLength: 0
    });
}
function GetStockMoveStoreName() {
    $.ajax({
        url: "/Pharma/Invoice/GetStoreName",
        type: "GET",
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    var HIS_PH_STOREMASTER = response[PCHeader].HIS_PH_STOREMASTER;
                    var HIS_PH_STORENAME = response[PCHeader].HIS_PH_STORENAME;
                    $('#ddlStockMoveWherHouse')
                        .append($("<option></option>").val(HIS_PH_STORENAME).html(HIS_PH_STORENAME));
                }
            }
        }
    });
}
function SearchStockMovemnts() {
    var FromDate = $("#txtStockMoveFromDate").val();
    var ToDate = $("#txtStockMoveToDate").val();
    var DrugCode = $("#hidDrugCode").val();
    if (DrugCode !== "")
        DrugCode = parseInt($("#hidDrugCode").val());
    else
        DrugCode = 0;
    var DrugName = $("#txtStockMoveBrandName").val();
    var WaherHouse = $("#ddlStockMoveWherHouse").val();
    if (DrugName !== "" && WaherHouse !== "0") {
        $.ajax({
            url: "/api/CurrentStockApi/GetStockMovementByDate",
            type: "GET",
            data: {
                Start: FromDate,
                To: ToDate,
                DrugCode: DrugCode,
                Waherhoues: WaherHouse
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                var html = "";
                $("#tblDrugStockMovementHdr tbody").empty();

                if (response.Header.length > 0) {
                    for (var dtl = 0; dtl < response.Header.length; dtl++) {

                        var FromDate = $("#txtStockMoveFromDate").val();
                        var ToDate = $("#txtStockMoveToDate").val();
                        var DrugName = response.Header[dtl].DrugName;
                        var DrugCode = response.Header[dtl].DrugCode;
                        var BatchNo = response.Header[dtl].BatchNum;
                        var StoreName = response.Header[dtl].StoreName;
                        var TotalQty = response.Header[dtl].TotalStock;

                        html += "<tr>";
                        html += "<td><input type='image' style='width:21px;height:21px;' src='" + rootUrl + "/Images/details_open.png' onclick='javascript:return CheckMovementListSelect(this)'></td>";
                        html += "<td style='display:none;'>" + DrugCode + "</td>";
                        html += "<td style='display:none;'>" + DrugName + "</td>";
                        html += "<td >" + BatchNo + "</td>";
                        html += "<td >" + FromDate + "</td>";
                        html += "<td>" + ToDate + "</td>";
                        html += "<td>" + StoreName + "</td>";
                        html += "<td >" + TotalQty + "</td>";
                        html += "</tr>";
                    }

                    $("#tblDrugStockMovementHdr tbody").append(html);
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    else {
        if (DrugName == "") {
            alert('Please Enter Brand Name');
        }
        else {
            alert('Please Enter WareHouse');
        }


    }
}
function CheckMovementListSelect(SelectedRow) {
    var row = SelectedRow.parentNode.parentNode;
    var myrow = SelectedRow.parentNode.parentNode;
    var rowIndex = row.rowIndex - 1;


    var className = myrow.cells[0].getElementsByTagName("input")[0].className;
    if (className === "shown") {
        var imgUrl = rootUrl + "/Images/details_open.png";
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('src', imgUrl);
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('class', 'abc');
        $('#tblDrugStockMovementHdr > tbody > tr').eq(rowIndex).next().remove();
    }
    else {
        var imgUrl = rootUrl + "/Images/details_close.png";
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('src', imgUrl);
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('class', 'shown');

        var DrugCode = parseInt(row.cells[1].innerHTML);
        var BatchNo = row.cells[3].innerHTML;
        var FromDate = $("#txtStockMoveFromDate").val();
        var ToDate = $("#txtStockMoveToDate").val();
        var StoreName = row.cells[6].innerHTML;
        $.ajax({
            url: "/api/CurrentStockApi/GetStockMovementDetailsByDate",
            type: "GET",
            data: {
                Start: FromDate,
                To: ToDate,
                DrugCode: DrugCode,
                Waherhoues: StoreName,
                BatchNo: BatchNo
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                var html = "";
                html += "<div class='subTable-wrap'>"
                html += "<table id='tblDrugStockMovementDtl' class='table table-border'>";
                html +="<thead>"
                html += "<tr>";
                html += "<th>S.No</th>";
                html += "<th>Date & Time</th>";
                html += "<th>Batch No</th>";
                html += "<th>transaction type</th>";
                html += "<th>Reference</th>";
                html += "<th >Inward</th>";
                html += "<th >Outward</th>";
                html += "<th >Stock Quantity</th>";
                html += "</tr>";
                html += "</thead>"
               // $("#tblDrugStockMovementDtl tbody").empty();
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
                        var Reference = response[dtl].Reference;
                        if (InWard === 0)
                            InWard = "-";
                        if (OutWard === 0)
                            OutWard = "-";
                        html += "<tr>";
                        html += "<td style='display:none;'>" + StockMovementId + "</td>";
                        html += "<td style='display:none;'>" + DrugCode + "</td>";
                        html += "<td >" + sno + "</td>";
                        html += "<td >" + Createdatetime + "</td>";
                        html += "<td >" + BatchNo + "</td>";
                        html += "<td >" + Action + "</td>";
                        html += "<td >" + Reference + "</td>";
                        html += "<td >" + InWard + "</td>";
                        html += "<td >" + OutWard + "</td>";
                        html += "<td >" + NewStock + "</td>";
                        html += "</tr>";


                    }
                    html += "</table>";
                    html += "</div>"
                    var newRow = $('<tr><td></td><td colspan="11">' + html + '</td></tr>');
                    $('#tblDrugStockMovementHdr > tbody > tr').eq(rowIndex).after(newRow);
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
}
