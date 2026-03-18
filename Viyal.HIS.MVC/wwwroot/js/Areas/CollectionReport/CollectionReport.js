var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
$(document).ready(function () {
    DateFunction();
    GetStoreName();
});
function CollectionReportPageLoad() {
    DateFunction();
}
function DateFunction() {


    var currentdate = new Date();
    var day = currentdate.getDate();
    var month = currentdate.getMonth() + 1;
    if (day < 10) {
        day = "0" + day;
    }
    if (month < 10) {
        month = "0" + month;
    }
    var datetime = day + "/"
        + (month) + "/"
        + currentdate.getFullYear();
    $('#txtFromDate').val(datetime);
    $('#txtTodate').val(datetime);

}
function onReportDetails() {
    var fromDate = $('#txtFromDate').val();
    var fromTime = $('#txtFromTime').val();
    var toDate = $('#txtTodate').val();
    var toTime = $('#txtToTime').val();
    var Pharmacy = $('#drpPharmacy').val();
    $.ajax({
        url: rootUrl + "/api/CollectionReportApi/GetCollectionReportDetails",
        type: "Get",
        contentType: "application/json; charset=utf-8",
        data: {
            FromDate: fromDate, fromTime: fromTime, ToDate: toDate, toTime: toTime, Type: Pharmacy
        },
        dataType: 'json',
        success: function (response) {
            var html = response;
            sessionStorage.setItem("PrintDetails", html);
            openRequestedPopups();
        },
        failure: function (response) {
            alert(response);
        },
        error: function (response) {
            alert(response);
        }
    });
}
function SearchCollection(IsPrint) {
    var fromDate = $('#txtFromDate').val();
    var toDate = $('#txtTodate').val();
    var Pharmacy = $('#drpPharmacy').val();
    $.ajax({
        url: rootUrl + "/api/CollectionReportApi/GetCollectionReportbyDate",
        type: "Get",
        contentType: "application/json; charset=utf-8",
        data: {
            FromDate: fromDate, ToDate: toDate, StorName: Pharmacy
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        dataType: 'json',
        success: function (response) {
            var html = "";
            var Sno = 0;
            $("#tblCollectionReport tbody").empty();
            $("#tblReturnCollectionReport tbody").empty();
            $("#tblSummaryReport tbody").empty();
            $("#tblCollectionDueCollectionReport tbody").empty();
            $("#tblPaymentReport tbody").empty();
            $("#tblFreeCollectionReport tbody").empty();
            $("#hideFCollectedAmt").val('');
            if (response.ClientDetails.length > 0) {
                //Client Deatils
                var ClientName = response.ClientDetails[0].ClientName;
                html += "<hr>";
                html += "<div style='text-align: Center;font-size: 14px;font-weight: 700;'>" + ClientName + "</div><br/>";
                html += "<table  style='font-family:sans-serif;font-size: 12px;font-weight: 700;border-collapse:collapse;width: 100%;'><tr>";
                html += "<td style='width:110px;'>From Date</td><td>" + $('#txtFromDate').val() + "</td>";
                html += "<td style='width:110px;'>To Date</td><td>" + $('#txtTodate').val() + "</td><td style='width:110px;'>Outlet</td><td>"
                    + $('#drpPharmacy').val() + "</td>";
                html += "</tr></table>";
                html += "<hr>";

                $("#ClinetDeatils").html(html);
                html = "";

            }
            if (response.Header.length > 0) {
                for (PCHeader = 0; PCHeader < response.Header.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var PH_CSH_BILLNO = response.Header[PCHeader].PH_CSH_BILLNO;
                    var PH_CSH_BILLDT = response.Header[PCHeader].PH_CSH_BILLDT;
                    var PH_CSH_PATNAME = response.Header[PCHeader].PH_CSH_PATNAME;
                    var PH_CSH_PATID = response.Header[PCHeader].PH_CSH_PATID;
                    var PH_CSH_TOTAMOUNT = response.Header[PCHeader].PH_CSH_TOTAMOUNT;
                    var PH_CSH_TAXAMOUNT = response.Header[PCHeader].PH_CSH_TAXAMOUNT;
                    var PH_CSH_ROUNDOFF = response.Header[PCHeader].PH_CSH_ROUNDOFF;
                    var PH_CSH_NETTAMOUNT = response.Header[PCHeader].PH_CSH_NETTAMOUNT;
                    var PH_CSH_CASHRECIVEDAMT = response.Header[PCHeader].PH_CSH_CASHRECIVEDAMT;
                    var StoreName = response.Header[PCHeader].StoreName;
                    var PH_CSH_PAYMENTMODE = response.Header[PCHeader].PH_CSH_PAYMENTMODE;
                    var PH_CSH_CASHAMT = response.Header[PCHeader].CashAmt;
                    var PH_CSH_CREDITCARDAMT = response.Header[PCHeader].CreditCardAmt;
                    var PH_CSH_DEBITCARDAMT = response.Header[PCHeader].DebitCardAmt;
                    var PH_CSH_BANKAMT = response.Header[PCHeader].ThroughBankAmt;
                    var PH_CSH_PATTYPE = response.Header[PCHeader].PH_CSH_PATTYPE;
                    var PH_CSH_PENDINGTOPAY = response.Header[PCHeader].PH_CSH_PENDINGTOPAY;

                    html += "<tr ><td>" + Sno + "</td>";
                    html += "<td>" + PH_CSH_BILLNO + "</td>";
                    html += "<td>" + PH_CSH_BILLDT + "</td>"; //Uncommented to show bill date as requested by user - Habib 14/09/2021
                    html += "<td>" + PH_CSH_PATID + "</td>";
                    html += "<td>" + PH_CSH_PATNAME + "</td>";
                    html += "<td >" + PH_CSH_PATTYPE + "</td>";
                    html += "<td class='CAmount'>" + PH_CSH_TOTAMOUNT + "</td>";
                    html += "<td class='CTaxAmt'>" + PH_CSH_TAXAMOUNT + "</td>";
                    html += "<td class='CRound'>" + PH_CSH_ROUNDOFF + "</td>";
                    html += "<td class='CNetAmt'>" + PH_CSH_NETTAMOUNT + "</td>";
                    html += "<td class='CRecAmt'>" + PH_CSH_CASHRECIVEDAMT + "</td>";
                    html += "<td class='CDueAmt'>" + PH_CSH_PENDINGTOPAY + "</td>";
                    html += "<td class='CRCashAmt'>" + PH_CSH_CASHAMT + "</td>";
                    html += "<td class='CRDebitAmt'>" + PH_CSH_DEBITCARDAMT + "</td>";
                    html += "<td class='CRCreditAmt'>" + PH_CSH_CREDITCARDAMT + "</td>";
                    html += "<td class='CRBankAmt'>" + PH_CSH_BANKAMT + "</td>";
                    html += "<td>" + StoreName + "</td>";
                    html += "</tr>";
                }
                $("#tblCollectionReport tbody").append(html);
                html = "";
                CollectionTotalCalculation();
                html += "<td colspan='6'>Total</td>";
                html += "<td>" + $("#hidAmount").val() + "</td>";
                html += "<td>" + $("#hidTax").val() + "</td>";
                html += "<td>" + $("#hidRound").val() + "</td>";
                html += "<td>" + $("#hidNetAmt").val() + "</td>";
                html += "<td>" + $("#hidAmountRecAmount").val() + "</td>";
                html += "<td>" + $("#hidPendingAmt").val() + "</td>";
                html += "<td>" + $("#hideRecCashAmount").val() + "</td>";
                html += "<td>" + $("#hideRecDebitAmount").val() + "</td>";
                html += "<td>" + $("#hideRecCreditAmount").val() + "</td>";
                html += "<td>" + $("#hideRecBankAmount").val() + "</td>";
                html += "<td colspan='2'></td>";
                $("#tblCollectionReport tbody").append(html);
                if (response.Free.length > 0) {
                    html = "";
                    for (PCHeader = 0; PCHeader < response.Free.length; PCHeader++) {
                        Sno = PCHeader + 1;
                        var GroupName = response.Free[PCHeader].GroupName;
                        var Amount = response.Free[PCHeader].Amount;
                        var Tax = response.Free[PCHeader].Tax;
                        var ReceivedAmt = response.Free[PCHeader].ReceivedAmt;

                        html += "<tr ><td>" + Sno + "</td>";
                        html += "<td>" + GroupName + "</td>";
                        html += "<td class='FAmount'>" + Amount + "</td>";
                        html += "<td class='FTaxAmt'>" + Tax + "</td>";
                        html += "<td class='FRecAmt'>" + ReceivedAmt + "</td>";
                        html += "</tr>";
                    }
                    $("#tblFreeCollectionReport tbody").append(html);
                    FreeCalculation();
                    html = "";
                    html = "<tr>";
                    html += "<td colspan='2'>Total</td>";
                    html += "<td>" + $("#hideFAmount").val() + "</td>";
                    html += "<td>" + $("#hideFTax").val() + "</td>";
                    html += "<td>" + $("#hideFCollectedAmt").val() + "</td>";
                    html += "<tr/>";
                    $("#tblFreeCollectionReport tbody").append(html);
                }
                if (response.DueCollection.length > 0) {
                    html = "";
                    for (PCHeader = 0; PCHeader < response.DueCollection.length; PCHeader++) {
                        Sno = PCHeader + 1;
                        var BillNo = response.DueCollection[PCHeader].BillNo;
                        var PH_CSH_PATID = response.DueCollection[PCHeader].PH_CSH_PATID;
                        var PH_CSH_PATNAME = response.DueCollection[PCHeader].PH_CSH_PATNAME;
                        var TotalAmount = response.DueCollection[PCHeader].TotalAmount;
                        var DueAmount = response.DueCollection[PCHeader].DueAmount;
                        var DueCollectedAmt = response.DueCollection[PCHeader].DueCollectedAmt;
                        var CurrentDue = response.DueCollection[PCHeader].CurrentDue;
                        var CollectedAmt = response.DueCollection[PCHeader].CollectedAmt;
                        var CreatedDate = response.DueCollection[PCHeader].CreatedDate;

                        html += "<tr>";
                        html += "<td>" + BillNo + "</td>";
                        html += "<td>" + CreatedDate + "</td>";
                        html += "<td>" + PH_CSH_PATID + "</td>";
                        html += "<td>" + PH_CSH_PATNAME + "</td>";
                        html += "<td >" + TotalAmount + "</td>";
                        html += "<td class='DueAmt'>" + DueAmount + "</td>";
                        html += "<td class='DueColledtedAmt'>" + DueCollectedAmt + "</td>";
                        html += "<td class='PendingPay'>" + CurrentDue + "</td>";
                        html += "<td style='display:none'>" + CollectedAmt + "</td>";
                        html += "</tr>";
                    }
                    $("#tblCollectionDueCollectionReport tbody").append(html);
                    html = "";
                    DueCollectionCalculation();
                    html += "<tr><td colspan='5'>Total</td>";
                    html += "<td>" + $("#hideDueAmount").val() + "</td>";
                    html += "<td>" + $("#hideDueColledtedAmount").val() + "</td>";
                    html += "<td>" + $("#hidePendingAmount").val() + "</td></tr>";
                    $("#tblCollectionDueCollectionReport tbody").append(html);
                }
                if (response.Return.length > 0) {
                    html = "";
                    Sno = 0;
                    for (PCReturn = 0; PCReturn < response.Return.length; PCReturn++) {
                        Sno = PCReturn + 1;
                        var PH_RET_BILLNO = response.Return[PCReturn].PH_RET_BILLNO;
                        var PH_RET_BILLDT = response.Return[PCReturn].PH_RET_BILLDT;
                        var PH_RET_PATID = response.Return[PCReturn].PH_RET_PATID;
                        var PH_RET_PATNAME = response.Return[PCReturn].PH_RET_PATNAME;
                        var PH_RET_TOTAMOUNT = response.Return[PCReturn].PH_RET_TOTAMOUNT;
                        var PH_RET_TAXAMOUNT = response.Return[PCReturn].PH_RET_TAXAMOUNT;
                        var PH_RET_ROUNDOFF = response.Return[PCReturn].PH_RET_ROUNDOFF;
                        var PH_RET_NETTAMOUNT = response.Return[PCReturn].PH_RET_NETTAMOUNT;
                        var PH_RET_CASHRECIVEDAMT = response.Return[PCReturn].PH_RET_CASHRECIVEDAMT;
                        var StoreName = response.Return[PCReturn].StoreName;
                        var PH_RET_PAYMENTMODE = response.Return[PCReturn].PH_RET_PAYMENTMODE;

                        html += "<tr ><td>" + Sno + "</td>";
                        html += "<td>" + PH_RET_BILLNO + "</td>";
                        html += "<td>" + PH_RET_BILLDT + "</td>"; //Uncommented to show bill date as requested by user - Habib 14/09/2021
                        html += "<td>" + PH_RET_PATID + "</td>";
                        html += "<td>" + PH_RET_PATNAME + "</td>";
                        html += "<td class='RAmount'>" + PH_RET_TOTAMOUNT + "</td>";
                        html += "<td class='RTaxAmt'>" + PH_RET_TAXAMOUNT + "</td>";
                        html += "<td class='RRound'>" + PH_RET_ROUNDOFF + "</td>";
                        html += "<td class='RNetAmt'>" + PH_RET_NETTAMOUNT + "</td>";
                        html += "<td class='RRecAmt'>" + PH_RET_CASHRECIVEDAMT + "</td>";
                        html += "<td>" + StoreName + "</td>";
                        html += "<td>" + PH_RET_PAYMENTMODE + "</td>";
                        html += "</tr>";
                    }
                    $("#tblReturnCollectionReport tbody").append(html);
                    html = "";
                    ReturnCollectionTotalCalculation();
                    html += "<tr>";
                    html += "<td colspan='5'>Total</td>";
                    html += "<td>" + $("#hidRAmount").val() + "</td>";
                    html += "<td>" + $("#hidRTax").val() + "</td>";
                    html += "<td>" + $("#hidRRound").val() + "</td>";
                    html += "<td>" + $("#hidRNetAmt").val() + "</td>";
                    html += "<td>" + $("#hidRAmountRecAmount").val() + "</td>";
                    html += "<td></td>";
                    html += "</tr>";
                    $("#tblReturnCollectionReport tbody").append(html);
                }
                else {
                    html = "";
                    ReturnCollectionTotalCalculation();
                    html += "<tr>";
                    html += "<td colspan='5'>Total</td>";
                    html += "<td>" + $("#hidRAmount").val() + "</td>";
                    html += "<td>" + $("#hidRTax").val() + "</td>";
                    html += "<td>" + $("#hidRRound").val() + "</td>";
                    html += "<td>" + $("#hidRNetAmt").val() + "</td>";
                    html += "<td>" + $("#hidRAmountRecAmount").val() + "</td>";
                    html += "<td></td>";
                    html += "</tr>";
                    $("#tblReturnCollectionReport tbody").append(html);
                }
                if (response.Summary.length > 0) {
                    $("#tblSummaryReport tbody").empty();
                    html = "";
                    for (PCHeader = 0; PCHeader < response.Summary.length; PCHeader++) {
                        Sno = PCHeader + 1;
                        var PatientType = response.Summary[PCHeader].PatientType;
                        var ReceivedAmt = response.Summary[PCHeader].ReceivedAmt;

                        html += "<tr>";
                        html += "<td>" + PatientType + "</td>";
                        html += "<td class='SumAmount'>" + ReceivedAmt + "</td>";
                        html += "</tr>";
                    }
                    $("#tblSummaryReport tbody").append(html);
                    if (response.DueSummary.length > 0) {
                        html = "";
                        for (PCHeader = 0; PCHeader < response.DueSummary.length; PCHeader++) {
                            Sno = PCHeader + 1;
                            var PatientType = response.DueSummary[PCHeader].PatientType;
                            var ReceivedAmt = response.DueSummary[PCHeader].ReceivedAmt;

                            html += "<tr>";
                            html += "<td>" + PatientType + "</td>";
                            html += "<td class='SumAmount'>" + ReceivedAmt + "</td>";
                            html += "</tr>";
                        }
                        $("#tblSummaryReport tbody").append(html);
                    }
                    var FreeAmount = $("#hideFCollectedAmt").val();
                    if (FreeAmount.length > 0) {
                        html = "";
                        html += "<tr>";
                        html += "<td>Free Collection</td>";
                        html += "<td class='SumAmount'>" + FreeAmount + "</td>";
                        html += "</tr>";
                        $("#tblSummaryReport tbody").append(html);
                    }
                    if (response.ReturnSummary.length > 0) {
                        html = "";
                        var SalRetTotalAmount = 0;
                        for (PCHeader = 0; PCHeader < response.ReturnSummary.length; PCHeader++) {
                            Sno = PCHeader + 1;
                            var PatientType = response.ReturnSummary[PCHeader].PatientType;
                            var ReceivedAmt = parseFloat(response.ReturnSummary[PCHeader].ReceivedAmt);
                            SalRetTotalAmount = SalRetTotalAmount + ReceivedAmt;
                            $("#hideFinalRetAmt").val(SalRetTotalAmount);
                            html += "<tr>";
                            html += "<td>" + PatientType + "</td>";
                            html += "<td class='SumAmount'>-" + ReceivedAmt + "</td>";
                            html += "</tr>";
                        }
                        $("#tblSummaryReport tbody").append(html);
                    }
                    if (response.CheckAmt.length > 0) {
                        html = "";
                        var SalCheckTotalAmount = 0;
                        for (PCHeader = 0; PCHeader < response.CheckAmt.length; PCHeader++) {
                            Sno = PCHeader + 1;
                            var PatientType = response.CheckAmt[PCHeader].PatientType;
                            var ReceivedAmt = parseFloat(response.CheckAmt[PCHeader].ReceivedAmt);
                            SalCheckTotalAmount = ReceivedAmt;
                            $("#hideCheckAmount").val(SalCheckTotalAmount);
                            html += "<tr>";
                            html += "<td>" + PatientType + "</td>";
                            html += "<td class='SumAmount'>-" + ReceivedAmt + "</td>";
                            html += "</tr>";
                        }
                        $("#tblSummaryReport tbody").append(html);
                    }
                    SummaryTotalCalculation();
                    html = "";
                    html += "<tr>";
                    html += "<td>Total</td>";
                    html += "<td>" + $("#hideSummaryAmount").val() + "</td>";
                    html += "</tr>";
                    $("#tblSummaryReport tbody").append(html);
                }
                if (response.PaymentMode.length > 0) {
                    html = "";
                    for (PCHeader = 0; PCHeader < response.PaymentMode.length; PCHeader++) {
                        var Cash = response.PaymentMode[PCHeader].Cash;
                        var CreditCard = response.PaymentMode[PCHeader].CreditCard;
                        var DebitCard = response.PaymentMode[PCHeader].DebitCard;
                        var ThroughBank = response.PaymentMode[PCHeader].ThroughBank;
                        var Cheque = response.PaymentMode[PCHeader].Cheque;
                        html += "<tr>";
                        html += "<td>Cash</td>";
                        html += "<td class='PaySum'>" + Cash + "</td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td>CreditCard</td>";
                        html += "<td class='PaySum'>" + CreditCard + "</td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td>DebitCard</td>";
                        html += "<td class='PaySum'>" + DebitCard + "</td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td>Bank</td>";
                        html += "<td class='PaySum'>" + ThroughBank + "</td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td>Cheque</td>";
                        html += "<td class='PaySum'>" + Cheque + "</td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td>Sales Return</td>";
                        html += "<td class='PaySum'>-" + $("#hideFinalRetAmt").val() + "</td>";
                        html += "</tr>";
                    }
                    $("#tblPaymentReport tbody").append(html);
                    PaySummaryTotalCalculation();
                    html = "";
                    html += "<tr>";
                    html += "<td>Total</td>";
                    html += "<td>" + $("#hidePaymentAmount").val() + "</td>";
                    html += "</tr>";
                    $("#tblPaymentReport tbody").append(html);
                }
            }

            if (IsPrint == 'True') {
                PrintCollection();
            }
        },
        complete: function () {
            if (IsPrint == 'True') {

            } else {
                $("#loading").css("display", "none");
            }
        },
        failure: function (response) {
            alert(response);
        },
        error: function (response) {
            alert(response);
        }
    });
}
function CollectionTotalCalculation() {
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
    $("#hidAmount").val(Amount);

    var TaxCells = document.getElementsByClassName("CTaxAmt"); //returns a list with all the elements that have class 'priceCell'
    var Tax = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < TaxCells.length; i++) {
        if (TaxCells[i].innerHTML != "") {
            var thisPrice = parseFloat(TaxCells[i].innerHTML); //get inner text of this cell in number format
            Tax = Tax + thisPrice;
        }
    };
    Tax = Tax.toFixed(2);
    $("#hidTax").val(Tax);

    var RoundAmountCells = document.getElementsByClassName("CRound"); //returns a list with all the elements that have class 'priceCell'
    var RoundAmount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < RoundAmountCells.length; i++) {
        if (RoundAmountCells[i].innerHTML != "") {
            var thisPrice = parseFloat(RoundAmountCells[i].innerHTML); //get inner text of this cell in number format
            RoundAmount = RoundAmount + thisPrice;
        }
    };
    RoundAmount = RoundAmount.toFixed(2);
    $("#hidRound").val(RoundAmount);

    var NetAmountCells = document.getElementsByClassName("CNetAmt"); //returns a list with all the elements that have class 'priceCell'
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

    var RecAmountCells = document.getElementsByClassName("CRecAmt"); //returns a list with all the elements that have class 'priceCell'
    var RecAmount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < RecAmountCells.length; i++) {
        if (RecAmountCells[i].innerHTML != "") {
            var thisPrice = parseFloat(RecAmountCells[i].innerHTML); //get inner text of this cell in number format
            RecAmount = RecAmount + thisPrice;
        }
    };
    RecAmount = RecAmount.toFixed(2);
    $("#hidAmountRecAmount").val(RecAmount);

    var RecCashAmtCells = document.getElementsByClassName("CRCashAmt"); //returns a list with all the elements that have class 'priceCell'
    var RecCashAmount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < RecCashAmtCells.length; i++) {
        if (RecCashAmtCells[i].innerHTML != "") {
            var thisPrice = parseFloat(RecCashAmtCells[i].innerHTML); //get inner text of this cell in number format
            RecCashAmount = RecCashAmount + thisPrice;
        }
    };
    RecCashAmount = RecCashAmount.toFixed(2);
    $("#hideRecCashAmount").val(RecCashAmount);

    var RecCreditAmtCells = document.getElementsByClassName("CRCreditAmt"); //returns a list with all the elements that have class 'priceCell'
    var RecCreditAmount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < RecCreditAmtCells.length; i++) {
        if (RecCreditAmtCells[i].innerHTML != "") {
            var thisPrice = parseFloat(RecCreditAmtCells[i].innerHTML); //get inner text of this cell in number format
            RecCreditAmount = RecCreditAmount + thisPrice;
        }
    };
    RecCreditAmount = RecCreditAmount.toFixed(2);
    $("#hideRecCreditAmount").val(RecCreditAmount);

    var RecDebitAmtCells = document.getElementsByClassName("CRDebitAmt"); //returns a list with all the elements that have class 'priceCell'
    var RecDebitAmount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < RecDebitAmtCells.length; i++) {
        if (RecDebitAmtCells[i].innerHTML != "") {
            var thisPrice = parseFloat(RecDebitAmtCells[i].innerHTML); //get inner text of this cell in number format
            RecDebitAmount = RecDebitAmount + thisPrice;
        }
    };
    RecDebitAmount = RecDebitAmount.toFixed(2);
    $("#hideRecDebitAmount").val(RecDebitAmount);

    var RecBankAmtCells = document.getElementsByClassName("CRBankAmt"); //returns a list with all the elements that have class 'priceCell'
    var RecBankAmt = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < RecBankAmtCells.length; i++) {
        if (RecBankAmtCells[i].innerHTML != "") {
            var thisPrice = parseFloat(RecBankAmtCells[i].innerHTML); //get inner text of this cell in number format
            RecBankAmt = RecBankAmt + thisPrice;
        }
    };
    RecBankAmt = RecBankAmt.toFixed(2);
    $("#hideRecBankAmount").val(RecBankAmt);

    var DueAmtCells = document.getElementsByClassName("CDueAmt"); //returns a list with all the elements that have class 'priceCell'
    var DueAmt = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < DueAmtCells.length; i++) {
        if (DueAmtCells[i].innerHTML != "") {
            var thisPrice = parseFloat(DueAmtCells[i].innerHTML); //get inner text of this cell in number format
            DueAmt = DueAmt + thisPrice;
        }
    };
    DueAmt = DueAmt.toFixed(2);
    $("#hidPendingAmt").val(DueAmt);
}
function ReturnCollectionTotalCalculation() {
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
    $("#hidRAmount").val(Amount);

    var TaxCells = document.getElementsByClassName("RTaxAmt"); //returns a list with all the elements that have class 'priceCell'
    var Tax = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < TaxCells.length; i++) {
        if (TaxCells[i].innerHTML != "") {
            var thisPrice = parseFloat(TaxCells[i].innerHTML); //get inner text of this cell in number format
            Tax = Tax + thisPrice;
        }
    };
    Tax = Tax.toFixed(2);
    $("#hidRTax").val(Tax);

    var RoundAmountCells = document.getElementsByClassName("RRound"); //returns a list with all the elements that have class 'priceCell'
    var RoundAmount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < RoundAmountCells.length; i++) {
        if (RoundAmountCells[i].innerHTML != "") {
            var thisPrice = parseFloat(RoundAmountCells[i].innerHTML); //get inner text of this cell in number format
            RoundAmount = RoundAmount + thisPrice;
        }
    };
    RoundAmount = RoundAmount.toFixed(2);
    $("#hidRRound").val(RoundAmount);

    var NetAmountCells = document.getElementsByClassName("RNetAmt"); //returns a list with all the elements that have class 'priceCell'
    var NetAmount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < NetAmountCells.length; i++) {
        if (NetAmountCells[i].innerHTML != "") {
            var thisPrice = parseFloat(NetAmountCells[i].innerHTML); //get inner text of this cell in number format
            NetAmount = NetAmount + thisPrice;
        }
    };
    NetAmount = NetAmount.toFixed(2);
    $("#hidRNetAmt").val(NetAmount);

    var RecAmountCells = document.getElementsByClassName("RRecAmt"); //returns a list with all the elements that have class 'priceCell'
    var RecAmount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < RecAmountCells.length; i++) {
        if (RecAmountCells[i].innerHTML != "") {
            var thisPrice = parseFloat(RecAmountCells[i].innerHTML); //get inner text of this cell in number format
            RecAmount = RecAmount + thisPrice;
        }
    };
    RecAmount = RecAmount.toFixed(2);
    $("#hidRAmountRecAmount").val(RecAmount);
}
function DueCollectionCalculation() {
    var DueCells = document.getElementsByClassName("DueAmt"); //returns a list with all the elements that have class 'priceCell'
    var DueAmount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < DueCells.length; i++) {
        if (DueCells[i].innerHTML != "") {
            var thisPrice = parseFloat(DueCells[i].innerHTML); //get inner text of this cell in number format
            DueAmount = DueAmount + thisPrice;
        }
    };
    DueAmount = DueAmount.toFixed(2);
    $("#hideDueAmount").val(DueAmount);

    var DueColledtedCells = document.getElementsByClassName("DueColledtedAmt"); //returns a list with all the elements that have class 'priceCell'
    var DueColledted = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < DueColledtedCells.length; i++) {
        if (DueColledtedCells[i].innerHTML != "") {
            var thisPrice = parseFloat(DueColledtedCells[i].innerHTML); //get inner text of this cell in number format
            DueColledted = DueColledted + thisPrice;
        }
    };
    DueColledted = DueColledted.toFixed(2);
    $("#hideDueColledtedAmount").val(DueColledted);

    var PendingPayCells = document.getElementsByClassName("PendingPay"); //returns a list with all the elements that have class 'priceCell'
    var PendingPayAmount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < PendingPayCells.length; i++) {
        if (PendingPayCells[i].innerHTML != "") {
            var thisPrice = parseFloat(PendingPayCells[i].innerHTML); //get inner text of this cell in number format
            PendingPayAmount = PendingPayAmount + thisPrice;
        }
    };
    PendingPayAmount = PendingPayAmount.toFixed(2);
    $("#hidePendingAmount").val(PendingPayAmount);
}
function openRequestedPopups() {
    var url = rootUrl + "/Pharmacy/CollectionReport/Print";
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
$(function () {
    $("#txtFromDate").datepicker({
        dateFormat: 'dd/mm/yy',
        changeMonth: true,
        changeYear: true,
        yearRange: '1990:' + new Date().getFullYear().toString(),
        onClose: function (selectedDate) {
            $("#txtTodate").datepicker("option", "minDate", selectedDate);
        }
    });
    $("#txtTodate").datepicker({
        dateFormat: 'dd/mm/yy',
        changeMonth: true,
        changeYear: true,
        yearRange: '1990:' + new Date().getFullYear().toString(),
        onClose: function (selectedDate) {
            $("#txtFromDate").datepicker("option", "maxDate", selectedDate);
        }
    });
});
function GetStoreName() {
    $.ajax({
        url: "/Pharma/Invoice/GetStoreName",
        type: "GET",
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    var HIS_PH_STOREMASTER = response[PCHeader].HIS_PH_STOREMASTER;
                    var HIS_PH_STORENAME = response[PCHeader].HIS_PH_STORENAME;
                    $('#drpPharmacy')
                        .append($("<option></option>").val(HIS_PH_STORENAME).html(HIS_PH_STORENAME));
                }
            }
        }
    });
}
function CollectionPrint() {
    var html = "";
    var fromDate = $("#txtTodate").val();
    var toDate = $("#txtTodate").val();
    html += "<hr>";
    html += "<div style='text-align: Center;font-size:20px;font-weight:bold;'>Collection Report</div><br/>";
    html += "<div style='text-align: Center;'>From: " + fromDate + " To: " + toDate + "</div><br/>";
    html += "<hr>";
    html += "<table style='font-size:17px;border-collapse: collapse;'>";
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

    var table = document.getElementById('tblCollectionReport');
    /*var Cells = Row.getElementsByTagName("td");*/
    for (var i = 0, row; row = table.rows[i]; i++) {
        html += "<tr>"
        for (var j = 0; j < row.cells.length; j++) {
            html += "<td >" + row.cells[j].textContent + "</td>";
        }
        html += "</tr>";

    }
    html += "<br/>";
    CollectionTotalCalculation();
    html += "<tr>"
    html += "<td colspan='5'>Total</td>";
    html += "<td>" + $("#hidAmount").val() + "</td>";
    html += "<td>" + $("#hidTax").val() + "</td>";
    html += "<td>" + $("#hidRound").val() + "</td>";
    html += "<td>" + $("#hidNetAmt").val() + "</td>";
    html += "<td>" + $("#hidAmountRecAmount").val() + "</td>";
    html += "<td colspan='2'></td>";
    html += "</tr>";

    /*var Cells = Row.getElementsByTagName("td");*/
    var table1 = document.getElementById('tblReturnCollectionReport');
    html += "<br/>";
    for (var i = 0, row; row = table1.rows[i]; i++) {
        console.dir(row.cells);
        html += "<tr>"
        for (var j = 0; j < row.cells.length; j++) {
            html += "<td>" + row.cells[j].textContent + "</td>";
        }
        html += "<tr>";

    }
    ReturnCollectionTotalCalculation();

    html += "<td colspan='5'>Total</td>";
    html += "<td>" + $("#hidRAmount").val() + "</td>";
    html += "<td>" + $("#hidRTax").val() + "</td>";
    html += "<td>" + $("#hidRRound").val() + "</td>";
    html += "<td>" + $("#hidRNetAmt").val() + "</td>";
    html += "<td>" + $("#hidRAmountRecAmount").val() + "</td>";
    html += "<td colspan='2'></td>";
    html += "<hr>";
    var table2 = document.getElementById('tblSummaryReport');
    for (var i = 0, row; row = table2.rows[i]; i++) {
        console.dir(row.cells)
        html += "</br>"
        html += "<tr>"
        for (var j = 0; j < row.cells.length; j++) {
            html += "<td>" + row.cells[j].textContent + "</td>";
        }
        html += "<tr>";





    }
    html += "</tbody> ";
    html += " </table  > ";
    var table = document.getElementById('review-products');

    sessionStorage.setItem("PrintDetails", html);
    openRequestedPopups()
}
//function openRequestedPopups() {
//    var url = rootUrl + "/Home/Print";
//    window.open(url, '_blank');
//    sessionStorage.setItem("PrintDetails", "");
//}
function printDiv(divName) {
    var printContents = document.getElementById(divName).innerHTML;
    var originalContents = document.body.innerHTML;

    document.body.innerHTML = printContents;

    window.print();

    document.body.innerHTML = originalContents;
}
function openRequestedCollectionReport() {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    var url = rootUrl + '/Pharmacy/Dispense/print';
    window.open(url, '_blank');
    sessionStorage.setItem("PrintDetails", "");
}
function ReportPrint() {
    printDiv('PirintTable');
}
function SummaryTotalCalculation() {
    var SumAmountCells = document.getElementsByClassName("SumAmount"); //returns a list with all the elements that have class 'priceCell'
    var SumAmount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < SumAmountCells.length; i++) {
        if (SumAmountCells[i].innerHTML != "") {
            var thisPrice = parseFloat(SumAmountCells[i].innerHTML); //get inner text of this cell in number format
            SumAmount = SumAmount + thisPrice;
        }
    };
    SumAmount = SumAmount.toFixed(2);
    $("#hideSummaryAmount").val(SumAmount);


}
function PaySummaryTotalCalculation() {
    var PaySumAmountCells = document.getElementsByClassName("PaySum"); //returns a list with all the elements that have class 'priceCell'
    var SumAmount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < PaySumAmountCells.length; i++) {
        if (PaySumAmountCells[i].innerHTML != "") {
            var thisPrice = parseFloat(PaySumAmountCells[i].innerHTML); //get inner text of this cell in number format
            SumAmount = SumAmount + thisPrice;
        }
    };
    SumAmount = SumAmount.toFixed(2);
    $("#hidePaymentAmount").val(SumAmount);
}
function FreeCalculation() {
    var AmountCells = document.getElementsByClassName("FAmount"); //returns a list with all the elements that have class 'priceCell'
    var Amount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < AmountCells.length; i++) {
        if (AmountCells[i].innerHTML != "") {
            var thisPrice = parseFloat(AmountCells[i].innerHTML); //get inner text of this cell in number format
            Amount = Amount + thisPrice;
        }
    };
    Amount = Amount.toFixed(2);
    $("#hideFAmount").val(Amount);

    var TaxCells = document.getElementsByClassName("FTaxAmt"); //returns a list with all the elements that have class 'priceCell'
    var Tax = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < TaxCells.length; i++) {
        if (TaxCells[i].innerHTML != "") {
            var thisPrice = parseFloat(TaxCells[i].innerHTML); //get inner text of this cell in number format
            Tax = Tax + thisPrice;
        }
    };
    Tax = Tax.toFixed(2);
    $("#hideFTax").val(Tax);

    var RoundAmountCells = document.getElementsByClassName("FRound"); //returns a list with all the elements that have class 'priceCell'
    var RoundAmount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < RoundAmountCells.length; i++) {
        if (RoundAmountCells[i].innerHTML != "") {
            var thisPrice = parseFloat(RoundAmountCells[i].innerHTML); //get inner text of this cell in number format
            RoundAmount = RoundAmount + thisPrice;
        }
    };
    RoundAmount = RoundAmount.toFixed(2);
    $("#hideFRoundoff").val(RoundAmount);

    var RecAmountCells = document.getElementsByClassName("FRecAmt"); //returns a list with all the elements that have class 'priceCell'
    var RecAmount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < RecAmountCells.length; i++) {
        if (RecAmountCells[i].innerHTML != "") {
            var thisPrice = parseFloat(RecAmountCells[i].innerHTML); //get inner text of this cell in number format
            RecAmount = RecAmount + thisPrice;
        }
    };
    RecAmount = RecAmount.toFixed(2);
    $("#hideFCollectedAmt").val(RecAmount);




}

