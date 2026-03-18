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
function BindAllSalesTaxData() {
    try {
        var fromdate = $("#txtfromdate").val();
        var todate = $("#txttodate").val();
        $.ajax({
            url: rootUrl + "/api/SalesTaxApi/GetSalesTaxByDate",
            type: "GET",
            data: {
                StartDate: fromdate,
                EndDate: todate
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                $("#tblSalesSummaryTotal tbody").empty();
                if (response.Header.length > 0) {
                    var html = "";
                    $("#tblSalesSummaryTotal tbody").empty();
                    $("#tblSalesTaxConsolidate tbody").empty();
                    for (PCHeader = 0; PCHeader < response.SalesTax.length; PCHeader++) {
                        var BillDate = response.SalesTax[PCHeader].BillDate;
                        var Amount = response.SalesTax[PCHeader].Amount;
                        var GST = response.SalesTax[PCHeader].GST;
                        html += "<tr>";
                        html += "<td>" + BillDate + "</td>";
                        html += "<td class='CAmount'>" + Amount + "</td>";
                        html += "<td class='GST'>" + GST + "</td>";
                        html += "<td  onclick='OnselectedPatientsRowforAccPost(this)' style='text-align: center;cursor: pointer; ' > Export </td>";
                        html += "</tr>";
                        $("#tblSalesTaxConsolidate tbody").append(html);
                        html = "";
                    }
                    html = "";
                    CollectionConsolidate();
                    html += "<tr>";
                    html += "<td>Total</td>";
                    html += "<td>" + $("#hidCAmount").val() + "</td>";
                    html += "<td>" + $("#hidGST").val() + "</td>";
                    html += "</tr>";
                    $("#tblSalesTaxConsolidate tbody").append(html);
                    html = "";
                    for (PCHeader = 0; PCHeader < response.Header.length; PCHeader++) {
                        var TaxPer = response.Header[PCHeader].TaxPer;
                        var Amount = response.Header[PCHeader].Amount;
                        var CGST = response.Header[PCHeader].CGST;
                        var SGST = response.Header[PCHeader].SGST;
                        var NetAmount = response.Header[PCHeader].Amount;
                        html += "<tr>";
                        //html += "<td>" + Sno + "</td>";
                        html += "<td> GST " + TaxPer + " %</td>";
                        html += "<td class='Amount'>" + Amount + "</td>";
                        html += "<td class='CGST'>" + CGST + "</td>";
                        html += "<td class='SGST'>" + SGST + "</td>";
                        html += "<td class='NetAmt' style='display:none;'>" + NetAmount + "</td>";
                        html += "</tr>";
                        $("#tblSalesSummaryTotal tbody").append(html);
                        html = "";
                    }
                    CollectionTotalCalculation();
                    html = "";
                    html += "<tr>";
                    html += "<td>Total</td>";
                    html += "<td>" + $("#hidAmount").val() + "</td>";
                    html += "<td>" + $("#hidCGST").val() + "</td>";
                    html += "<td>" + $("#hidSGST").val() + "</td>";
                    html += "<td  style='display:none;'>" + $("#hidNetAmt").val() + "</td>";
                    html += "</tr>";
                    $("#tblSalesSummaryTotal tbody").append(html);
                    if (response.Return.length > 0) {
                        var html = "";
                        $("#tblReturnSummaryTotal tbody").empty();
                        for (PCHeader = 0; PCHeader < response.Return.length; PCHeader++) {
                            var GST = response.Return[PCHeader].GST;
                            var Amount = response.Return[PCHeader].Amount;
                            var CGST = response.Return[PCHeader].CGST;
                            var SGST = response.Return[PCHeader].SGST;
                            var NetAmount = response.Return[PCHeader].NetAmount;
                            html += "<tr>";
                            html += "<td> GST " + GST + " %</td>";
                            html += "<td>" + Amount + "</td>";
                            html += "<td>" + CGST + "</td>";
                            html += "<td>" + SGST + "</td>";
                            html += "<td>" + NetAmount + "</td>";
                            html += "</tr>";
                            $("#tblReturnSummaryTotal tbody").append(html);
                            html = "";
                        }
                    }
                }

            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    catch (e) {
        console.log(e);
    }
}
function Cancel() {
    try {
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
        BindAllSalesTaxData();
    }
    catch (e) {

    }
}
function PrintSalesTax() {
    try {
        var fromdate = $("#txtfromdate").val();
        var todate = $("#txttodate").val();
        $.ajax({
            url: rootUrl + "/api/SalesTaxApi/GetSalesTax",
            type: "GET",
            data: {
                StartDate: fromdate,
                EndDate: todate
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                var xmlDoc = $.parseXML(response);
                var xml = $(xmlDoc);
                var Sales = xml.find("Sales");
                if (Sales.length > 3) {
                    var html = "<div style='font-size:large;width:100%;height: 30px;text-align:center;text-decoration:underline;'><span><b>Sales Tax Report</b></span></div>";
                    html += "<table id='tblInvoice' class='table-striped table table-bordered  table-hover' border=1  style='color:black;font-size:13px;border-collapse:collapse;'>";
                    html += "<thead><th>Date</th><th>Amount</th><th>Tax</th></thead>";
                    $(response).find("Sales").each(function () {
                        var Date = ($(this).find("Date").text());
                        var Amount = ($(this).find("Amount").text());
                        if (Amount == "0") {
                            Amount = "";
                        }
                        var Tax = ($(this).find("Tax").text());
                        html += "<tr>";
                        html += "<td>" + Date + "</td>";
                        html += "<td>" + Amount + "</td>";
                        html += "<td >" + Tax + "</td>";
                        html += "</tr>";
                    });
                    html += "</table>";

                    html += "<br/>";
                    html += "<table id='tblSummary' class='table-striped table table-bordered  table-hover' border=1 style='color:black;font-size:13px;border-collapse:collapse;'>";
                    html += "<thead><th>Group</th><th>Amount</th><th>Tax</th></thead>";
                    $(response).find("Group").each(function () {
                        var GroupName = ($(this).find("GroupName").text());
                        var Amount = ($(this).find("Amount").text());
                        var Tax = ($(this).find("Tax").text());
                        html += "<tr>";
                        html += "<td>" + GroupName + "</td>";
                        html += "<td>" + Amount + "</td>";
                        html += "<td >" + Tax + "</td>";
                        html += "</tr>";
                    });
                    html += "</table>";
                    sessionStorage.setItem("PrintDetails", html);
                    openRequestedPopup();
                }
                else {
                    alert('No Data Found');
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    catch (e) {

    }
}
function openRequestedPopup() {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    var url = rootUrl + '/Pharmacy/SalesTax/Print';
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
function CollectionTotalCalculation() {
    var AmountCells = document.getElementsByClassName("Amount"); //returns a list with all the elements that have class 'priceCell'
    var Amount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < AmountCells.length; i++) {
        if (AmountCells[i].innerHTML != "") {
            var thisPrice = parseFloat(AmountCells[i].innerHTML); //get inner text of this cell in number format
            Amount = Amount + thisPrice;
        }
    };
    Amount = Amount.toFixed(2);
    $("#hidAmount").val(Amount);

    var TaxCells = document.getElementsByClassName("CGST"); //returns a list with all the elements that have class 'priceCell'
    var Tax = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < TaxCells.length; i++) {
        if (TaxCells[i].innerHTML != "") {
            var thisPrice = parseFloat(TaxCells[i].innerHTML); //get inner text of this cell in number format
            Tax = Tax + thisPrice;
        }
    };
    Tax = Tax.toFixed(2);
    $("#hidCGST").val(Tax);

    var RoundAmountCells = document.getElementsByClassName("SGST"); //returns a list with all the elements that have class 'priceCell'
    var RoundAmount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < RoundAmountCells.length; i++) {
        if (RoundAmountCells[i].innerHTML != "") {
            var thisPrice = parseFloat(RoundAmountCells[i].innerHTML); //get inner text of this cell in number format
            RoundAmount = RoundAmount + thisPrice;
        }
    };
    RoundAmount = RoundAmount.toFixed(2);
    $("#hidSGST").val(RoundAmount);

    var NetAmountCells = document.getElementsByClassName("NetAmt"); //returns a list with all the elements that have class 'priceCell'
    var NetAmount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < NetAmountCells.length; i++) {
        if (NetAmountCells[i].innerHTML != "") {
            var thisPrice = parseFloat(NetAmountCells[i].innerHTML); //get inner text of this cell in number format
            NetAmount = NetAmount + thisPrice;
        }
    };
    NetAmount = NetAmount.toFixed(2);
    $("#hidNetAmt").val(NetAmount);
}
function CollectionConsolidate() {
    var AmountCells = document.getElementsByClassName("CAmount"); //returns a list with all the elements that have class 'priceCell'
    var Amount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < AmountCells.length; i++) {
        if (AmountCells[i].innerHTML != "") {
            var thisPrice = parseFloat(AmountCells[i].innerHTML); //get inner text of this cell in number format
            Amount = Amount + thisPrice;
        }
    };
    Amount = Amount.toFixed(2);
    $("#hidCAmount").val(Amount);

    var TaxCells = document.getElementsByClassName("GST"); //returns a list with all the elements that have class 'priceCell'
    var Tax = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < TaxCells.length; i++) {
        if (TaxCells[i].innerHTML != "") {
            var thisPrice = parseFloat(TaxCells[i].innerHTML); //get inner text of this cell in number format
            Tax = Tax + thisPrice;
        }
    };
    Tax = Tax.toFixed(2);
    $("#hidGST").val(Tax);
}
function OnselectedPatientsRowforAccPost(e) {
    try {
        var fromdate = $("#txtfromdate").val();
        var todate = $("#txttodate").val();
        $.ajax({
            url: rootUrl + "/api/SalesTaxApi/GetSalesTaxXmlImport",
            type: "GET",
            data: {
                StartDate: fromdate,
                EndDate: todate
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {

            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    catch (e) {
        console.log(e);
    }
}