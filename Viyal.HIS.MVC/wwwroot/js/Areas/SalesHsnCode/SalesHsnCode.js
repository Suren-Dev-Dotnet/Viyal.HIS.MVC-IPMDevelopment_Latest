var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
$(document).ready(function () {
    GetHSNStoreName();
    var today = new Date();
    var currentyear = today.getFullYear();
    var onetwentyyearback = currentyear - 120;
    var daterange = onetwentyyearback + ':' + currentyear;

    $('#txtHsnCodeFromDate').datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: daterange,
        dateFormat: 'dd/mm/yy',
        endDate: "today",
        maxDate: today,
    });
    $('#txtHsnCodeToDate').datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: daterange,
        dateFormat: 'dd/mm/yy',
        endDate: "today",
        maxDate: today,
    });
});
function GetHSNStoreName() {
    $.ajax({
        url: "/Pharma/Invoice/GetStoreName",
        type: "GET",
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    var HIS_PH_STOREMASTER = response[PCHeader].HIS_PH_STOREMASTER;
                    var HIS_PH_STORENAME = response[PCHeader].HIS_PH_STORENAME;
                    $('#drpHSNPharmacy')
                        .append($("<option></option>").val(HIS_PH_STORENAME).html(HIS_PH_STORENAME));
                }
            }
        }
    });
}
function BindHsnCodeSalesTax() {
    try {
        var fromdate = $("#txtHsnCodeFromDate").val();
        var todate = $("#txtHsnCodeToDate").val();
        var StoreName = $("#drpHSNPharmacy").val();
        $.ajax({
            url: rootUrl + "/api/SalesTaxApi/GetSalesTaxByHSNCode",
            type: "GET",
            data: {
                StartDate: fromdate,
                EndDate: todate,
                StoreName: StoreName
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response.SalesTax.length > 0) {
                    var html = "";
                    $("#tblHsnCodeReprot tbody").empty();
                    for (PCHeader = 0; PCHeader < response.SalesTax.length; PCHeader++) {
                        var PH_ITEM_HSNCODE = response.SalesTax[PCHeader].PH_ITEM_HSNCODE;
                        var PH_ITEM_DRUGNAME_BRAND = response.SalesTax[PCHeader].PH_ITEM_DRUGNAME_BRAND;
                        var TotalQty = response.SalesTax[PCHeader].TotalQty;
                        var TotalAmount = response.SalesTax[PCHeader].TotalAmount;
                        var TotalValue = response.SalesTax[PCHeader].TotalValue;
                        var TaxPrec = response.SalesTax[PCHeader].TaxPrec;
                        var TotalTaxValue = response.SalesTax[PCHeader].TotalTaxValue;
                        var TaxDivided = response.SalesTax[PCHeader].TaxDivided;
                        var PH_ITEM_DRUG_UOM = response.SalesTax[PCHeader].PH_ITEM_DRUG_UOM;
                        html += "<tr>";
                        html += "<td>" + PH_ITEM_HSNCODE + "</td>";
                        html += "<td>" + PH_ITEM_DRUGNAME_BRAND + "</td>";
                        html += "<td>Goods</td>";
                        html += "<td>" + PH_ITEM_DRUG_UOM + "</td>";;
                        html += "<td>" + TotalQty + "</td>";
                        html += "<td class='NetAmt'>" + TotalAmount + "</td>";
                        html += "<td>" + TaxPrec + "</td>";
                        html += "<td class='Amount'>" + TotalValue + "</td>";
                        html += "<td class='CGST'>" + TaxDivided + "</td>";
                        html += "<td class='SGST'>" + TaxDivided + "</td>";
                        html += "<td class='TotalTax'>" + TotalTaxValue + "</td>";
                        html += "</tr>";
                    }
                    $("#tblHsnCodeReprot tbody").append(html);
                    html = "";
                    CollectionConsolidate();
                    html += "<tr>";
                    html += "<td>Total</td>";
                    html += "<td></td>";
                    html += "<td></td>";
                    html += "<td></td>";;
                    html += "<td></td>";
                    html += "<td>" + $("#hidNetAmt").val() + "</td>";
                    html += "<td></td>";
                    html += "<td>" + $("#hidAmount").val() + "</td>";
                    html += "<td>" + $("#hidCGST").val() + "</td>";
                    html += "<td>" + $("#hidSGST").val() + "</td>";
                    html += "<td>" + $("#hidGST").val() + "</td>";
                    html += "</tr>";
                    $("#tblHsnCodeReprot tbody").append(html);
                    if (response.Return.length > 0) {
                        html = "";
                        $("#tblReturnHsnCodeReprot tbody").empty();
                        for (PCHeader = 0; PCHeader < response.Return.length; PCHeader++) {
                            var PH_ITEM_HSNCODE = response.Return[PCHeader].PH_ITEM_HSNCODE;
                            var PH_ITEM_DRUGNAME_BRAND = response.Return[PCHeader].PH_ITEM_DRUGNAME_BRAND;
                            var TotalQty = response.Return[PCHeader].TotalQty;
                            var TotalAmount = response.Return[PCHeader].TotalAmount;
                            var TotalValue = response.Return[PCHeader].TotalValue;
                            var TaxPrec = response.Return[PCHeader].TaxPrec;
                            var TotalTaxValue = response.Return[PCHeader].TotalTaxValue;
                            var TaxDivided = response.Return[PCHeader].TaxDivided;
                            var PH_ITEM_DRUG_UOM = response.Return[PCHeader].PH_ITEM_DRUG_UOM;
                            html += "<tr>";
                            html += "<td>" + PH_ITEM_HSNCODE + "</td>";
                            html += "<td>" + PH_ITEM_DRUGNAME_BRAND + "</td>";
                            html += "<td>Goods</td>";
                            html += "<td>" + PH_ITEM_DRUG_UOM + "</td>";;
                            html += "<td>" + TotalQty + "</td>";
                            html += "<td class='RNetAmt'>" + TotalAmount + "</td>";
                            html += "<td>" + TaxPrec + "</td>";
                            html += "<td class='RAmount'>" + TotalValue + "</td>";
                            html += "<td class='RCGST'>" + TaxDivided + "</td>";
                            html += "<td class='RSGST'>" + TaxDivided + "</td>";
                            html += "<td class='RTotalTax'>" + TotalTaxValue + "</td>";
                            html += "</tr>";
                        }
                        $("#tblReturnHsnCodeReprot tbody").append(html);
                        html = "";
                        RetrunCollectionConsolidate();
                        html += "<tr>";
                        html += "<td>Total</td>";
                        html += "<td></td>";
                        html += "<td></td>";
                        html += "<td></td>";;
                        html += "<td></td>";
                        html += "<td>" + $("#RhidNetAmt").val() + "</td>";
                        html += "<td></td>";
                        html += "<td>" + $("#RhidAmount").val() + "</td>";
                        html += "<td>" + $("#RhidCGST").val() + "</td>";
                        html += "<td>" + $("#RhidSGST").val() + "</td>";
                        html += "<td>" + $("#RhidGST").val() + "</td>";
                        html += "</tr>";
                        $("#tblReturnHsnCodeReprot tbody").append(html);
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
function downloadHsnSalesReport() {
    try {
        var tab_text = "<h4>Sales</h4><br /><table border='2px'><tr>";
        var a = document.createElement('a');
        var tab = document.getElementById('tblHsnCodeReprot');// id of table
        var data_type = 'data:application/vnd.ms-excel';
        var filename = "HsnSalesTaxReport";
        for (j = 0; j < tab.rows.length; j++) {
            tab_text = tab_text + tab.rows[j].innerHTML + "</tr>";
        }
        tab_text = tab_text.trim() + "</table><br />";

        var tab_text1 = "<h4>Sales Return</h4><br /><table border='2px'><tr>";
        var tab1 = document.getElementById('tblReturnHsnCodeReprot');// id of table
        for (z = 0; z < tab1.rows.length; z++) {
            tab_text1 = tab_text1 + tab1.rows[z].innerHTML + "</tr>";
        }
        tab_text1 = tab_text1.trim() + "</table><br />";
        tab_texts = tab_text + tab_text1;
        a.href = data_type + ', ' + encodeURIComponent(tab_texts);
        a.download = filename + '.xls';
        a.click();
    }
    catch (e) {
        alert('No Data Found');
    }

}
function CollectionConsolidate() {
    var NetAmtCells = document.getElementsByClassName("NetAmt"); //returns a list with all the elements that have class 'priceCell'
    var NetAmt = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < NetAmtCells.length; i++) {
        if (NetAmtCells[i].innerHTML != "") {
            var thisPrice = parseFloat(NetAmtCells[i].innerHTML); //get inner text of this cell in number format
            NetAmt = NetAmt + thisPrice;
        }
    };
    NetAmt = NetAmt.toFixed(2);
    $("#hidNetAmt").val(NetAmt);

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

    var CGSTCells = document.getElementsByClassName("CGST"); //returns a list with all the elements that have class 'priceCell'
    var CGST = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < CGSTCells.length; i++) {
        if (CGSTCells[i].innerHTML != "") {
            var thisPrice = parseFloat(CGSTCells[i].innerHTML); //get inner text of this cell in number format
            CGST = CGST + thisPrice;
        }
    };
    CGST = CGST.toFixed(2);
    $("#hidCGST").val(CGST);
    $("#hidSGST").val(CGST);

    var TotalTaxCells = document.getElementsByClassName("TotalTax"); //returns a list with all the elements that have class 'priceCell'
    var TotalTax = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < TotalTaxCells.length; i++) {
        if (TotalTaxCells[i].innerHTML != "") {
            var thisPrice = parseFloat(TotalTaxCells[i].innerHTML); //get inner text of this cell in number format
            TotalTax = TotalTax + thisPrice;
        }
    };
    TotalTax = TotalTax.toFixed(2);
    $("#hidGST").val(TotalTax);
}
function RetrunCollectionConsolidate() {
    var NetAmtCells = document.getElementsByClassName("RNetAmt"); //returns a list with all the elements that have class 'priceCell'
    var NetAmt = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < NetAmtCells.length; i++) {
        if (NetAmtCells[i].innerHTML != "") {
            var thisPrice = parseFloat(NetAmtCells[i].innerHTML); //get inner text of this cell in number format
            NetAmt = NetAmt + thisPrice;
        }
    };
    NetAmt = NetAmt.toFixed(2);
    $("#RhidNetAmt").val(NetAmt);

    var AmountCells = document.getElementsByClassName("RAmount"); //returns a list with all the elements that have class 'priceCell'
    var Amount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < AmountCells.length; i++) {
        if (AmountCells[i].innerHTML != "") {
            var thisPrice = parseFloat(AmountCells[i].innerHTML); //get inner text of this cell in number format
            Amount = Amount + thisPrice;
        }
    };
    Amount = Amount.toFixed(2);
    $("#RhidAmount").val(Amount);

    var CGSTCells = document.getElementsByClassName("RCGST"); //returns a list with all the elements that have class 'priceCell'
    var CGST = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < CGSTCells.length; i++) {
        if (CGSTCells[i].innerHTML != "") {
            var thisPrice = parseFloat(CGSTCells[i].innerHTML); //get inner text of this cell in number format
            CGST = CGST + thisPrice;
        }
    };
    CGST = CGST.toFixed(2);
    $("#RhidCGST").val(CGST);
    $("#RhidSGST").val(CGST);

    var TotalTaxCells = document.getElementsByClassName("RTotalTax"); //returns a list with all the elements that have class 'priceCell'
    var TotalTax = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < TotalTaxCells.length; i++) {
        if (TotalTaxCells[i].innerHTML != "") {
            var thisPrice = parseFloat(TotalTaxCells[i].innerHTML); //get inner text of this cell in number format
            TotalTax = TotalTax + thisPrice;
        }
    };
    TotalTax = TotalTax.toFixed(2);
    $("#RhidGST").val(TotalTax);
}