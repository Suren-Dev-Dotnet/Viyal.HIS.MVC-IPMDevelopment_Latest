var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
$(document).ready(function () {
    var today = new Date();
    var currentyear = today.getFullYear();
    var onetwentyyearback = currentyear - 120;
    var daterange = onetwentyyearback + ':' + currentyear;

    $('#txtfromdate').datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: daterange,
        dateFormat: 'dd/mm/yy',
        endDate: "today",
        maxDate: today,
    });
    $('#txttodate').datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: daterange,
        dateFormat: 'dd/mm/yy',
        endDate: "today",
        maxDate: today,
    });
    $("#txtfromdate").datepicker('setDate', new Date());
    $("#txttodate").datepicker('setDate', new Date());
});
function InvoiceReportPageLoad() {
    var today = new Date();
    var currentyear = today.getFullYear();
    var onetwentyyearback = currentyear - 120;
    var daterange = onetwentyyearback + ':' + currentyear;

    $('#txtfromdate').datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: daterange,
        dateFormat: 'dd/mm/yy',
        endDate: "today",
        maxDate: today,
    });
    $('#txttodate').datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: daterange,
        dateFormat: 'dd/mm/yy',
        endDate: "today",
        maxDate: today,
    });
    $("#txtfromdate").datepicker('setDate', new Date());
    $("#txttodate").datepicker('setDate', new Date());
}
function SearchData() {
    var fromDate = $("#txtfromdate").val();
    var toDate = $("#txttodate").val();
    var invoiceVatType = $('#ddlinvoicevattype option:selected').text();
    var invoiceType = $('#ddlinvoicetype option:selected').text();


    //$.ajax({
    //    type: "Get",
    //    url: rootUrl + "/api/InvoiceReport/GetInvoiceReportsDeatislByDate?FromDate=" + fromDate + "&ToDate=" + toDate + "&invoiceVatType=" + invoiceVatType + "&invoiceType=" + invoiceType,
    //    contentType: "application/json; charset=utf-8",
    //    dataType: "json",
    //    success: BindInvoiceReport()


    //})
    $.ajax({
        url: rootUrl + "/api/InvoiceReport/GetInvoiceReportsDeatislByDate?FromDate=" + fromDate + "&ToDate=" + toDate + "&invoiceVatType=" + invoiceVatType + "&invoiceType=" + invoiceType,
        type: "Get",
        contentType: "application/json; charset=utf-8",
        dataType: 'json',
        success: function (response) {
            BindInvoiceReport(response)
        },
        failure: function (response) {
            alert(response);
        },
        error: function (response) {
            alert(response);
        }
    });

}


function BindInvoiceReport(response) {
    $("#tblInvoiceReport tbody").empty();
    html = "";
    //var arr = ['PH_SupplierName', 'PH_IN_SUPP_INVNO', 'PH_IN_INV_CONVERTDT', 'InvoiceType', 'InvoiceGSTType', 'Amount', 'Tax', 'NetAmount']

    for (i = 0; i < response.length; i++) {
        html += "<tr>"
        html += "<td>" + response[i].PH_SupplierName + "</td>";
        html += "<td>" + response[i].PH_IN_SUPP_INVNO + "</td>";
        html += "<td>" + response[i].PH_IN_INV_CONVERTDT + "</td>";
        html += "<td>" + response[i].InvoiceType + "</td>";
        html += "<td>" + response[i].InvoiceGSTType + "</td>";
        html += "<td>" + response[i].Amount + "</td>";
        html += "<td>" + response[i].Tax + "</td>";
        html += "<td>" + response[i].NetAmount + "</td>";
        html += "<tr>";

        $("#tblInvoiceReport tbody").append(html);
    }
}
function write_headers_to_excel() {
    str = "";

    var myTableHead = document.getElementById('tblInvoiceReport');
    var rowCount = myTableHead.rows.length;
    var colCount = myTableHead.getElementsByTagName("tr")[0].getElementsByTagName("th").length;

    //var ExcelApp = new ActiveXObject("Scripting.FileSystemObject");
    //ExcelApp.visible = true;
    var ExcelSheet = new ActiveXObject("D:\\Book1.xlsx");
    ExcelSheet.Application.Visible = true;

    for (var i = 0; i < rowCount; i++) {
        for (var j = 0; j < colCount; j++) {
            str = myTableHead.getElementsByTagName("tr")[i].getElementsByTagName("th")[j].innerHTML;
            ExcelSheet.ActiveSheet.Cells(i + 1, j + 1).Value = str;
        }
    }

}

