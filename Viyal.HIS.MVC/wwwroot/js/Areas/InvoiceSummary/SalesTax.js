var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
$(document).ready(function () {
    Pageload();
});
function Pageload() {
    try {
        let startYear = 1950;
        let startmonth = 1;
        let endYear = new Date().getFullYear();
        let endmonth = new Date().getMonth() + 2;
        for (i = endYear; i > startYear; i--) {
            $('#fromyearpicker').append($('<option />').val(i).html(i));
        }
        for (i = endYear; i > startYear; i--) {
            $('#toyearpicker').append($('<option />').val(i).html(i));
        }
        for (i = startmonth; i < endmonth; i++) {
            $('#frommonthpicker').append($('<option />').val(i).html(i));
        }
        for (i = startmonth; i < endmonth; i++) {
            $('#tomonthpicker').append($('<option />').val(i).html(i));
        }
    }
    catch (e) {

    }
}
function FromyearChange() {
    try {
        var fromyear = $("#fromyearpicker").val();
        var endYear = new Date().getFullYear();
        if (fromyear == endYear) {
            let startmonth = 1;
            let endmonth = new Date().getMonth() + 2;
            $('#frommonthpicker').empty();
            for (i = startmonth; i < endmonth; i++) {
                $('#frommonthpicker').append($('<option />').val(i).html(i));
            }
        }
        else {
            let startmonth = 1;
            let endmonth = 13;
            $('#frommonthpicker').empty();
            for (i = startmonth; i < endmonth; i++) {
                $('#frommonthpicker').append($('<option />').val(i).html(i));
            }
        }
    }
    catch (e) {

    }
}
function ToyearChange() {
    try {
        var toyear = $("#toyearpicker").val();
        var endYear = new Date().getFullYear();
        if (toyear == endYear) {
            let startmonth = 1;
            let endmonth = new Date().getMonth() + 2;
            $('#tomonthpicker').empty();
            for (i = startmonth; i < endmonth; i++) {
                $('#tomonthpicker').append($('<option />').val(i).html(i));
            }
        }
        else {
            let startmonth = 1;
            let endmonth = 13;
            $('#tomonthpicker').empty();
            for (i = startmonth; i < endmonth; i++) {
                $('#tomonthpicker').append($('<option />').val(i).html(i));
            }
        }
    }
    catch (e) {

    }
}
function BindInvoice() {
    try {
        var fromyear = $("#fromyearpicker").val();
        var toyear = $("#toyearpicker").val();
        var frommonth = $("#frommonthpicker").val();
        var tomonth = $("#tomonthpicker").val();
        $.ajax({
            url: rootUrl + "/api/InvoiceSummaryApi/getAllInvoice",
            type: "GET",
            data: {
                fromyear: fromyear,
                toyear: toyear,
                frommonth: frommonth,
                tomonth: tomonth
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response.Header.length > 0) {
                    $("#Container").html('');
                    var html = "<table id='tblInvoice' class='table  table-bordered table-hover dataTable table-reflow' border=1 cellpadding=3 style='color:black;'>";
                    html += "<thead><th>S.No</th><th>GST No</th><th>Supplier Name</th><th>Invoice Number</th><th>Invoice Date</th>";
                    html += "<th>Tax</th><th>Net Amount</th><th>SGST</th><th>CGST</th></thead>";
                    for (PCHeader = 0; PCHeader < response.Header.length; PCHeader++) {
                        var ID = response.Header[PCHeader].ID;
                        var GSTNO = response.Header[PCHeader].PH_Supplier_GSTRegNo;
                        var SupplierName = response.Header[PCHeader].SupplierName;
                        var SupplierInvoiceNum = response.Header[PCHeader].SupplierInvoiceNum;
                        var SupplierInvoiceDate = response.Header[PCHeader].SupplierInvoiceDate;
                        var InvoiceTax = response.Header[PCHeader].RowTax;
                        var InvoiceNetAmt = response.Header[PCHeader].RowNetAmount;
                        var SGST = response.Header[PCHeader].SGST;
                        var CGST = response.Header[PCHeader].IGST;

                        html += "<tr>";
                        html += "<td>" + ID + "</td>";
                        html += "<td>" + GSTNO + "</td>";
                        html += "<td>" + SupplierName + "</td>";
                        html += "<td >" + SupplierInvoiceNum + "</td>";
                        html += "<td >" + SupplierInvoiceDate + "</td>";
                        html += "<td>" + InvoiceTax + "</td>";
                        html += "<td>" + InvoiceNetAmt + "</td>";
                        html += "<td>" + SGST + "</td>";
                        html += "<td>" + CGST + "</td>";
                        html += "</tr>";
                    }
                    html += "</table>";
                    $("#Container").html(html);
                    if (response.Deatils.length > 0) {
                        $("#Summary").html('');
                        var html = "<table id='tblInvoiceSummary' class='table  table-bordered table-hover dataTable table-reflow' border=1 cellpadding=3 style='color:black;'>";
                        html += "<thead><th>Group</th><th>Amount</th><th>Tax</th>";
                        html += "<th>Net Amt</th></thead>";
                        for (PCDetails = 0; PCDetails < response.Deatils.length; PCDetails++) {
                            var VatGroup = response.Deatils[PCDetails].VatGroup;
                            var Amount = response.Deatils[PCDetails].Amount;
                            var Tax = response.Deatils[PCDetails].Tax;
                            var NetAmt = response.Deatils[PCDetails].NetAmt;
                            html += "<tr>";
                            html += "<td>" + VatGroup + "</td>";
                            html += "<td >" + Amount + "</td>";
                            html += "<td >" + Tax + "</td>";
                            html += "<td>" + NetAmt + "</td>";
                            html += "</tr>";
                        }
                        html += "</table>";
                        $("#Summary").html(html);
                    }
                }
                else {
                    $("#Container").html('');
                    $("#Summary").html('');
                    alert('No data Found');
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    catch (e) {

    }
}