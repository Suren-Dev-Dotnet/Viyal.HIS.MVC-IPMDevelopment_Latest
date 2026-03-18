$(document).ready(function () {
    GetSavedInvoiceSupplierMaster();
    dateStockMoveFunction1();
    SearchSIDSupplierDetails();
    SearchSIDDrug();
    OnChangeIsActive();

});
function GetTop50Invoice() {
    $.ajax({
        url: "/Pharma/Invoice/GetTop50Invoice",
        type: "GET",
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                BindTop50Invoice(response);
            }
            else {
                $("#tblSavedInvoice tbody").empty();
            }

        }
    });
}
function BindTop50Invoice(response) {
    if (response.length > 0) {
        var html = "";
        var Sno = 0;
        $("#tblSavedInvoice tbody").empty();
        for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
            Sno = PCHeader + 1;
            var PH_IN_SEQID = response[PCHeader].PH_IN_SEQID;
            var PH_IN_SUPP_INVNO = response[PCHeader].PH_IN_SUPP_INVNO;
            var PH_IN_ENTRYDATE = response[PCHeader].PH_IN_ENTRYDATE;
            var InvoiceType = response[PCHeader].InvoiceType;
            var InvoiceGSTType = response[PCHeader].InvoiceGSTType;
            var PH_SupplierName = response[PCHeader].PH_SupplierName;
            var Amount = response[PCHeader].Amount;
            var Tax = response[PCHeader].Tax;
            var NetAmount = response[PCHeader].NetAmount;
            var DiscountAmt = response[PCHeader].DiscountAmt;
            var PH_INWareHouse = response[PCHeader].PH_INWareHouse;

            html += "<tr>";
            html += "<td><input type='image' style='width:21px;height:21px;' src='" + rootUrl + "/Images/details_open.png' onclick='javascript:return CheckInvoiceSelect(this)'></td>";
            html += "<td>" + Sno + "</td>";
            html += "<td style='display:none;'>" + PH_IN_SEQID + "</td>";
            html += "<td>" + PH_SupplierName + "</td>";
            html += "<td>" + PH_IN_SUPP_INVNO + "</td>";
            html += "<td>" + PH_IN_ENTRYDATE + "</td>";
            html += "<td>" + InvoiceType + "</td>";
            html += "<td>" + InvoiceGSTType + "</td>";
            html += "<td>" + Amount + "</td>";
            html += "<td>" + Tax + "</td>";
            html += "<td>" + DiscountAmt + "</td>";
            html += "<td>" + NetAmount + "</td>";
            html += "<td style='text-align: center;display:none;'>";
            html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteInvoiceRow(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";
            html += "<td style='display:none;'>" + PH_INWareHouse + "</td>";
            html += "<td><input type='button' value='Print' class='btn btn-outline-primary' onclick='PrintSavedInvoiceBySeqID(this);'/></td>";
            html += "</tr>";
        }
        $("#tblSavedInvoice tbody").append(html);
    }

}
function CheckInvoiceSelect(SelectedRow) {
    var row = SelectedRow.parentNode.parentNode;
    var myrow = SelectedRow.parentNode.parentNode;
    var rowIndex = row.rowIndex - 1;
    var PSeqID = row.cells[2].innerHTML;

    var className = myrow.cells[0].getElementsByTagName("input")[0].className;
    if (className === "shown") {
        var imgUrl = rootUrl + "/Images/details_open.png";
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('src', imgUrl);
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('class', 'abc');
        $('#tblSavedInvoice > tbody > tr').eq(rowIndex).next().remove();
    }
    else {
        var imgUrl = rootUrl + "/Images/details_close.png";
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('src', imgUrl);
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('class', 'shown');

        var arg = parseFloat(PSeqID);
        $.ajax({
            url: "/Pharma/Invoice/GetInvoiceDrugDeatils/?SeqID=" + arg + "",
            type: 'Get',
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                var html = "<table id='myTable1' class='table shadow-lg p-3 mb-4 bg-white rounded'>";
                html += "<tr>";
                html += "<thead><th>Brand Name</th><th>Batch</th><th>Expiry Date</th>";
                html += "<th>Quantity</th><th>Free Quantity</th>";
                html += "<th>Purchase Cost</th><th>MRP</th><th>GST</th>";
                html += "</thead>";
                html += "</tr>";
                for (SymCount = 0; SymCount < response.Deatils.length; SymCount++) {
                    var TotalReceivedQty = response.Deatils[SymCount].DrugUnitQty;
                    var PackBillCost = 0;
                    if (response.Deatils[SymCount].PH_INDTL_MRPEACH > 0) {
                        PackBillCost = response.Deatils[SymCount].PH_INDTL_MRPEACH;
                    }
                    else {
                        PackBillCost = response.Deatils[SymCount].BillCost * response.Deatils[SymCount].PackQty;
                    }

                    html += "<tr>";
                    html += "<td>" + response.Deatils[SymCount].PH_ITEM_DRUGNAME_BRAND + "</td>";
                    html += "<td>" + response.Deatils[SymCount].PH_INDTL_DRUGBATCHNO + "</td>";
                    html += "<td>" + response.Deatils[SymCount].PH_INDTL_DRUGEXPIRY + "</td>";
                    html += "<td>" + response.Deatils[SymCount].PH_INDTL_RECVDQTY + "</td>";
                    html += "<td>" + response.Deatils[SymCount].PH_INDTL_BONUSQTY + "</td>";
                    html += "<td>" + response.Deatils[SymCount].PH_INDTL_RATEEACH + "</td>";
                    html += "<td>" + PackBillCost + "</td>";
                    //html += "<td>" + response.Deatils[SymCount].PurchaseCost + "</td>";
                    //html += "<td>" + response.Deatils[SymCount].BillCost + "</td>";
                    html += "<td>" + response.Deatils[SymCount].GST + "</td>";
                    html += "</tr>";
                }
                html += "</table></br>";
                html += "<table id='myTable1' class='table shadow-lg p-3 mb-4 bg-white rounded'>";
                html += "<tr >";
                html += "<thead><th>GST %</th><th>Amount</th><th>Tax</th>";
                html += "<th>Discount Amount</th><th>Total Amount</th>";
                html += "</thead>";
                html += "</tr>";
                for (PsCount = 0; PsCount < response.Summary.length; PsCount++) {
                    var TaxPre = response.Summary[PsCount].GST;
                    var Amt = response.Summary[PsCount].PurAmount;
                    var SummaryTax = response.Summary[PsCount].PurTaxAmount;
                    var SummaryNetAmount = response.Summary[PsCount].PurNetAmount;
                    var SummaryDisAmount = response.Summary[PsCount].PurDisAmount;
                    var NetValue = SummaryNetAmount - SummaryDisAmount;
                    html += "<tr>";
                    html += "<td >" + TaxPre + "</td>";
                    html += "<td >" + Amt + "</td>";
                    html += "<td >" + SummaryTax + "</td>";
                    html += "<td >" + SummaryDisAmount + "</td>";
                    html += "<td >" + NetValue + "</td>";
                    html += "</tr>";
                }
                html += "</table></br>";
                var newRow = $('<tr><td></td><td colspan="11">' + html + '</td></tr>');
                $('#tblSavedInvoice > tbody > tr').eq(rowIndex).after(newRow);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    return false;
}
function PrintSavedInvoiceBySeqID(SelectedRow) {
    try {
        debugger;
        var row = SelectedRow.parentNode.parentNode;
        var SeqID = row.cells[2].innerHTML;

        $.ajax({
            url: "/Pharma/Invoice/GetInvoiceDetailsById?SeqID=" + SeqID,
            type: "GET",
            dataType: "json",
            success: function (response) {
                var html = "";

                if (response.lstHdr.length > 0 && response.lstDtl.length > 0 && response.DtlSummary.length > 0) {
                    var address1 = response.lstHdr[0].PH_Supplier_Address1;
                    var address2 = response.lstHdr[0].PH_Supplier_Address2;
                    if (address1 == undefined) {
                        address1 = ""
                    }
                    if (address2 == undefined) {
                        address2 = ""
                    }
                    var address = address1 + " " + address2;

                    var gst = response.lstHdr[0].PH_Supplier_GSTRegNo;
                    if (gst == undefined) {
                        gst = ""
                    }
                    var email = response.lstHdr[0].PH_Supplier_EmailId;
                    if (email == undefined) {
                        email = "";

                    }
                    var supplierName = response.lstHdr[0].PH_SupplierName;
                    if (supplierName == undefined) {
                        supplierName = "";
                    }
                    var entryDate = response.lstHdr[0].PH_IN_ENTRYDATE;
                    if (entryDate == undefined) {
                        entryDate = "";
                    }

                    var TotalPurAmount = 0;
                    var TotalPurTaxAmount = 0;
                    var TotalPurNetAmount = 0;
                    html += "<table style='font-family:sans-serif;font-size:12px;font-weight:500;'>";
                    html += "<tbody>";
                    html += "<tr>";
                    html += "<td style='width: 196px!important;' > Supplier Invoice Number</td>";
                    html += "<td>:</td>";
                    html += "<td style='width: 341px!important;'>" + response.lstHdr[0].PH_IN_SUPP_INVNO + "</td>";
                    html += "<td style='width: 196px!important;' >Invoice Date</td>";
                    html += "<td>:</td>";
                    html += "<td style='width: 341px!important;'>" + entryDate + "</td>";
                    html += "</tr>";
                    html += "<tr>";
                    html += "<td style='width: 196px!important;' >Supplier Name</td>";
                    html += "<td>:</td>";
                    html += "<td style='width: 341px!important;'>" + supplierName + "</td>";
                    html += "<td style='width: 196px!important;' >Supplier Address</td>";
                    html += "<td>:</td>";
                    html += "<td style='width: 341px!important;'>" + address + "</td>";
                    html += "</tr>";
                    html += "<tr>";
                    html += "<td style='width: 196px!important;' >Supplier GST Number</td>";
                    html += "<td>:</td>";
                    html += "<td style='width: 341px!important;'>" + gst + "</td>";
                    html += "<td style='width: 196px!important;' > Supplier EmailId</td>";
                    html += "<td>:</td>";
                    html += "<td style='width: 341px!important;'>" + email + "</td>";
                    html += "</tr>";
                    html += "</tbody>";
                    html += "</table>";
                    html += "<br/>";



                    html += "<table border='1' style='font-family:sans-serif;font-size:12px;font-weight:500;border-collapse:collapse;width:100%;'>";
                    html += "<thead style='font-weight:bold;'>";
                    html += "<tr>";
                    html += "<td>S.No</td>";
                    html += "<td>Brand Name</td>";
                    html += "<td>Batch</td>";
                    html += "<td>Expiry DT</td>";
                    html += "<td>Pack Qty</td>";
                    html += "<td>Order Qty</td>";
                    html += "<td>Total Purchased Qty</td>";  
                    html += "<td>Free Qty</td>";
                    html += "<td>Purchase Cost</td>";
                    html += "<td>MRP</td>";
                    html += "<td>GST %</td>";
                    html += "<td>Amt</td>";
                    html += "<td>Disc Amt</td>";
                    html += "<td>Total Amt(After Discount)</td>"; 

                    html += "<td>GST Amt</td>";
                    html += "<td>Net Amt</td>";
                    html += "</tr>";
                    html += "</thead>";
                    html += "<tbody>";
                    for (var dtl = 0; dtl < response.lstDtl.length; dtl++) {
                        var sno = dtl + 1;
                        var pamount = parseFloat(response.lstDtl[dtl].PurAmount);
                        TotalPurAmount = TotalPurAmount + parseFloat(response.lstDtl[dtl].PurAmount);
                        TotalPurTaxAmount = TotalPurTaxAmount + parseFloat(response.lstDtl[dtl].PurTaxAmount);
                        TotalPurNetAmount = TotalPurNetAmount + parseFloat(response.lstDtl[dtl].PurNetAmount);
                        var TotalPurDisAmount = parseFloat(response.lstDtl[dtl].PurDiscountAmt);
                        var net = TotalPurNetAmount - TotalPurDisAmount;
                        var netTotal = parseFloat(net);

                        var TotalPurchasedqty = parseFloat(response.lstDtl[dtl].PackType) * parseFloat(response.lstDtl[dtl].PH_INDTL_RECVDQTY);
                        var TotalAmt = parseFloat(response.lstDtl[dtl].PurAmount) - parseFloat(response.lstDtl[dtl].DtlDiscountAmt);

                        var PurTaxAmount = TotalAmt * (parseFloat(response.lstDtl[dtl].GST) / 100);
                        PurNetAmount = TotalAmt + PurTaxAmount;



                        html += "<tr>";
                        html += "<td>" + sno + "</td>";
                        html += "<td>" + response.lstDtl[dtl].PH_ITEM_DRUGNAME_BRAND + "</td>";
                        html += "<td>" + response.lstDtl[dtl].PH_INDTL_DRUGBATCHNO + "</td>";
                        html += "<td>" + response.lstDtl[dtl].PH_INDTL_DRUGEXPIRY + "</td>";
                        html += "<td>" + response.lstDtl[dtl].PackType + "</td>";
                        html += "<td style='text-align: right;'>" + response.lstDtl[dtl].PH_INDTL_RECVDQTY + "</td>";

                        html += "<td style='text-align: right;'>" + TotalPurchasedqty + "</td>";


                        html += "<td style='text-align: right;'>" + response.lstDtl[dtl].PH_INDTL_BONUSQTY + "</td>";
                        html += "<td style='text-align: right;'>" + (TotalAmt/TotalPurchasedqty).toFixed(2) + "</td>";
                        html += "<td style='text-align: right;'>" + response.lstDtl[dtl].BillCost + "</td>";
                        html += "<td style='text-align: right;'>" + response.lstDtl[dtl].GST + "</td>";

                        html += "<td style='text-align: right;'>" + response.lstDtl[dtl].PurAmount.toFixed(2) + "</td>";
                        html += "<td style='text-align: right;'>" + response.lstDtl[dtl].DtlDiscountAmt + "</td>";

                        html += "<td style='text-align: right;'>" + TotalAmt.toFixed(2) + "</td>"; //Total purchased qty


                        //html += "<td style='text-align: right;'>" + response.lstDtl[dtl].PurTaxAmount + "</td>";
                        //html += "<td style='text-align: right;'>" + response.lstDtl[dtl].PurNetAmount + "</td>";

                        html += "<td style='text-align: right;'>" + PurTaxAmount.toFixed(2) + "</td>"; //Tax amount
                        html += "<td style='text-align: right;'>" + PurNetAmount.toFixed(2) + "</td>"; //Net amount

                        html += "</tr>";
                    }

                    html += "</tbody>";
                    html += "</table>";

                    html += "<table style='font-family:sans-serif;font-weight: 500;font-size: 12px;width:100%;'>";
                    html += "<tbody>";

                    var TotalPurAmount = 0;
                    var TotalPurTaxAmount = 0;
                    var TotalPurNetAmount = 0;
                    var TotalPurDisAmount = 0; 
                    var TotalPurchasedQty = 0; 
                    var TotalPurTaxAmountAccumulated = 0; 
                    var TotalAmtAccumulated = 0; 
               
                    for (var dtl = 0; dtl < response.lstDtl.length; dtl++) {                       
                        var pamount = parseFloat(response.lstDtl[dtl].PurAmount);
                        var purTaxAmount = parseFloat(response.lstDtl[dtl].PurTaxAmount);
                        var purNetAmount = parseFloat(response.lstDtl[dtl].PurNetAmount);
                        var purDiscountAmt = parseFloat(response.lstDtl[dtl].PurDiscountAmt);
                        var dtlDiscountAmt = parseFloat(response.lstDtl[dtl].DtlDiscountAmt);
                        var gst = parseFloat(response.lstDtl[dtl].GST);
                        var packType = parseFloat(response.lstDtl[dtl].PackType);
                        var receivedQty = parseFloat(response.lstDtl[dtl].PH_INDTL_RECVDQTY);

                      
                        TotalPurAmount += pamount; 
                        TotalPurTaxAmount += purTaxAmount; 
                        TotalPurNetAmount += purNetAmount; 

                       
                        if (dtl === 1) { 
                            TotalPurDisAmount += purDiscountAmt; 
                        }

                        
                        TotalPurchasedQty += packType * receivedQty;

                        
                        var TotalAmt = pamount - dtlDiscountAmt; 
                        TotalAmtAccumulated += TotalAmt; 

                       
                        var PurTaxAmount = TotalAmt * (gst / 100);
                        TotalPurTaxAmountAccumulated += PurTaxAmount; 
                    }

                  
                    var net1 = TotalAmtAccumulated + TotalPurTaxAmountAccumulated;
                    var netTotal = parseFloat(net1);
                    console.log("Total Amount: ", TotalAmtAccumulated);
                    console.log("Total Tax Amount: ", TotalPurTaxAmountAccumulated);
                    console.log("Net Total: ", netTotal);
                    console.log("Total Purchased Quantity: ", TotalPurchasedQty);
                    console.log("Total Discount Amount: ", TotalPurDisAmount);



                    html += "<tr>";
                    html += "<td style='width: 706px !important;'></td>";
                    html += "<td style='width: 90px !important;'>Amount</td>";
                    html += "<td>:</td>";
                    html += "<td align='right' style='width:80px !important;'>" + TotalPurAmount.toFixed(2) + "</td>";
                    html += "</tr>";

                    html += "<tr>";
                    html += "<td style='width: 706px !important;'></td>";
                    html += "<td style='width: 200px !important;'>Total Discount Amount</td>";
                    html += "<td>:</td>";
                    html += "<td align='right' style='width:80px !important;'>" + TotalPurDisAmount.toFixed(2) + "</td>";
                    html += "</tr>";

                    html += "<tr>";
                    html += "<td></td>";
                    html += "<td style='width: 90px !important;'>Total Amount (After Discount)</td>";
                    html += "<td>:</td>";
                    html += "<td style='text-align: right;'>" + TotalAmtAccumulated.toFixed(2) + "</td>"; 
                    html += "</tr>";

                    html += "<tr>";
                    html += "<td></td>";
                    html += "<td style='width: 90px !important;'>Total GST Amount</td>";
                    html += "<td>:</td>";
                    html += "<td align='right' style='width:80px !important;'>" + TotalPurTaxAmountAccumulated.toFixed(2) + "</td>"; 
                    html += "</tr>";

                    html += "<tr style='font-size:16px !important;'>";
                    html += "<td></td>";
                    html += "<td style='width: 90px !important;'>Net Amount</td>";
                    html += "<td>:</td>";
                    html += "<td align='right' style='width:80px !important;'>" + netTotal.toFixed(2) + "</td>";
                    html += "</tr>";

                    html += "</tbody>";
                    html += "</table>";

                    //html += "<tr>";
                    //html += "<td style='width: 706px !important;'></td>";
                    //html += "<td style='width: 90px !important;' >Total</td>";
                    //html += "<td>:</td>";
                    //html += "<td align='right' style='width:80px !important;'>" + TotalPurAmount.toFixed(3) + "</td>";
                    //html += "</tr>";
                    //html += "<tr>";
                    //html += "<td></td>";
                    //html += "<td style='width: 90px !important;' >GST</td>";
                    //html += "<td>:</td>";
                    //html += "<td align='right' style='width:80px !important;'>" + TotalPurTaxAmount.toFixed(3) + "</td>";
                    //html += "</tr>";
                    //html += "<tr>";
                    //html += "<td style='width: 706px !important;'></td>";
                    //html += "<td style='width: 90px !important;' >Dis Amt</td>";
                    //html += "<td>:</td>";
                    //html += "<td align='right' style='width:80px !important;'>" + TotalPurDisAmount.toFixed(3) + "</td>";
                    //html += "</tr>";
                    //html += "<tr style='font-size:16px !important;' >";
                    //html += "<td></td>";
                    //html += "<td style='width: 90px !important;' >Net Total</td>";
                    //html += "<td>:</td>";
                    //html += "<td align='right' style='width:80px !important;'>" + netTotal.toFixed(3) + "</td>";
                    //html += "</tr>";
                    //html += "</tbody>";
                    //html += "</table>";



                    html += "<br/>";
                    html += "<table border='1' style='font-family:sans-serif;font-size:12px;font-weight:500;border-collapse:collapse;float:left;'>";
                    html += "<thead style='font-weight:bold;'>";
                    html += "<tr>";
                    html += "<td>S.No</td>";
                    html += "<td>GST %</td>";
                    html += "<td>Total Amount(After Discount)</td>";
                    html += "<td>Tax Amount</td>";
                    html += "<td>Discount Amount</td>";
                    html += "<td>Total Amount</td>";
                    html += "</tr>";
                    html += "</thead>";
                    html += "<tbody>";
                    for (var sum = 0; sum < response.DtlSummary.length; sum++) {
                        var sno = sum + 1;
                        var TaxPre = response.DtlSummary[sum].GST;
                        var Amt = response.DtlSummary[sum].PurAmount;
                        var SummaryTax = response.DtlSummary[sum].PurTaxAmount;
                        var SummaryDisAmount = response.DtlSummary[sum].PurDisAmount;
                        var SummaryNetAmount = response.DtlSummary[sum].PurNetAmount;
                        var netAmount = SummaryNetAmount - SummaryDisAmount;
                        html += "<tr>";
                        html += "<td>" + sno + "</td>";
                        html += "<td>" + TaxPre + "</td>";
                        html += "<td style='text-align: right;'>" + Amt.toFixed(2) + "</td>";
                        html += "<td style='text-align: right;'>" + SummaryTax + "</td>";
                        html += "<td style='text-align: right;'>" + SummaryDisAmount + "</td>";
                        html += "<td style='text-align: right;'>" + netAmount.toFixed(2) + "</td>";
                        html += "</tr>";
                    }

                    html += "</tbody>";
                    html += "</table>";
                }

                sessionStorage.setItem("PrintDetails", html);
                openSavedInvoiceRequestedPopup();
            },
            error: function (response) { console.log(response); }
        });
    }
    catch (e) { }
}
function openSavedInvoiceRequestedPopup() {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    var url = rootUrl + '/Pharmacy/Dispense/print';
    window.open(url, '_blank');
    sessionStorage.setItem("PrintDetails", "");
}
function OnChangeSavedInvoiceSupplier() {
    var SupplierID = $("#ddlSavedInvoiceListSuplier").val();
    GetSupplierTop50Invoice(SupplierID);
}
function GetSavedInvoiceSupplierMaster() {
    $.ajax({
        url: "/Pharma/Invoice/GetAllSupplierMaster",
        type: "GET",
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    var PH_SupplierID = response[PCHeader].PH_SupplierID;
                    var PH_SupplierName = response[PCHeader].PH_SupplierName;
                    $('#ddlSavedInvoiceListSuplier')
                        .append($("<option></option>").val(PH_SupplierID).html(PH_SupplierName));
                }
            }
        }
    });
}
function GetSupplierTop50Invoice(SupplierID) {
    $.ajax({
        url: "/Pharma/Invoice/GetSupplierTop50Invoice",
        type: "GET",
        data: {
            SupplierID: SupplierID
        },
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                $("#tblSavedInvoice tbody").empty();
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var PH_IN_SEQID = response[PCHeader].PH_IN_SEQID;
                    var PH_IN_SUPP_INVNO = response[PCHeader].PH_IN_SUPP_INVNO;
                    var PH_IN_ENTRYDATE = response[PCHeader].PH_IN_ENTRYDATE;
                    var InvoiceType = response[PCHeader].InvoiceType;
                    var InvoiceGSTType = response[PCHeader].InvoiceGSTType;
                    var PH_SupplierName = response[PCHeader].PH_SupplierName;
                    var Amount = response[PCHeader].Amount;
                    var Tax = response[PCHeader].Tax;
                    var NetAmount = response[PCHeader].NetAmount;
                    var DiscountAmt = response[PCHeader].DiscountAmt;
                    var PH_INWareHouse = response[PCHeader].PH_INWareHouse;

                    html += "<tr>";
                    html += "<td><input type='image' style='width:21px;height:21px;' src='" + rootUrl + "/Images/details_open.png' onclick='javascript:return CheckInvoiceSelect(this)'></td>";
                    html += "<td>" + Sno + "</td>";
                    html += "<td style='display:none;'>" + PH_IN_SEQID + "</td>";
                    html += "<td>" + PH_SupplierName + "</td>";
                    html += "<td>" + PH_IN_SUPP_INVNO + "</td>";
                    html += "<td>" + PH_IN_ENTRYDATE + "</td>";
                    html += "<td>" + InvoiceType + "</td>";
                    html += "<td>" + InvoiceGSTType + "</td>";
                    html += "<td>" + Amount + "</td>";
                    html += "<td>" + Tax + "</td>";
                    html += "<td>" + DiscountAmt + "</td>";
                    html += "<td>" + NetAmount + "</td>";
                    html += "<td style='text-align: center;display:none;'>";
                    html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteInvoiceRow(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";
                    html += "<td style='display:none;'>" + PH_INWareHouse + "</td>";
                    html += "<td><input type='button' value='Print' class='btn btn-outline-primary' onclick='PrintSavedInvoiceBySeqID(this);'/></td>";
                    html += "</tr>";
                }
                $("#tblSavedInvoice tbody").append(html);
            }
            else {
                $("#tblSavedInvoice tbody").empty();
            }
        }
    });
}
function GetInvoiceNumberDetailsBySearch() {
    var invoiceNumber = $('#txtInvNumber').val();
    var SupplierID = parseFloat($("#ddlSavedInvoiceListSuplier").val());
    $.ajax({
        url: "/Pharma/Invoice/GetInvoiceNumberDetailsBySearch?Search=" + invoiceNumber + "&SupplierId=" + SupplierID,
        type: 'Get',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            BindTop50Invoice(response);
        }
    });
}