//#region Habib
function SearchAndPrint() {
    SearchCollection('True');
}
function PrintCollection() {
    try {
        var fromDate = $('#txtFromDate').val();
        var toDate = $('#txtTodate').val();
        var Pharmacy = $('#drpPharmacy').val();
        $.ajax({
            url: rootUrl + "/api/CollectionReportApi/GetCollectionReportbyDate",
            type: "Get",
            contentType: "application/json; charset=utf-8",
            data: {
                FromDate: fromDate, ToDate: toDate, StorName: Pharmacy
            },
            beforeSend: function () { $("#loading").css("display", "block"); },
            dataType: 'json',
            success: function (response) {
                var html = "";
                var ClientHeader = "";
                var Sno = 0;
                //$("#tblCollectionReport tbody").empty();
                //$("#tblReturnCollectionReport tbody").empty();
                //$("#tblSummaryReport tbody").empty();
                //$("#tblCollectionDueCollectionReport tbody").empty();
                //$("#tblPaymentReport tbody").empty();
                //$("#tblFreeCollectionReport tbody").empty();

                if (response.ClientDetails.length > 0) {
                    //Client Deatils
                    var ClientName = response.ClientDetails[0].ClientName;
                    ClientHeader += "<hr>";
                    ClientHeader += "<div style='text-align: Center;font-size: 14px;font-weight: 700;'>" + ClientName + "</div><br/>";
                    ClientHeader += "<table  style='font-family:sans-serif;font-size: 12px;font-weight: 700;border-collapse:collapse;width: 100%;'><tr>";
                    ClientHeader += "<td style='width:110px;'>From Date</td><td>" + $('#txtFromDate').val() + "</td>";
                    ClientHeader += "<td style='width:110px;'>To Date</td><td>" + $('#txtTodate').val() + "</td><td style='width:110px;'>Outlet</td><td>" + $('#drpPharmacy').val() + "</td>";
                    ClientHeader += "</tr></table>";
                    ClientHeader += "<hr>";

                    html += ClientHeader;
                    //$("#ClinetDeatils").html(html);
                }
                if (response.Header.length > 0) {

                    html += "<h6>Sales Collection</h6>";
                    html += "<table border='1' style='font-family:sans-serif;font-size: 12px;font-weight: 500;border-collapse:collapse;width: 100%;'>";
                    html += "<thead>";
                    html += "<tr>";
                    html += "<th>S.No</th>";
                    html += "<th>Bill No</th>";
                    html += "<th>Bill Date</th>";
                    html += "<th>Patient ID</th>";
                    html += "<th>Name</th>";
                    html += "<th>Type</th>";
                    html += "<th>Amt</th>";
                    html += "<th>Tax</th>";
                    html += "<th>Round</th>";
                    html += "<th>Total</th>";
                    html += "<th>Collected</th>";
                    html += "<th>Due</th>";
                    html += "<th>Cash</th>";
                    html += "<th>Debit</th>";
                    html += "<th>Credit</th>";
                    html += "<th>Bank</th>";
                    html += "<th>Warehouse</th>";
                    html += "</tr>";
                    html += "</thead>";
                    html += "<tbody>";
                    for (PCHeader = 0; PCHeader < response.Header.length; PCHeader++) {
                        Sno = PCHeader + 1;
                        var PH_CSH_BILLNO = response.Header[PCHeader].PH_CSH_BILLNO;
                        var PH_CSH_BILLDT = response.Header[PCHeader].PH_CSH_BILLDT;
                        var PH_CSH_PATNAME = response.Header[PCHeader].PH_CSH_PATNAME;
                        var PH_CSH_PATID = response.Header[PCHeader].PH_CSH_PATID;
                        var PH_CSH_TOTAMOUNT = response.Header[PCHeader].PH_CSH_TOTAMOUNT;
                        var PH_CSH_TAXAMOUNT = response.Header[PCHeader].PH_CSH_TAXAMOUNT;
                        var PH_CSH_ROUNDOFF = response.Header[PCHeader].PH_CSH_ROUNDOFF;
                        var PH_CSH_NETTAMOUNT = response.Header[PCHeader].PH_CSH_NETTAMOUNT;
                        var PH_CSH_CASHRECIVEDAMT = response.Header[PCHeader].PH_CSH_CASHRECIVEDAMT;
                        var StoreName = response.Header[PCHeader].StoreName;
                        var PH_CSH_PAYMENTMODE = response.Header[PCHeader].PH_CSH_PAYMENTMODE;
                        var PH_CSH_CASHAMT = response.Header[PCHeader].CashAmt;
                        var PH_CSH_CREDITCARDAMT = response.Header[PCHeader].CreditCardAmt;
                        var PH_CSH_DEBITCARDAMT = response.Header[PCHeader].DebitCardAmt;
                        var PH_CSH_BANKAMT = response.Header[PCHeader].ThroughBankAmt;
                        var PH_CSH_PATTYPE = response.Header[PCHeader].PH_CSH_PATTYPE;
                        var PH_CSH_PENDINGTOPAY = response.Header[PCHeader].PH_CSH_PENDINGTOPAY;

                        html += "<tr ><td>" + Sno + "</td>";
                        html += "<td>" + PH_CSH_BILLNO + "</td>";
                        html += "<td>" + PH_CSH_BILLDT + "</td>"; //Uncommented to show bill date as requested by user - Habib 14/09/2021
                        html += "<td>" + PH_CSH_PATID + "</td>";
                        html += "<td>" + PH_CSH_PATNAME + "</td>";
                        html += "<td >" + PH_CSH_PATTYPE + "</td>";
                        html += "<td class='CAmount'>" + PH_CSH_TOTAMOUNT + "</td>";
                        html += "<td class='CTaxAmt'>" + PH_CSH_TAXAMOUNT + "</td>";
                        html += "<td class='CRound'>" + PH_CSH_ROUNDOFF + "</td>";
                        html += "<td class='CNetAmt'>" + PH_CSH_NETTAMOUNT + "</td>";
                        html += "<td class='CRecAmt'>" + PH_CSH_CASHRECIVEDAMT + "</td>";
                        html += "<td class='CDueAmt'>" + PH_CSH_PENDINGTOPAY + "</td>";
                        html += "<td class='CRCashAmt'>" + PH_CSH_CASHAMT + "</td>";
                        html += "<td class='CRCreditAmt'>" + PH_CSH_CREDITCARDAMT + "</td>";
                        html += "<td class='CRDebitAmt'>" + PH_CSH_DEBITCARDAMT + "</td>";
                        html += "<td class='CRBankAmt'>" + PH_CSH_BANKAMT + "</td>";
                        html += "<td>" + StoreName + "</td>";
                        html += "</tr>";
                    }


                    //$("#tblCollectionReport tbody").append(html);

                    CollectionTotalCalculation();
                    html += "<td colspan='6'>Total</td>";
                    html += "<td>" + $("#hidAmount").val() + "</td>";
                    html += "<td>" + $("#hidTax").val() + "</td>";
                    html += "<td>" + $("#hidRound").val() + "</td>";
                    html += "<td>" + $("#hidNetAmt").val() + "</td>";
                    html += "<td>" + $("#hidAmountRecAmount").val() + "</td>";
                    html += "<td>" + $("#hidPendingAmt").val() + "</td>";
                    html += "<td>" + $("#hideRecCashAmount").val() + "</td>";
                    html += "<td>" + $("#hideRecCreditAmount").val() + "</td>";
                    html += "<td>" + $("#hideRecDebitAmount").val() + "</td>";
                    html += "<td>" + $("#hideRecBankAmount").val() + "</td>";
                    html += "<td colspan='2'></td>";

                    html += "</tbody>";
                    html += "</table>";
                    html += "<br/>";
                    //$("#tblCollectionReport tbody").append(html);
                    if (response.Free.length > 0) {
                        html += "<h6>Free Summary</h6>";
                        html += "<table border='1' style='font-family:sans-serif;font-size: 12px;font-weight: 500;border-collapse:collapse;width: 100%;'>";
                        html += "<thead>";
                        html += "<tr>";
                        html += "<th>S.No</th>";
                        html += "<th>Group Name</th>";
                        html += "<th>Amount</th>";
                        html += "<th>Tax</th>";
                        html += "<th>Collected</th>";
                        html += "</tr>";
                        html += "</thead >";
                        html += "<tbody>";
                        for (PCHeader = 0; PCHeader < response.Free.length; PCHeader++) {
                            Sno = PCHeader + 1;
                            var GroupName = response.Free[PCHeader].GroupName;
                            var Amount = response.Free[PCHeader].Amount;
                            var Tax = response.Free[PCHeader].Tax;
                            var ReceivedAmt = response.Free[PCHeader].ReceivedAmt;

                            html += "<tr ><td>" + Sno + "</td>";
                            html += "<td>" + GroupName + "</td>";
                            html += "<td class='FAmount'>" + Amount + "</td>";
                            html += "<td class='FTaxAmt'>" + Tax + "</td>";
                            html += "<td class='FRecAmt'>" + ReceivedAmt + "</td>";
                            html += "</tr>";
                        }


                        //$("#tblFreeCollectionReport tbody").append(html);
                        FreeCalculation();

                        html += "<tr>";
                        html += "<td colspan='2'>Total</td>";
                        html += "<td>" + $("#hideFAmount").val() + "</td>";
                        html += "<td>" + $("#hideFTax").val() + "</td>";
                        html += "<td>" + $("#hideFCollectedAmt").val() + "</td>";
                        html += "</tr>";

                        html += "</tbody>";
                        html += "</table>";
                        html += "<br/>";
                        //$("#tblFreeCollectionReport tbody").append(html);
                    }

                    if (response.DueCollection.length > 0) {

                        html += "<h6>Due Collection</h6>";
                        html += " <table border='1' style='font-family:sans-serif;font-size: 12px;font-weight: 500;border-collapse:collapse;width: 100%;'>";
                        html += "<thead>";
                        html += "<tr>";
                        html += "<th>Bill NO</th>";
                        html += "<th>Date</th>";
                        html += "<th>Patient ID</th>";
                        html += "<th>Name</th>";
                        html += "<th>Total Amt</th>";
                        html += "<th>Due</th>";
                        html += "<th>Collected</th>";
                        html += "<th>Pending To Pay</th>";
                        html += "<th style='display:none;'>Received Amt</th>";
                        html += "</tr>";
                        html += "</thead>";
                        html += "<tbody>";

                        for (PCHeader = 0; PCHeader < response.DueCollection.length; PCHeader++) {
                            Sno = PCHeader + 1;
                            var BillNo = response.DueCollection[PCHeader].BillNo;
                            var PH_CSH_PATID = response.DueCollection[PCHeader].PH_CSH_PATID;
                            var PH_CSH_PATNAME = response.DueCollection[PCHeader].PH_CSH_PATNAME;
                            var TotalAmount = response.DueCollection[PCHeader].TotalAmount;
                            var DueAmount = response.DueCollection[PCHeader].DueAmount;
                            var DueCollectedAmt = response.DueCollection[PCHeader].DueCollectedAmt;
                            var CurrentDue = response.DueCollection[PCHeader].CurrentDue;
                            var CollectedAmt = response.DueCollection[PCHeader].CollectedAmt;
                            var CreatedDate = response.DueCollection[PCHeader].CreatedDate;

                            html += "<tr>";
                            html += "<td>" + BillNo + "</td>";
                            html += "<td>" + CreatedDate + "</td>";
                            html += "<td>" + PH_CSH_PATID + "</td>";
                            html += "<td>" + PH_CSH_PATNAME + "</td>";
                            html += "<td >" + TotalAmount + "</td>";
                            html += "<td class='DueAmt'>" + DueAmount + "</td>";
                            html += "<td class='DueColledtedAmt'>" + DueCollectedAmt + "</td>";
                            html += "<td class='PendingPay'>" + CurrentDue + "</td>";
                            html += "<td style='display:none'>" + CollectedAmt + "</td>";
                            html += "</tr>";
                        }
                        $("#tblCollectionDueCollectionReport tbody").append(html);
                        //html = "";
                        DueCollectionCalculation();
                        html += "<tr><td colspan='5'>Total</td>";
                        html += "<td>" + $("#hideDueAmount").val() + "</td>";
                        html += "<td>" + $("#hideDueColledtedAmount").val() + "</td>";
                        html += "<td>" + $("#hidePendingAmount").val() + "</td></tr>";

                        html += "</tbody>";
                        html += "</table>";
                        html += "<br/>";
                        $("#tblCollectionDueCollectionReport tbody").append(html);
                    }
                    if (response.Return.length > 0) {

                        html += "<h6>Return</h6>";
                        html += " <table border='1' style='font-family:sans-serif;font-size: 12px;font-weight: 500;border-collapse:collapse;width: 100%;'>";
                        html += "<thead>";
                        html += "<tr>";
                        html += "<th>S.No</th>";
                        html += "<th>Bill No</th>";
                        html += "<th>Bill Date</th>"; //@* Uncommented to show bill date as requested by user - Habib 14 / 09 / 2021 * @
                            html+="<th>Patient ID</th>";
                        html += "<th>Name</th>";
                        html += "<th>Amount</th>";
                        html += "<th>Tax</th>";
                        html += "<th>Rounded Of</th>";
                        html += "<th>Total Amount</th>";
                        html += "<th>Collected</th>";
                        html += "<th>Warehouse</th>";
                        html += "<th>Mode</th>";
                        html += "</tr>";
                        html += "</thead>";
                        html += "<tbody>";
                        Sno = 0;
                        for (PCReturn = 0; PCReturn < response.Return.length; PCReturn++) {
                            Sno = PCReturn + 1;
                            var PH_RET_BILLNO = response.Return[PCReturn].PH_RET_BILLNO;
                            var PH_RET_BILLDT = response.Return[PCReturn].PH_RET_BILLDT;
                            var PH_RET_PATID = response.Return[PCReturn].PH_RET_PATID;
                            var PH_RET_PATNAME = response.Return[PCReturn].PH_RET_PATNAME;
                            var PH_RET_TOTAMOUNT = response.Return[PCReturn].PH_RET_TOTAMOUNT;
                            var PH_RET_TAXAMOUNT = response.Return[PCReturn].PH_RET_TAXAMOUNT;
                            var PH_RET_ROUNDOFF = response.Return[PCReturn].PH_RET_ROUNDOFF;
                            var PH_RET_NETTAMOUNT = response.Return[PCReturn].PH_RET_NETTAMOUNT;
                            var PH_RET_CASHRECIVEDAMT = response.Return[PCReturn].PH_RET_CASHRECIVEDAMT;
                            var StoreName = response.Return[PCReturn].StoreName;
                            var PH_RET_PAYMENTMODE = response.Return[PCReturn].PH_RET_PAYMENTMODE;

                            html += "<tr ><td>" + Sno + "</td>";
                            html += "<td>" + PH_RET_BILLNO + "</td>";
                            html += "<td>" + PH_RET_BILLDT + "</td>"; //Uncommented to show bill date as requested by user - Habib 14/09/2021
                            html += "<td>" + PH_RET_PATID + "</td>";
                            html += "<td>" + PH_RET_PATNAME + "</td>";
                            html += "<td class='RAmount'>" + PH_RET_TOTAMOUNT + "</td>";
                            html += "<td class='RTaxAmt'>" + PH_RET_TAXAMOUNT + "</td>";
                            html += "<td class='RRound'>" + PH_RET_ROUNDOFF + "</td>";
                            html += "<td class='RNetAmt'>" + PH_RET_NETTAMOUNT + "</td>";
                            html += "<td class='RRecAmt'>" + PH_RET_CASHRECIVEDAMT + "</td>";
                            html += "<td>" + StoreName + "</td>";
                            html += "<td>" + PH_RET_PAYMENTMODE + "</td>";
                            html += "</tr>";
                        }
                        //$("#tblReturnCollectionReport tbody").append(html);
                        //html = "";
                        ReturnCollectionTotalCalculation();
                        html += "<tr>";
                        html += "<td colspan='5'>Total</td>";
                        html += "<td>" + $("#hidRAmount").val() + "</td>";
                        html += "<td>" + $("#hidRTax").val() + "</td>";
                        html += "<td>" + $("#hidRRound").val() + "</td>";
                        html += "<td>" + $("#hidRNetAmt").val() + "</td>";
                        html += "<td>" + $("#hidRAmountRecAmount").val() + "</td>";
                        html += "<td></td>";
                        html += "<td></td>";
                        html += "</tr>";
                        //$("#tblReturnCollectionReport tbody").append(html);

                        html += "</tbody>";
                        html += "</table>";
                        html += "<br/>";
                    }
                    //else {
                    //    //html = "";
                    //    ReturnCollectionTotalCalculation();
                    //    html += "<tr>";
                    //    html += "<td colspan='5'>Total</td>";
                    //    html += "<td>" + $("#hidRAmount").val() + "</td>";
                    //    html += "<td>" + $("#hidRTax").val() + "</td>";
                    //    html += "<td>" + $("#hidRRound").val() + "</td>";
                    //    html += "<td>" + $("#hidRNetAmt").val() + "</td>";
                    //    html += "<td>" + $("#hidRAmountRecAmount").val() + "</td>";
                    //    html += "<td></td>";
                    //    html += "</tr>";
                    //    html += "<br/>";
                    //    //$("#tblReturnCollectionReport tbody").append(html);
                    //}

                    html += "<h6>Collection Summary</h6>";

                    html += "<table style='width:100%;'>";
                    html += "<tr>";

                    if (response.Summary.length > 0) {
                        //$("#tblSummaryReport tbody").empty();
                        //html = "";
                        html += "<td style='width:50%;'>";

                        html += "<table border='1' style='font-family:sans-serif;font-size: 12px;font-weight: 500;border-collapse:collapse;width:90%;'>";
                        html += "<thead>";
                        html += "<tr>";
                        html += "<th>Type</th>";
                        html += "<th>Amount</th>";
                        html += "</tr>";
                        html += "</thead>";
                        html += "<tbody>";

                        for (PCHeader = 0; PCHeader < response.Summary.length; PCHeader++) {
                            Sno = PCHeader + 1;
                            var PatientType = response.Summary[PCHeader].PatientType;
                            var ReceivedAmt = response.Summary[PCHeader].ReceivedAmt;

                            html += "<tr>";
                            html += "<td>" + PatientType + "</td>";
                            html += "<td class='SumAmount' style='text-align:right;'>" + ReceivedAmt + "</td>";
                            html += "</tr>";
                        }
                        //$("#tblSummaryReport tbody").append(html);
                        if (response.DueSummary.length > 0) {
                            for (PCHeader = 0; PCHeader < response.DueSummary.length; PCHeader++) {
                                Sno = PCHeader + 1;
                                var PatientType = response.DueSummary[PCHeader].PatientType;
                                var ReceivedAmt = response.DueSummary[PCHeader].ReceivedAmt;

                                html += "<tr>";
                                html += "<td>" + PatientType + "</td>";
                                html += "<td class='SumAmount' style='text-align:right;'>" + ReceivedAmt + "</td>";
                                html += "</tr>";
                            }
                            //$("#tblSummaryReport tbody").append(html);
                        }
                        var FreeAmount = $("#hideFCollectedAmt").val();
                        if (FreeAmount.length > 0) {
                            html += "<tr>";
                            html += "<td>Free Collection</td>";
                            html += "<td class='SumAmount' style='text-align:right;'>" + FreeAmount + "</td>";
                            html += "</tr>";
                            //$("#tblSummaryReport tbody").append(html);
                        }
                        if (response.ReturnSummary.length > 0) {
                            var SalRetTotalAmount = 0;
                            for (PCHeader = 0; PCHeader < response.ReturnSummary.length; PCHeader++) {
                                Sno = PCHeader + 1;
                                var PatientType = response.ReturnSummary[PCHeader].PatientType;
                                var ReceivedAmt = parseFloat(response.ReturnSummary[PCHeader].ReceivedAmt);
                                SalRetTotalAmount = SalRetTotalAmount + ReceivedAmt;
                                $("#hideFinalRetAmt").val(SalRetTotalAmount);
                                html += "<tr>";
                                html += "<td>" + PatientType + "</td>";
                                html += "<td class='SumAmount' style='text-align:right;'>-" + ReceivedAmt + "</td>";
                                html += "</tr>";
                            }
                            //$("#tblSummaryReport tbody").append(html);
                        }
                        if (response.CheckAmt.length > 0) {
                            var SalCheckTotalAmount = 0;
                            for (PCHeader = 0; PCHeader < response.CheckAmt.length; PCHeader++) {
                                Sno = PCHeader + 1;
                                var PatientType = response.CheckAmt[PCHeader].PatientType;
                                var ReceivedAmt = parseFloat(response.CheckAmt[PCHeader].ReceivedAmt);
                                SalCheckTotalAmount = ReceivedAmt;
                                $("#hideCheckAmount").val(SalCheckTotalAmount);
                                html += "<tr>";
                                html += "<td>" + PatientType + "</td>";
                                html += "<td class='SumAmount' style='text-align:right;'>-" + ReceivedAmt + "</td>";
                                html += "</tr>";
                            }
                            //$("#tblSummaryReport tbody").append(html);
                        }
                        SummaryTotalCalculation();
                        html += "<tr>";
                        html += "<td>Total</td>";
                        html += "<td style='text-align:right;'>" + $("#hideSummaryAmount").val() + "</td>";
                        html += "</tr>";
                        //$("#tblSummaryReport tbody").append(html);

                        html += "</tbody>";
                        html += "</table>";

                        html += "</td>";
                    }
                    if (response.PaymentMode.length > 0) {
                        html += "<td>";

                        html += "<table border='1' style='font-family:sans-serif;font-size: 12px;font-weight: 500;border-collapse:collapse;width: 90%;display:none;'>";
                        html += "<thead>";
                        html += "<tr>";
                        html += "<th>Payment Mode</th>";
                        html += "<th>Amount</th>";
                        html += "</tr>";
                        html += "</thead>";
                        html += "<tbody>";


                        for (PCHeader = 0; PCHeader < response.PaymentMode.length; PCHeader++) {
                            var Cash = response.PaymentMode[PCHeader].Cash;
                            var CreditCard = response.PaymentMode[PCHeader].CreditCard;
                            var DebitCard = response.PaymentMode[PCHeader].DebitCard;
                            var ThroughBank = response.PaymentMode[PCHeader].ThroughBank;
                            var Cheque = response.PaymentMode[PCHeader].Cheque;
                            html += "<tr>";
                            html += "<td>Cash</td>";
                            html += "<td class='PaySum'>" + Cash + "</td>";
                            html += "</tr>";
                            html += "<tr>";
                            html += "<td>CreditCard</td>";
                            html += "<td class='PaySum'>" + CreditCard + "</td>";
                            html += "</tr>";
                            html += "<tr>";
                            html += "<td>DebitCard</td>";
                            html += "<td class='PaySum'>" + DebitCard + "</td>";
                            html += "</tr>";
                            html += "<tr>";
                            html += "<td>Bank</td>";
                            html += "<td class='PaySum'>" + ThroughBank + "</td>";
                            html += "</tr>";
                            html += "<tr>";
                            html += "<td>Cheque</td>";
                            html += "<td class='PaySum'>" + Cheque + "</td>";
                            html += "</tr>";
                            html += "<tr>";
                            html += "<td>Sales Return</td>";
                            html += "<td class='PaySum'>-" + $("#hideFinalRetAmt").val() + "</td>";
                            html += "</tr>";
                        }
                        //$("#tblPaymentReport tbody").append(html);
                        PaySummaryTotalCalculation();
                        html += "<tr>";
                        html += "<td>Total</td>";
                        html += "<td>" + $("#hidePaymentAmount").val() + "</td>";
                        html += "</tr>";
                        //$("#tblPaymentReport tbody").append(html);

                        html += "</tbody>";
                        html += "</table>";
                        html += "<br/>";

                        html += "</td>";
                    }

                    html += "</tr>";
                    html += "</table>";
                }
                sessionStorage.setItem("PrintDetails", html);
                openRequestedPopups();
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
    catch (e) { console.log(e); }
}
//#endregion