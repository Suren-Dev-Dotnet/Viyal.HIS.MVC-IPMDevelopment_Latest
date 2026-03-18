$(document).ready(function () {
    $("#ShowBills").hide();
    DateBindforDueCollection();
    GetDuePatientsByHospital();
});






function DateBindforDueCollection() {
    try {
        var today = new Date();
        var yesterday = new Date() - 1;
        var currentyear = today.getFullYear();
        var onetwentyyearback = currentyear - 120;
        var daterange = onetwentyyearback + ':' + currentyear;
        var hour = today.getHours();
        var minutes = today.getMinutes();
        var todayTime = hour + " : " + minutes;
        $("#FromDate").datepicker({
            changeMonth: true,
            changeYear: true,
            yearRange: daterange,
            dateFormat: 'dd/mm/yy',
            endDate: "today",
            maxDate: today
        });
        $("#ToDate").datepicker({
            changeMonth: true,
            changeYear: true,
            yearRange: daterange,
            dateFormat: 'dd/mm/yy',
            endDate: "today",
            maxDate: today
        });
        //$("#FromDate").datepicker('setDate', new Date());
        $("#ToDate").datepicker("setDate", new Date());
    }
    catch (e) {
        console.log(e);
    }
}

//GetDueDate 

function GetDuePatientsByHospital() {
    var SearchTerm = $('#txtPatientDueSearch').val();
    var FromDate = $("#FromDate").val();
    var ToDate = $("#ToDate").val();
    $.ajax({
        url: "/api/DueCollection/GetDuePatientsByHospital/?&FromDate=" + FromDate + "&ToDate=" + ToDate + "&SearchTerm=" + SearchTerm + "", 
        type: "GET",
        dataType: "json",
        data: {
            SearchTerm: SearchTerm,
            FromDate: FromDate,
            ToDate: ToDate
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                var TotalDue = response[0].TotalDue;
                $("#tblduetotal").val(TotalDue);
                $("#tblDueCollection tbody").empty();
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var PH_CSH_PATID = response[PCHeader].PH_CSH_PATID;
                    var PH_CSH_PATNAME = response[PCHeader].PH_CSH_PATNAME;
                    var PendingAmount = response[PCHeader].PendingAmount;
                    var PH_CSH_PAYMENTMODE = response[PCHeader].PH_CSH_PAYMENTMODE;
                    var PH_CSH_Company = response[PCHeader].PH_CSH_Company;
                    var InsuranceName = response[PCHeader].InsuranceName;

                    html += "<tr onclick='SelectedPatient(this)'><td>" + Sno + "</td>";//0
                    html += "<td>" + PH_CSH_PATID + "</td>";//1
                    html += "<td>" + PH_CSH_PATNAME + "</td>";//2
                    html += "<td>" + PendingAmount + "</td>";//3
                    html += "<td>" + PH_CSH_PAYMENTMODE + "</td>";//4
                    if (PH_CSH_Company != "") {
                        html += "<td>" + PH_CSH_Company + "</td>";//5
                    }
                    else if (InsuranceName != "") {
                        html += "<td>" + InsuranceName + "</td>";//5
                    }
                    html += "</tr>";
                }
                $("#tblDueCollection tbody").append(html);
                $("#ShowBills").hide();

            }
            else {
                $("#tblDueCollection tbody").empty();
                $("#tblduetotal").val(0);
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function GetDuePatientsByHospitalSearch() {
    $.ajax({
        url: "/api/DueCollection/GetDuePatientsByHospitalSearch",
        type: "GET",
        dataType: "json",
        data: {
            PatientID: PatientID
            //PaymentMode: PaymentMode,
            //PatientName: PatName
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                $("#tblDueCollection tbody").empty();
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var PH_CSH_PATID = response[PCHeader].PH_CSH_PATID;
                    var PH_CSH_PATNAME = response[PCHeader].PH_CSH_PATNAME;
                    var PendingAmount = response[PCHeader].PendingAmount;
                    var PH_CSH_PAYMENTMODE = response[PCHeader].PH_CSH_PAYMENTMODE;

                    html += "<tr onclick='SelectedPatient(this)'><td>" + Sno + "</td>";//0
                    html += "<td>" + PH_CSH_PATID + "</td>";//1
                    html += "<td>" + PH_CSH_PATNAME + "</td>";//2
                    html += "<td>" + PendingAmount + "</td>";//3
                    html += "<td>" + PH_CSH_PAYMENTMODE + "</td>";//4
                    html += "</tr>";
                }
                $("#tblDueCollection tbody").append(html);
                $("#ShowBills").hide();
            }
            else {
                $("#tblDueCollection tbody").empty();
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function GetDueBillByPatinetID(PatientID, PaymentMode, PatName) {
    $.ajax({
        url: "/api/DueCollection/GetDueBillByPatinetID",
        type: "GET",
        data: {
            PatientID: PatientID,
            PaymentMode: PaymentMode,
            PatientName: PatName
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                $("#tblDueBills tbody").empty();
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var PH_CSH_BILLNO = response[PCHeader].PH_CSH_BILLNO;
                    var PH_CSH_BILLDT = response[PCHeader].PH_CSH_BILLDT;
                    var PH_CSH_NETTAMOUNT = response[PCHeader].PH_CSH_NETTAMOUNT;
                    var PH_CSH_PENDINGTOPAY = response[PCHeader].PH_CSH_PENDINGTOPAY;
                    PH_CSH_PAYMENTMODE = response[PCHeader].PH_CSH_PAYMENTMODE;

                    html += "<tr><td>" + Sno + "</td>";//0
                    html += "<td>" + PH_CSH_BILLNO + "</td>";//1
                    html += "<td>" + PH_CSH_BILLDT + "</td>";//2
                    html += "<td>" + PH_CSH_NETTAMOUNT + "</td>";//3
                    html += "<td>" + PH_CSH_PENDINGTOPAY + "</td>";//4
                    html += "<td>" + PH_CSH_PAYMENTMODE + "</td>";//4
                    html += "</tr>";
                }
                $("#tblDueBills tbody").append(html);
            }
            else {
                $("#tblDueBills tbody").empty();
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function SelectedPatient(selectedrow) {
    var myrow = selectedrow.rowIndex;
    var PatientID = selectedrow.cells[1].innerHTML;
    var PatName = selectedrow.cells[2].innerHTML;
    var DueAmount = selectedrow.cells[3].innerHTML;
    var PaymentMode = selectedrow.cells[4].innerHTML;
    $("#Payment").show();
    if (PaymentMode === 'IP Payment' || PaymentMode === 'Company Payment' || PaymentMode ==='Insurance Payment') {
        //$("#Payment").hide();
        $("#Hospital").show();
    }
    else {
        //$("#Payment").show();
        $("#Hospital").hide();
    }
    $("#hidPayment").val(PaymentMode);
    $("#lblDuePatientID").text(PatientID);
    $("#lblDuePatinetName").text(PatName);
    $("#lblDueAmountToPay").text(DueAmount)// + " - " + PaymentMode);
    $("#DuePatientDetails").show();

    $("#DueDetails").hide();
    $("#ShowBills").show();

    GetDueBillByPatinetID(PatientID, PaymentMode, PatName);
    if (PaymentMode === 'IP Payment' || PaymentMode === 'Insurance Payment') {
        $('#txtCashAmount').val('');
        $('#txtDebitCard').val('');
        $('#txtCreditCard').val('');
        $('#txtBank').val('');
        $('#txtCheque').val('');
        $('#txtDebitCardRef').val('');
        $('#txtCreditCardRef').val('');
        $('#txtBankRef').val('');
        $('#txtChequeRef').val('');
    }
    else if (PaymentMode === 'Company Payment') {
        $('#txtCashAmount').val('').prop('disabled', true);
        $('#txtDebitCard').val('').prop('disabled', true);
        $('#txtCreditCard').val('').prop('disabled', true);
        $('#txtBank').val('').prop('disabled', true);
        $('#txtCheque').val('').prop('disabled', true);
        $('#txtDebitCardRef').prop('disabled', true);
        $('#txtCreditCardRef').prop('disabled', true);
        $('#txtBankRef').val('').prop('disabled', true);
        $('#txtChequeRef').val('').prop('disabled', true);
    }
    else {
        $('#txtCashAmount').val('');
        $('#txtDebitCard').val('');
        $('#txtCreditCard').val('');
        $('#txtBank').val('');
        $('#txtCheque').val('');
        $('#txtDebitCardRef').val('');
        $('#txtCreditCardRef').val('');
        $('#txtBankRef').val('');
        $('#txtChequeRef').val('');
    }
  
}
function isNumberAndDecimal(el, evt) {
    var charCode = (evt.which) ? evt.which : event.keyCode
    var number = el.value.split('.');
    if (charCode != 46 && charCode > 32 && (charCode < 48 || charCode > 57) || (charCode == 32))

        return false;

    if (number.length > 1 && charCode == 46) {
        return false;
    }
    return true;
}
function Getduedetails() {
    $("#ShowBills").hide();
    $("#DuePatientDetails").show();

    $("#DueDetails").show();
}
function SaveDueCollection() {
    var CashReceivedAmt = 0;
    var DebitCardAmt = 0;
    var CreditCardAmt = 0;
    var ThroughBankAmt = 0;
    var ChequeAmt = 0;
    var totalAmountPendingToPay = 0;
    var txt = "Required to fill the following field(s)";
    var opt = 0;

    if ($("#txtCashAmount").val().length > 0)
        CashReceivedAmt = parseFloat($("#txtCashAmount").val());
    if ($("#txtDebitCard").val().length > 0)
        DebitCardAmt = parseFloat($("#txtDebitCard").val());
    if ($("#txtCreditCard").val().length > 0)
        CreditCardAmt = parseFloat($("#txtCreditCard").val());
    if ($("#txtBank").val().length > 0)
        ThroughBankAmt = parseFloat($("#txtBank").val());
    if ($("#txtCheque").val().length > 0)
        ChequeAmt = parseFloat($("#txtCheque").val());

    var PaymentMode = $("#hidPayment").val();
    var CreditCardNumber = $("#txtCreditCardRef").val(); 
    var DebitCardNumber = $("#txtDebitCardRef").val();
    var ChequeNo = $("#txtChequeRef").val();
    var BankRefNo = $("#txtBankRef").val();
    var TotalDueAmt = parseFloat(CashReceivedAmt) + parseFloat(DebitCardAmt) + parseFloat(ThroughBankAmt) + parseFloat(ChequeAmt) + parseFloat(CreditCardAmt);
    //if (PaymentMode === 'IP Payment') {
    //    TotalDueAmt = parseFloat($("#txtByHospital").val());
    //}
    if (TotalDueAmt > 0) {
        var BillInfo = new Array();
        BillInfo.length = 0;
        var tblDrugSales = document.getElementById("tblDueBills");
        var rowtblDrugSales = tblDrugSales.rows.length;
        for (M = 1; M < rowtblDrugSales; M++) {
            var rowDrug = tblDrugSales.rows[M];
            var ObjectDetails = new Object();
            ObjectDetails.PH_CSH_BILLNO = parseFloat(rowDrug.cells[1].innerHTML);
            ObjectDetails.PH_CSH_BILLDT = "";
            ObjectDetails.PH_CSH_NETTAMOUNT = parseFloat(rowDrug.cells[3].innerHTML);
            ObjectDetails.PH_CSH_PENDINGTOPAY = parseFloat(rowDrug.cells[4].innerHTML);
            ObjectDetails.PH_CSH_PAYMENTMODE = rowDrug.cells[5].innerHTML;
            var Total = parseFloat(rowDrug.cells[4].innerHTML);
            totalAmountPendingToPay = totalAmountPendingToPay + Total;
            BillInfo.push(ObjectDetails);

        }
        if (TotalDueAmt > totalAmountPendingToPay) {
            alert("Cannot Enter Greater Than Due Amount ");
            return false;
        }
        else {
            if (DebitCardAmt != 0) {
                if (DebitCardNumber != null && DebitCardNumber != "") {
                    if (DebitCardNumber.length < 4) {
                        txt += "\n - Enter Debit Card Last 4 digit number.You have entered " + DebitCardNumber.length + " number only";
                        opt = 1;
                    }
                }
                else {
                    txt += "\n - Enter Debit Card Last 4 digit";
                    opt = 1;
                }
            }
            if (CreditCardAmt != 0) {
                if (CreditCardNumber != null && CreditCardNumber != "") {
                    if (CreditCardNumber.length < 4) {
                        txt += "\n - Enter Credit Card Last 4 digit number.You have entered " + CreditCardNumber.length + " number only";
                        opt = 1;
                    }
                }
                else {
                    txt += "\n - Enter Credit Card Last 4 digit";
                    opt = 1;
                }
            }
            if (ThroughBankAmt != 0) {
                if (BankRefNo == "") {
                    txt += "\n - Enter Bank Transaction ID";
                    opt = 1;
                }
            }
            if (ChequeAmt != 0) {
                if (ChequeNo == "") {
                    txt += "\n - Enter Cheque Number";
                    opt = 1;
                }
            }

            if (opt == 1) {
                alert(txt);
                return;
            }
            var sendJsonData = {
                DueAmount: parseFloat(TotalDueAmt),
                CashReceivedAmt: CashReceivedAmt,
                CreditCardAmt: CreditCardAmt,
                DebitCardAmt: DebitCardAmt,
                ThroughBankAmt: ThroughBankAmt,
                ChequeAmt: ChequeAmt,
                CreditCardNumber: CreditCardNumber,
                DebitCardNumber: DebitCardNumber,
                ChequeNo: ChequeNo,
                BankRefNum: BankRefNo,
                BillArray: BillInfo
            };
            $.ajax({
                url: "/api/DueCollection/SaveDueCollection",
                type: 'post',
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify(sendJsonData),
                dataType: "json",
                beforeSend: function () { $("#loading").css("display", "block"); },
                success: function (data) {
                    $("#tblDueBills tbody").empty();
                    $("#lblDuePatientID").text('');
                    $("#lblDuePatinetName").text('');
                    $("#lblDueAmountToPay").text('');
                    $("#txtDueAmount").val('');
                    $("#txtCashAmount").val('');
                    $("#txtDebitCard").val('');
                    $("#txtCreditCard").val('');
                    $("#txtBank").val('');
                    $("#txtCheque").val('');
                    $("#txtDebitCardRef").val('');
                    $("#txtCreditCardRef").val('');
                    $("#txtChequeRef").val('');
                    $("#txtBankRef").val('');
                    $("#txtByHospital").val('');
                    $("#ShowBills").hide();
                    $("#DueDetails").show();
                    $("#DuePatientDetails").show();
                    GetDuePatientsByHospital();
                },
                complete: function () { $("#loading").css("display", "none"); }
            });
        }
    }
    else {
        $("#txtDueAmount").focus();
        alert('Please Enter Due Amount');
    }
}