function OnChangeIsActive() {
    var Testid = $("#txtInvNumber").val();
    if ($("#chkTestActive").is(':checked')) {
        $("#SavedInvoiceFilter").hide();
        $("#SavedInvoiceTable").hide();
        $("#tblSavedInvoiceTotalDetails").show();
        $("#SavedInvoiceDetailFilter").show();
        $("#SavedInvoiceDetailTable").show();
        GetSavedInvoiceDetails();

        $("#txtDrugSearch").val('');
        $("#txtDrugSearch").val('');
        $("#txtSIDInvNumber").val('');
        $("#txtInvNumber").val('');
        $("#ddlSavedInvoiceListSuplier").val('');
        $("#txtSupplierName").val('');
        dateStockMoveFunction1();
    }
    else {
        $("#SavedInvoiceFilter").show();
        $("#SavedInvoiceTable").show();
        $("#SavedInvoiceDetailFilter").hide();
        $("#SavedInvoiceDetailTable").hide();
        $("#tblSavedInvoiceTotalDetails").hide();
    }
}

function GetSavedInvoiceDetails() {
    $.ajax({
        url: "/Pharma/Invoice/GetSavedInvoiceDetails",
        type: "GET",
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                BindsavedInvoicedetails(response);
                BindsavedInvoicetotaldetails(response);
            }
            else {
                $("#tblSavedInvoiceDetails tbody").empty();
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
}

function GetSavedInvoiceDetailsBySearch() {
    var FromDate = $.datepicker.formatDate("yy/mm/dd", $("#txtStockMoveFromDate1").datepicker("getDate"));
    var ToDate = $.datepicker.formatDate("yy/mm/dd", $("#txtStockMoveToDate1").datepicker("getDate"));
    var SupplierName = $("#txtSupplierName").val();
    var DrugName = $("#txtDrugSearch").val();
    var InvoiceNumber = $("#txtSIDInvNumber").val();
    $.ajax({
        url: "/Pharma/Invoice/GetSavedInvoiceDetailsBySearch",
        type: 'Get',
        contentType: "application/json; charset=utf-8",
        data: {
            FromDate: FromDate,
            ToDate: ToDate,
            InvoiceNumber: InvoiceNumber,
            DrugName: DrugName,
            SupplierName: SupplierName
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            BindsavedInvoicedetails(response);
            BindsavedInvoicetotaldetails(response);
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
}

function BindsavedInvoicedetails(response) {
    $("#tblSavedInvoiceDetails tbody").empty();
    if (response.length > 0) {
        var html = "";
        for (PCHeader = 1; PCHeader < response.length; PCHeader++) {
            var Sno = PCHeader;
            var PH_IN_SEQID = response[PCHeader].PH_IN_SEQID;
            var PH_SupplierName = response[PCHeader].PH_SupplierName;
            var PH_IN_SUPP_INVNO = response[PCHeader].PH_IN_SUPP_INVNO;
            var PH_IN_ENTRYDATE = response[PCHeader].PH_IN_ENTRYDATE;
            var PH_ITEM_DRUGNAME_BRAND = response[PCHeader].PH_ITEM_DRUGNAME_BRAND;
            var PH_INDTL_DRUGBATCHNO = response[PCHeader].PH_INDTL_DRUGBATCHNO; PH_INDTL_DRUGEXPIRY
            var PH_INDTL_DRUGEXPIRY = response[PCHeader].PH_INDTL_DRUGEXPIRY;
            var PackQty = response[PCHeader].PackQty;
            var PH_INDTL_RATEEACH = response[PCHeader].PH_INDTL_RATEEACH;
            var GST = response[PCHeader].GST;
            var PH_INDTL_RECVDQTY = response[PCHeader].PH_INDTL_RECVDQTY;
            var MRP = response[PCHeader].MRP;
            var Discount = response[PCHeader].Discount;
            var PH_INDTL_BONUSQTY = response[PCHeader].PH_INDTL_BONUSQTY;
            var Totalpack = response[PCHeader].Totalpack;
            var TotalQty = response[PCHeader].TotalQty;
            var PurAmount = response[PCHeader].PurAmount.toFixed(2);
            var Tax = response[PCHeader].Tax.toFixed(2);
            var PH_IN_TOTAL_AMOUNT = response[PCHeader].PH_IN_TOTAL_AMOUNT.toFixed(2);
            var TotalRate = response[PCHeader].TotalRate;

            html += "<tr>";
            html += "<td>" + Sno + "</td>";
            html += "<td style='display:none;'>" + PH_IN_SEQID + "</td>";
            html += "<td>" + PH_SupplierName + "</td>";
            html += "<td>" + PH_IN_SUPP_INVNO + "</td>";
            html += "<td>" + PH_IN_ENTRYDATE + "</td>";
            html += "<td>" + PH_ITEM_DRUGNAME_BRAND + "</td>";
            html += "<td>" + PH_INDTL_DRUGBATCHNO + "</td>";
            html += "<td>" + PH_INDTL_DRUGEXPIRY + "</td>";
            html += "<td style='display:none;'>" + PackQty + "</td>";
            html += "<td>" + PH_INDTL_RATEEACH + "</td>";
            html += "<td>" + GST + "</td>";
            html += "<td>" + PH_INDTL_RECVDQTY + "</td>";
            html += "<td>" + MRP + "</td>";
            html += "<td>" + Discount + "</td>";
            html += "<td>" + PH_INDTL_BONUSQTY + "</td>";
            html += "<td >" + Totalpack + "</td>";
            html += "<td style= 'display:none;'>" + TotalQty + "</td>";
            html += "<td >" + PurAmount + "</td>";
            html += "<td >" + Tax + "</td>";
            html += "<td>" + PH_IN_TOTAL_AMOUNT + "</td>";
            html += "<td >" + TotalRate + "</td>";
            html += "</tr>";
        }
        $("#tblSavedInvoiceDetails tbody").append(html);
    }
}

function BindsavedInvoicetotaldetails(response) {
    $("#tblSavedInvoiceTotalDetails tbody").empty();
    var html = "";
    var Total = "Total"
    var PurAmount = response[0].PurAmount.toFixed(2);
    var Tax = response[0].Tax.toFixed(2);
    var Total = response[0].PH_IN_TOTAL_AMOUNT.toFixed(2);

    html += "<tr>";
    html += "<td > Total</td>";
    html += "<td >" + PurAmount + "</td>";
    html += "<td >" + Tax + "</td>";
    html += "<td>" + Total + "</td>";
    html += "</tr>";
    $("#tblSavedInvoiceTotalDetails tbody").append(html);
}

function GetSavedInvoiceDetailsPrint() {
    try {
        var FromDate = $.datepicker.formatDate("yy/mm/dd", $("#txtStockMoveFromDate1").datepicker("getDate"));
        var ToDate = $.datepicker.formatDate("yy/mm/dd", $("#txtStockMoveToDate1").datepicker("getDate"));
        var SupplierName = $("#txtSupplierName").val();
        var DrugName = $("#txtDrugSearch").val();
        var InvoiceNumber = $('#txtSIDInvNumber').val();
        $.ajax({
            url: rootUrl + "/Pharma/Invoice/GetSavedInvoiceDetailsPrint",
            type: 'GET',
            contentType: "application/json; charset=utf-8",
            data: {
                FromDate: FromDate,
                ToDate: ToDate,
                InvoiceNumber: InvoiceNumber,
                DrugName: DrugName,
                SupplierName: SupplierName
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                var html = "";
                html += "<div style='text-align: Center;font-family: sans-serif;font-size: 20px;margin-top: 30px;'>Purchase Details</div><br/>";
                html += "<table class='MarginTotal' align='right'  ><thead style='font-size: 14px;'>"
                html += "<tr><th></th> <th>Value</th><th>GST</th><th>Total</th> </tr></thead>"
                html += "<tbody style ='font-size:14px;text-align:center;'>"
                html += "<hr>";
                var Total = "Total";
                var PurAmount = response.lstSavedInvoiceDetail[0].PurAmount.toFixed(2);
                var Tax = response.lstSavedInvoiceDetail[0].Tax.toFixed(2);
                var PH_IN_TOTAL_AMOUNT = response.lstSavedInvoiceDetail[0].PH_IN_TOTAL_AMOUNT.toFixed(2);

                html += "<tr>";
                html += "<td>Total</td>";
                html += "<td >" + PurAmount + "</td>";
                html += "<td>" + Tax + "</td>";
                html += "<td>" + PH_IN_TOTAL_AMOUNT + "</td>";
                html += "<tr>";
                html += "</tbody>";

                if (response.lstSavedInvoiceDetail.length > 0) {
                    html += "<table class='Margin'  style='width:100%;'><thead style='font-size: 14px;'>"
                    html += "<tr> <th>S.No</th><th>Supplier Name</th><th>Inv No</th><th>Inv Date</th> <th>Drug Name</th>"
                    html += "<th>Batch</th><th>Expiry Date</th><th style='display:none;'>Qty</th><th>Rate.BD</th><th>GST(%)</th><th style='display:none;'>P.Qty</th>"
                    html += "<th>Qty<th>MRP</th><th>Discount</th><th>Free</th><th>Pack</th><th style='display:none;'>T.Qty</th>"
                    html += "<th>Value</th><th>GST</th><th>Total</th><th>Rate.AD</th></tr></thead>"
                    html += "<tbody style ='font-size:14px;text-align:center;'>"

                    for (var dtl = 1; dtl < response.lstSavedInvoiceDetail.length; dtl++) {
                        var Sno = dtl;
                        var PH_IN_SEQID = response.lstSavedInvoiceDetail[dtl].PH_IN_SEQID;
                        var PH_SupplierName = response.lstSavedInvoiceDetail[dtl].PH_SupplierName;
                        var PH_IN_SUPP_INVNO = response.lstSavedInvoiceDetail[dtl].PH_IN_SUPP_INVNO;
                        var PH_IN_ENTRYDATE = response.lstSavedInvoiceDetail[dtl].PH_IN_ENTRYDATE;
                        var PH_ITEM_DRUGNAME_BRAND = response.lstSavedInvoiceDetail[dtl].PH_ITEM_DRUGNAME_BRAND;
                        var PH_INDTL_DRUGBATCHNO = response.lstSavedInvoiceDetail[dtl].PH_INDTL_DRUGBATCHNO; PH_INDTL_DRUGEXPIRY
                        var PH_INDTL_DRUGEXPIRY = response.lstSavedInvoiceDetail[dtl].PH_INDTL_DRUGEXPIRY;
                        var PackQty = response.lstSavedInvoiceDetail[dtl].PackQty;
                        var PH_INDTL_RATEEACH = response.lstSavedInvoiceDetail[dtl].PH_INDTL_RATEEACH;
                        var GST = response.lstSavedInvoiceDetail[dtl].GST;
                        var PH_INDTL_RECVDQTY = response.lstSavedInvoiceDetail[dtl].PH_INDTL_RECVDQTY;
                        var MRP = response.lstSavedInvoiceDetail[dtl].MRP;
                        var Discount = response.lstSavedInvoiceDetail[dtl].Discount;
                        var PH_INDTL_BONUSQTY = response.lstSavedInvoiceDetail[dtl].PH_INDTL_BONUSQTY;
                        var Totalpack = response.lstSavedInvoiceDetail[dtl].Totalpack;
                        var TotalQty = response.lstSavedInvoiceDetail[dtl].TotalQty;
                        var PurAmount = response.lstSavedInvoiceDetail[dtl].PurAmount.toFixed(2);
                        var Tax = response.lstSavedInvoiceDetail[dtl].Tax.toFixed(2);
                        var PH_IN_TOTAL_AMOUNT = response.lstSavedInvoiceDetail[dtl].PH_IN_TOTAL_AMOUNT.toFixed(2);
                        var TotalRate = response.lstSavedInvoiceDetail[dtl].TotalRate;

                        html += "<tr>";
                        html += "<td>" + Sno + "</td>";
                        html += "<td style='display:none;'>" + PH_IN_SEQID + "</td>";
                        html += "<td>" + PH_SupplierName + "</td>";
                        html += "<td>" + PH_IN_SUPP_INVNO + "</td>";
                        html += "<td>" + PH_IN_ENTRYDATE + "</td>";
                        html += "<td>" + PH_ITEM_DRUGNAME_BRAND + "</td>";
                        html += "<td>" + PH_INDTL_DRUGBATCHNO + "</td>";
                        html += "<td>" + PH_INDTL_DRUGEXPIRY + "</td>";
                        html += "<td style='display:none;'>" + PackQty + "</td>";
                        html += "<td>" + PH_INDTL_RATEEACH + "</td>";
                        html += "<td>" + GST + "</td>";
                        html += "<td>" + PH_INDTL_RECVDQTY + "</td>";
                        html += "<td>" + MRP + "</td>";
                        html += "<td>" + Discount + "</td>";
                        html += "<td>" + PH_INDTL_BONUSQTY + "</td>";
                        html += "<td >" + Totalpack + "</td>";
                        html += "<td style='display:none;' >" + TotalQty + "</td>";

                        html += "<td >" + PurAmount + "</td>";
                        html += "<td >" + Tax + "</td>";
                        html += "<td >" + PH_IN_TOTAL_AMOUNT + "</td>";
                        html += "<td >" + TotalRate + "</td>";
                        html += "</tr>";
                    }
                    html += "</tbody>";
                    sessionStorage.setItem("PrintSavedInvoiceDetail", html);
                    openRequestedPopupSID()
                }
                else {
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        })
    }
    catch (e) { console.log(e); }

   /* html += "<div style='text-align: Center;font-family: sans-serif;font-size: 20px;margin-top: 30px;'>Purchase Details</div><br/>";
    html += "<table class='MarginTotal' align='right'  ><thead style='font-size: 14px;'>"
    html += "<tr><th></th> <th>Value</th><th>GST</th><th>Total</th> </tr></thead>"
    html += "<tbody style ='font-size:14px;text-align:center;'>"
    html += "<hr>";*/

}

function openRequestedPopupSID() {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    var url = rootUrl + '/Pharmacy/Dispense/SavedInvoiceDetailPrint';
    window.open(url, '_blank');
    sessionStorage.setItem("PrintSavedInvoiceDetail", "");
}

function dateStockMoveFunction1() {
    var objDate = new Date();
    var firstday = new Date(objDate.getFullYear(), objDate.getMonth(), 1);
    var lastday = new Date(objDate.getFullYear(), objDate.getMonth() + 1, 0);
    var Presentyear = objDate.getFullYear();
    $("#txtStockMoveFromDate1").datepicker({
        yearRange: '1900:' + Presentyear,
        changeMonth: true,
        changeYear: true,
        dateFormat: "dd/mm/yy",
        endDate: "firstday",
    });
    $("#txtStockMoveToDate1").datepicker({
        yearRange: '1900:' + Presentyear,
        changeMonth: true,
        changeYear: true,
        dateFormat: "dd/mm/yy",
        endDate: "lastday",
    });
    $("#txtStockMoveFromDate1").datepicker('setDate', firstday);
    $("#txtStockMoveToDate1").datepicker('setDate', lastday);
}

function SearchSIDSupplierDetailsClick() {
    var SupplierName = $("#txtSupplierName").val();
    if (SupplierName != null && SupplierName != "")
        $("#txtSupplierName").autocomplete("Search", SupplierName);
    else {
        $("#txtSupplierName").autocomplete("Search", "");
    }
}

function SearchSIDSupplierDetails() {
    $("#txtSupplierName").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: rootUrl + "/api/PurchaseApi/GetSupplierNameBySearch",
                type: "GET",
                data: {
                    Search: request.term
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el.PH_SUPPLIERNAME,
                            value: el.PH_SUPPLIERNAME
                        };
                    }));
                }
            });
        },
        minLength: 0
    });
}

function SearchSIDDrug() {
    $("#txtDrugSearch").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/Pharma/Invoice/GetSearchSavedInvoiceDetailDrug",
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
            $("#txtDrugSearch").val(ui.item.label);
            $("#hidSeqID").val(ui.item.value)

        },
        select: function (event, ui) {
            // $("#txtDrugSearch").prop('disabled', true);
            $("txtDrugSearch").val(ui.item.label);
            $("#txtDrugCode").val(ui.item.value);
            // $("#txtDIBatch").focus();
            var DrugCode = parseInt(ui.item.value);
            return false;
        },
        minLength: 0
    });


}