function Print() {
    var html = "";
    var fromDate = $("#txtfromdate").val();
    var toDate = $("#txttodate").val();
    html += "<hr>";
    html += "<div style='text-align: Center;font-size:20px;font-weight:bold;'>Invoice Report</div><br />";
    html += "<div style='text-align: Center;'>From " + fromDate + " To " + toDate + "</div><br />";
    html += "<hr>";
    html += "<br />";
    html += "<table style='font-size:small;border-collapse: collapse;'>";
    //html += "<thead>";
    //html += "<tr>";
    //html += "<td style='padding-right: 10px;'>Supplier Name</td> ";
    //html += "<td style='padding-right: 10px;'> Invoice Number </td> ";
    //html += "<td style='padding-right: 10px;'> Invoice Date </td> ";
    //html += "<td style='padding-right: 10px;'> Vat Type </td> ";
    //html += "<td style='padding-right: 10px;'> Amount </td> ";
    //html += "<td style='padding-right: 30px;'> TAX </td> ";
    //html += "<td style='padding-right: 30px;'> Net Amount </td> ";
    //html += "</tr> ";
    //html += "</thead> ";
    html += "<tbody> ";

    //var rows = document.getElementsByTagName("tbody")[0].rows;

    //var td = rows[i].getElementsByTagName("td")[i];
    /*  var table = document.getElementById("tblInvoiceReport ");*/
    var table = document.getElementById('tblInvoiceReport');
    /*var Cells = Row.getElementsByTagName("td");*/
    for (var i = 0, row; row = table.rows[i]; i++) {
        console.dir(row.cells)
        html += "<tr>"
        for (var j = 0; j < row.cells.length; j++) {
            html += "<td>" + row.cells[j].textContent + "</td>";
        }
        html += "<tr>";

        //if (row.cells && row.cells.length) {

        //    html += "<td>" + row.cells[0].textContent + "</td>";
        //    html += "<td>" + row.cells[1].textContent + "</td>";
        //    html += "<td>" + row.cells[2].textContent + "</td>";
        //    html += "<td>" + row.cells[3].textContent + "</td>";
        //    html += "<td>" + row.cells[4].textContent + "</td>";
        //    html += "<td>" + row.cells[5].textContent + "</td>";
        //    html += "<td>" + row.cells[6].textContent + "</td>";
        //    html += "<td>" + row.cells[7].textContent + "</td>";

        //}



    }
    html += "</tbody> ";
    html += " </table  > ";
    var table = document.getElementById('review-products');

    sessionStorage.setItem("PrintDetails", html);
    openRequestedPopup()
}
function openRequestedPopup() {
    var url = rootUrl + "/Home/Print";
    window.open(url, '_blank');
    sessionStorage.setItem("PrintDetails", "");
}

//function Print() {
//    var rows = document.getElementsByTagName("tbody")[0].rows;
//    for (var i = 0; i < rows.length; i++) {
//        var td = rows[i].getElementsByTagName("td")[i];
//        console.log(td)
//    }
//}
function downloadReport() {
    var tab_text = "<table border='2px'><tr>";
    var a = document.createElement('a');
    var tab = document.getElementById('tblInvoiceReport');// id of table
    var data_type = 'data:application/vnd.ms-excel';
    var filename = "InvoiceExport";
    for (j = 0; j < tab.rows.length; j++) {
        tab_text = tab_text + tab.rows[j].innerHTML + "</tr>";
    }

    tab_text = tab_text.trim() + "</table>";
    //tab_text = tab_text.replace(/<img[^>]*>/gi, ""); // remove if u want images in your table
    //tab_text = tab_text.replace(/<input[^>]*>|<\/input>/gi, "");// reomves input params
    //tab_text = tab_text.replace(/<select[^>]*>|<\/select>/gi, "");
    //tab_text = tab_text.replace(/<option[^>]*>|<\/option>/gi, "");

    a.href = data_type + ', ' + encodeURIComponent(tab_text);
    a.download = filename + '.xls';
    a.click();


}
function GotoLogin() {
    try {
        window.location.href = "/Login/Login";
    }
    catch (e) {
    }
}

function Clear() {
    $("#tblInvoiceReport tbody").empty();
    var today = new Date();
    var currentyear = today.getFullYear();
    var onetwentyyearback = currentyear - 120;
    var daterange = onetwentyyearback + ':' + currentyear;

    $('#txtfromdate').datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: daterange,
        dateFormat: 'dd/mm/yy',
        endDate: "today",
        maxDate: today,
    });
    $('#txttodate').datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: daterange,
        dateFormat: 'dd/mm/yy',
        endDate: "today",
        maxDate: today,
    });
    $("#txtfromdate").datepicker('setDate', new Date());
    $("#txttodate").datepicker('setDate', new Date());

}