var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
var AmountArry = new Array();
var TaxArry = new Array();
var TotalAmtArry = new Array();
$(document).ready(function () {
    GetReturnStoreName();
   // GetSaledGstDetails();
    $('#btnReturnSales').click(function (event) {
        event.stopPropagation();
        SaveSalesReturn();
    });
});
function GetBillDetailsByBillNo() {
    
    var BillNO = $('#txtReturnBillNo').val();
    if (BillNO !== "") {
        BillNO = parseFloat($('#txtReturnBillNo').val());
    }
    $.ajax({
        url: "/Pharma/SalesReturn/IsDueBillByBillNo",
        type: "GET",
        data: {
            BillNo: BillNO
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response == "Due Bill") {
                alert("Cannot Return Due Bill. Please Pay The Due.");
            }
            else {
                $.ajax({
                    url: "/Pharma/SalesReturn/GetRetBillDrugDetailByBillNo",
                    type: "GET",
                    data: {
                        BillNo: BillNO
                    },
                    dataType: "json",
                    beforeSend: function () { $("#loading").css("display", "block"); },
                    success: function (response) {
                        if (response.PrintHeader.length > 0) {
                            $("#patientdetails").prop('hidden', false);
                            for (PCHeader = 0; PCHeader < response.PrintHeader.length; PCHeader++) {
                                var PH_CSH_BILLNO = response.PrintHeader[PCHeader].PH_CSH_BILLNO;
                                var PH_CSH_BILLDT = response.PrintHeader[PCHeader].PH_CSH_BILLDT;
                                var PH_CSH_PATNAME = response.PrintHeader[PCHeader].PH_CSH_PATNAME;
                                var PH_CSH_Relation = response.PrintHeader[PCHeader].PH_CSH_Relation;
                                var PH_CSH_PATSEX = response.PrintHeader[PCHeader].PH_CSH_PATSEX;
                                var PH_CSH_TOTAMOUNT = response.PrintHeader[PCHeader].PH_CSH_TOTAMOUNT;
                                var PH_CSH_TAXAMOUNT = parseFloat(response.PrintHeader[PCHeader].PH_CSH_TAXAMOUNT);
                                var TotalTaxDived = parseFloat(PH_CSH_TAXAMOUNT).toFixed(2) / 2;
                                TotalTaxDived = TotalTaxDived.toFixed(2);
                                var PH_CSH_CASHRECIVEDAMT = response.PrintHeader[PCHeader].PH_CSH_CASHRECIVEDAMT;
                                var PH_CSH_PATID = response.PrintHeader[PCHeader].PH_CSH_PATID;
                                var StoreName = response.PrintHeader[PCHeader].StoreName;
                                var PH_CSH_PAYMENTMODE = response.PrintHeader[PCHeader].PH_CSH_PAYMENTMODE;
                                $('#txtPatientId').html(PH_CSH_PATID);
                                $('#txtpatientName').html(PH_CSH_PATNAME);
                                $('#txtBillOrderdate').html(PH_CSH_BILLDT);
                                $('#txtCSH_PAYMENTMODE').val(PH_CSH_PAYMENTMODE);
                                $('#lblBillDate').prop('hidden', false);
                                $('#txtBillOrderdate').prop('hidden', false);
                                $('#lblPharmacyName').html(StoreName);
                            }
                            var Sno = 0;
                            $("#tblReturnBil tbody").empty();
                            var table = document.getElementById("tblReturnBil");
                            var html = "";
                            var Gst = $('#lblSalesGst').html();
                            for (PCDetails = 0; PCDetails < response.PrintDeatils.length; PCDetails++) {
                                Sno = Sno + 1;
                                var PH_CUR_DRUGBRANDNAME = response.PrintDeatils[PCDetails].PH_CUR_DRUGBRANDNAME;
                                var PH_CSHDTL_DRUGBATCHNO = response.PrintDeatils[PCDetails].PH_CSHDTL_DRUGBATCHNO;
                                var PH_CSHDTL_DRUGEXPIRYDT = response.PrintDeatils[PCDetails].PH_CSHDTL_DRUGEXPIRYDT;
                                var PH_CSHDTL_DRUG_QTY = response.PrintDeatils[PCDetails].PH_CSHDTL_DRUG_QTY;
                                var PH_CSHDTL_DRUG_AMTEACH = response.PrintDeatils[PCDetails].PH_CSHDTL_DRUG_AMTEACH;
                                var PH_CSHDTL_DRUG_ROWTOTALAMT = response.PrintDeatils[PCDetails].PH_CSHDTL_DRUG_ROWTOTALAMT;
                                var PHCSHDTL_DRUG_TAXVALUE = response.PrintDeatils[PCDetails].PHCSHDTL_DRUG_TAXVALUE;
                                var PH_CSHDTL_DRUG_NETTAMT = response.PrintDeatils[PCDetails].PH_CSHDTL_DRUG_NETTAMT;
                                var Uom = response.PrintDeatils[PCDetails].Uom;
                                var PH_CSHDTL_DRUG_TAXPERCENT = response.PrintDeatils[PCDetails].PH_CSHDTL_DRUG_TAXPERCENT;
                                var PH_ITEM_HSNCODE = response.PrintDeatils[PCDetails].PH_ITEM_HSNCODE;
                                var TaxDivied = parseFloat(PHCSHDTL_DRUG_TAXVALUE).toFixed(2) / 2;
                                TaxDivied = TaxDivied.toFixed(2);
                                var PH_CSHDTL_DRUGCODE = response.PrintDeatils[PCDetails].PH_CSHDTL_DRUGCODE;
                                var PH_CUR_STOCK_PURCHCOST = response.PrintDeatils[PCDetails].PH_CUR_STOCK_PURCHCOST;
                                var DiscountPrecenatge = response.PrintDeatils[PCDetails].DiscountPrecenatge;
                                html += "<tr>";
                                html += "<td style='display:none'>" + PH_CSHDTL_DRUGCODE + "</td>";//0
                                html += "<td >" + Sno + "</td>";//1
                                html += "<td >" + PH_CUR_DRUGBRANDNAME + "</td>";//2
                                html += "<td>" + PH_CSHDTL_DRUGBATCHNO + "</td>";//3
                                html += "<td>" + PH_CSHDTL_DRUGEXPIRYDT + "</td>";//4
                                html += "<td>" + DiscountPrecenatge + "</td>";//5 Cost
                                html += "<td>" + PH_CSHDTL_DRUG_QTY + "</td>";//6
                                if (PH_CSHDTL_DRUG_QTY > 0) {
                                    if (Gst = 'Registered') {
                                        ////var Cost = parseFloat(PH_CSHDTL_DRUG_AMTEACH).toFixed(2);
                                        ////var Tax = parseFloat(PH_CSHDTL_DRUG_TAXPERCENT).toFixed(2);
                                        ////var amt = parseFloat(Cost * PH_CSHDTL_DRUG_QTY).toFixed(2);
                                        ////var vatamt = parseFloat((amt * Tax) / 100).toFixed(2);
                                        ////var total = parseFloat(amt) + parseFloat(vatamt);
                                        ////total = total.toFixed(2);
                                        PH_CSHDTL_DRUG_ROWTOTALAMT = PH_CSHDTL_DRUG_ROWTOTALAMT;
                                        PHCSHDTL_DRUG_TAXVALUE = PHCSHDTL_DRUG_TAXVALUE;
                                        PH_CSHDTL_DRUG_NETTAMT = PH_CSHDTL_DRUG_NETTAMT;
                                    }
                                    else {
                                        var Cost = parseFloat(row.cells[5].innerHTML).toFixed(2);
                                        var Tax = parseFloat(row.cells[10].innerHTML).toFixed(2);
                                        var amt = parseFloat(Cost * RetQty).toFixed(2);
                                        var vatamt = 0;
                                        var total = parseFloat(amt) + parseFloat(vatamt);
                                        total = total.toFixed(2);
                                        PH_CSHDTL_DRUG_ROWTOTALAMT = amt;
                                        PHCSHDTL_DRUG_TAXVALUE = vatamt;
                                        PH_CSHDTL_DRUG_NETTAMT = total;
                                    }

                                }
                                else {
                                    PH_CSHDTL_DRUG_ROWTOTALAMT = 0;
                                    PHCSHDTL_DRUG_TAXVALUE = 0;
                                    PH_CSHDTL_DRUG_NETTAMT = 0;
                                }
                                html += "<td>" + PH_CSHDTL_DRUG_ROWTOTALAMT + "</td>";//7
                                html += "<td>" + PHCSHDTL_DRUG_TAXVALUE + "</td>";//8
                                html += "<td>" + PH_CSHDTL_DRUG_NETTAMT + "</td>";//9
                                html += "<td style='display:none'>" + PH_CSHDTL_DRUG_TAXPERCENT + "</td>";//10 TaxPre
                                if (PH_CSHDTL_DRUG_QTY > 0) {
                                    html += "<td> <input type='text' name='txtReturnQty' onchange='RetQty(this)' onkeypress='return isNumberKey(event)' class='form-control' style='width: 90px;'/></td>";//11
                                }
                                else {
                                    html += "<td> <input type='text' name='txtReturnQty' onchange='RetQty(this)' onkeypress='return isNumberKey(event)' class='form-control' disabled style='width: 90px;'/></td>";//11
                                }
                                html += "<td style='display:none'>" + PH_CUR_STOCK_PURCHCOST + "</td>";//12 PurCost
                                //Added extra columns to store Return calculations - Habib 21/10/2021.
                                html += "<td style='display:none'></td>";//13 Return Row Amount
                                html += "<td style='display:none'></td>";//14 Return Tax Amount
                                html += "<td style='display:none'></td>";//15 Return Net Amount
                                html += "</tr>";
                            }
                            $("#tblReturnBil tbody").append(html);
                            AmountArry.length = 0;
                            TaxArry.length = 0;
                            TotalAmtArry.length = 0;
                            ReturnTotalCalculation();
                            GetSaledGstDetails();
                        }
                        else {
                            $("#tblReturnBil tbody").empty();
                            AmountArry.length = 0;
                            TaxArry.length = 0;
                            TotalAmtArry.length = 0;
                            ReturnTotalCalculation();
                            GetSaledGstDetails();
                        }
                    },
                    complete: function () { $("#loading").css("display", "none"); }
                });

            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
}
function GetReturnStoreName() {
    $.ajax({
        url: "/Pharma/Invoice/GetStoreName",
        type: "GET",
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    var HIS_PH_STOREMASTER = response[PCHeader].HIS_PH_STOREMASTER;
                    var HIS_PH_STORENAME = response[PCHeader].HIS_PH_STORENAME;
                    $('#ddlReturnStoreName')
                        .append($("<option></option>").val(HIS_PH_STOREMASTER).html(HIS_PH_STORENAME));
                }
            }
        }
    });
}
function GetSaledGstDetails() {
    var StoreName = $("#lblPharmacyName").text();
    $.ajax({
        url: rootUrl + "/api/ClientMaster/GetWarehouseDeatilsByStoreName",
        type: 'Get',
        data: {
            StoreName: StoreName
        },
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                var GST = response[0].GstRequired;
                $('#lblSalesGst').html(GST);
            }
        }
    });
}
function RetQty(SelectedRow) {
    // var DrugName = $("#txtSearchDrugType").val();
    var dateObj = new Date();
    var table = document.getElementById("tblReturnBil");
    var row = SelectedRow.parentNode.parentNode;
    var ExpiryDate = row.cells[4].innerHTML;
    var splitDate = ExpiryDate.split("/") //0 - Month  1- Year
    var ExpiryMonth = splitDate[0]
    var ExpiryYear = splitDate[1]
    var Expirydt = new Date(ExpiryYear, ExpiryMonth - 1, 1);


    if (Expirydt <= dateObj) {
        alert("Date has Expired");
        row.cells[11].getElementsByTagName("input")[0].value = '';
        row.cells[11].getElementsByTagName("input")[0].readOnly = true;
        return false;
    }
    var DrugCodeisExits = row.cells[0].innerHTML;
    var qtyValue = row.cells[11].getElementsByTagName("input")[0].value;
    if (qtyValue === '0') {
        alert("Please Enter Quantity Greater Than Zero.")
        row.cells[11].getElementsByTagName("input")[0].value = '';
    }
    else if (qtyValue == "") {
        qtyValue = '0';
    }

    //1. Commented changing values in table columns because no need of calculation while entering Return qty - Habib 15/09/2021.
    //2. Calculation values has been stored in hidden table column - Habib 21/10/2021
    if (qtyValue.length > 0) {
        var RetQty = parseInt(qtyValue);
        var CurrentQty = parseInt(row.cells[6].innerHTML);
        var TaxPrec = parseFloat(row.cells[10].innerHTML);
        var table = document.getElementById("tblReturnBil");
        var Gst = $('#lblSalesGst').html();
        if (RetQty > CurrentQty) {
            RetQty = 0;
            alert("Please Enter value less than Dispense Qty ")
            row.cells[11].getElementsByTagName("input")[0].focus();
            row.cells[11].getElementsByTagName("input")[0].value = '';
        }
        /*if (RetQty <= CurrentQty) {*/
        var DrugCode = row.cells[0].innerHTML;
        var Itemname = row.cells[1].innerHTML;
        var Batchno = row.cells[3].innerHTML;

        var amt = 0;
        var vatamt = 0;
        var total = 0;
        if (Gst == "Registered") {
            var Cost = parseFloat(row.cells[5].innerHTML).toFixed(2);
            var Tax = parseFloat(row.cells[8].innerHTML).toFixed(2);
            var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
            $.ajax({
                url: "/Pharma/SalesReturn/RetDrugCalculation",
                type: "GET",
                data: {
                    Qty: RetQty,
                    Amt: Cost,
                    Tax: Tax,
                    CurrentQty: CurrentQty,
                    TaxPrec: TaxPrec
                },
                dataType: "json",
                success: function (response) {
                    if (response.length > 0) {
                        for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                            amt = response[PCHeader].NewBilling;
                            vatamt = response[PCHeader].Tax;
                            total = response[PCHeader].TotalAmt;
                            var AmountExists = AmountArry.findIndex(user => user.DrugCode === DrugCode && user.Batchno === Batchno);
                            if (AmountExists !== -1) AmountArry.splice(AmountExists, 1);

                            //row.cells[7].innerHTML = amt; // 1st Comment
                            row.cells[13].innerHTML = amt; //To get value while saving
                            var ObjectAmtDetails = new Object();
                            ObjectAmtDetails.DrugCode = DrugCode;
                            ObjectAmtDetails.Amount = amt;
                            ObjectAmtDetails.Batchno = Batchno;
                            AmountArry.push(ObjectAmtDetails);

                            var TaxExists = TaxArry.findIndex(user => user.DrugCode === DrugCode && user.Batchno === Batchno);
                            if (TaxExists !== -1) TaxArry.splice(TaxExists, 1);

                            //row.cells[8].innerHTML = vatamt; // 1st Comment
                            row.cells[14].innerHTML = vatamt; //To get value while saving
                            var ObjectTaxDetails = new Object();
                            ObjectTaxDetails.DrugCode = DrugCode;
                            ObjectTaxDetails.Tax = vatamt;
                            ObjectTaxDetails.Batchno = Batchno;
                            TaxArry.push(ObjectTaxDetails);

                            var TotalExists = TotalAmtArry.findIndex(user => user.DrugCode === DrugCode && user.Batchno === Batchno);
                            if (TotalExists !== -1) TotalAmtArry.splice(TotalExists, 1);

                            //row.cells[9].innerHTML = total; // 1st Comment
                            row.cells[15].innerHTML = total; //To get value while saving
                            var ObjectTotalDetails = new Object();
                            ObjectTotalDetails.DrugCode = DrugCode;
                            ObjectTotalDetails.total = total;
                            ObjectTotalDetails.Batchno = Batchno;
                            TotalAmtArry.push(ObjectTotalDetails);
                            ReturnTotalCalculation();
                        }
                    }
                }
            });
        }
        else {
            var Cost = parseFloat(row.cells[5].innerHTML).toFixed(2);
            var Tax = parseFloat(row.cells[10].innerHTML).toFixed(2);
            var amt = parseFloat(Cost * RetQty).toFixed(2);
            /* var vatamt =  *//* parseFloat((amt * Tax) / 100).toFixed(2)*//*;*/
            var vatamt = 0;
            var total = parseFloat(amt) + parseFloat(vatamt);
            total = total.toFixed(2);

            var AmountExists = AmountArry.findIndex(user => user.DrugCode === DrugCode && user.Batchno === Batchno);
            if (AmountExists !== -1) AmountArry.splice(AmountExists, 1);

            //row.cells[7].innerHTML = amt; // 1st Comment
            row.cells[13].innerHTML = amt; //To get value while saving
            var ObjectAmtDetails = new Object();
            ObjectAmtDetails.DrugCode = DrugCode;
            ObjectAmtDetails.Amount = amt;
            ObjectAmtDetails.Batchno = Batchno;
            AmountArry.push(ObjectAmtDetails);

            var TaxExists = TaxArry.findIndex(user => user.DrugCode === DrugCode && user.Batchno === Batchno);
            if (TaxExists !== -1) TaxArry.splice(TaxExists, 1);

            //row.cells[8].innerHTML = vatamt; // 1st Comment
            row.cells[14].innerHTML = vatamt; //To get value while saving
            var ObjectTaxDetails = new Object();
            ObjectTaxDetails.DrugCode = DrugCode;
            ObjectTaxDetails.Tax = vatamt;
            ObjectTaxDetails.Batchno = Batchno;
            TaxArry.push(ObjectTaxDetails);

            var TotalExists = TotalAmtArry.findIndex(user => user.DrugCode === DrugCode && user.Batchno === Batchno);
            if (TotalExists !== -1) TotalAmtArry.splice(TotalExists, 1);

            //row.cells[9].innerHTML = total; // 1st Comment
            row.cells[15].innerHTML = total; //To get value while saving
            var ObjectTotalDetails = new Object();
            ObjectTotalDetails.DrugCode = DrugCode;
            ObjectTotalDetails.total = total;
            ObjectTotalDetails.Batchno = Batchno;
            TotalAmtArry.push(ObjectTotalDetails);
            ReturnTotalCalculation();
        }


        //}
        //else {
        //    alert("Please Enter value less than Dispense Qty ")
        //    row.cells[11].getElementsByTagName("input")[0].focus();
        //    row.cells[11].getElementsByTagName("input")[0].value = '';
        //}
    }
    else {
        var AmountExists = AmountArry.findIndex(user => user.DrugCode === DrugCodeisExits && user.Batchno === Batchno);
        if (AmountExists !== 'undefined') AmountArry.splice(AmountExists, 1);

        var TaxExists = TaxArry.findIndex(user => user.DrugCode === DrugCodeisExits && user.Batchno === Batchno);
        if (TaxExists !== 'undefined') TaxArry.splice(TaxExists, 1);

        var TotalExists = TotalAmtArry.findIndex(user => user.DrugCode === DrugCodeisExits && user.Batchno === Batchno);
        if (TotalExists !== 'undefined') TotalAmtArry.splice(TotalExists, 1);
    }

}
function ReturnTotalCalculation() {
    var PaymentType = $('#txtCSH_PAYMENTMODE').val();
    var AmountCells = AmountArry; //returns a list with all the elements that have class 'priceCell'
    var Amount = 0;
    //loop over the cells array and add to total price
    if (AmountCells.length > 0) {
        for (var i = 0; i < AmountCells.length; i++) {
            var thisPrice = parseFloat(AmountCells[i].Amount); //get inner text of this cell in number format
            Amount = Amount + thisPrice;
        };
        Amount = Amount.toFixed(2);
        $("#txtRetTotalamt").val(Amount);
    }
    else {
        $("#txtRetTotalamt").val("0");
    }
    var TaxCells = TaxArry; //returns a list with all the elements that have class 'priceCell'
    var Tax = 0;
    //loop over the cells array and add to total price
    if (TaxCells.length > 0) {
        for (var i = 0; i < TaxCells.length; i++) {
            var thisPrice = parseFloat(TaxCells[i].Tax); //get inner text of this cell in number format
            Tax = Tax + thisPrice;
        };
        Tax = Tax.toFixed(2);
        $("#txtRetTotalVat").val(Tax);
    }
    else {
        $("#txtRetTotalVat").val("0");
    }
    var TotalAmountCells = TotalAmtArry; //returns a list with all the elements that have class 'priceCell'
    var TotalAmount = 0;
    if (TotalAmountCells.length > 0) {
        for (var i = 0; i < TotalAmountCells.length; i++) {
            var thisPrice = parseFloat(TotalAmountCells[i].total); //get inner text of this cell in number format
            TotalAmount = TotalAmount + thisPrice;
        };
        TotalAmount = TotalAmount.toFixed(2);
        $("#txtRetGrandTotal").val(TotalAmount);
    }
    else {
        $("#txtRetGrandTotal").val("0");
    }
    var SubTot = $("#txtRetTotalamt").val();
    if (SubTot.length > 0) {
        var NetTotal = parseFloat(SubTot) + parseFloat(Tax);
        if (PaymentType == "Self Payment" || PaymentType == "Cash Payment") {
            NetTotal = Math.round(NetTotal);
        }
        var Roundoff = parseFloat(SubTot) + parseFloat(Tax);
        Roundoff = NetTotal - Roundoff;
        $("#txtRetRoundTotal").val(Roundoff.toFixed(2));
        $("#txtRetRoundGrandtotal").val(NetTotal.toFixed(2));
    }
}
function isNumberKey(evt) {
    var charCode = (evt.which) ? evt.which : event.keyCode
    if (charCode > 32 && (charCode < 48 || charCode > 57) || (charCode == 32))

        return false;

    return true;
}
function SaveSalesReturn() {
    var DrugInfo = new Array();
    var tblDrugSales = document.getElementById("tblReturnBil");
    var rowtblDrugSales = tblDrugSales.rows.length;
    DrugInfo.length = 0;
    for (M = 1; M < rowtblDrugSales; M++) {

        var rowDrug = tblDrugSales.rows[M];
        var ObjectDetails = new Object();
        var RetQtyValue = rowDrug.cells[11].getElementsByTagName("input")[0].value;
        if (RetQtyValue.length > 0 && RetQtyValue != 0) {
            ObjectDetails.DrugCode = parseInt(rowDrug.cells[0].innerHTML);
            ObjectDetails.DrugName = rowDrug.cells[2].innerHTML;
            ObjectDetails.Batch = rowDrug.cells[3].innerHTML;
            ObjectDetails.ExpiryDate = rowDrug.cells[4].innerHTML;
            ObjectDetails.MRP = parseFloat(rowDrug.cells[5].innerHTML);
            ObjectDetails.Qty = parseInt(rowDrug.cells[6].innerHTML);
            //Commented as amount calculated in different column - Habib 21/10/2021
            //ObjectDetails.Amount = parseFloat(rowDrug.cells[7].innerHTML);
            //ObjectDetails.Tax = parseFloat(rowDrug.cells[8].innerHTML);
            //ObjectDetails.NetAmount = parseFloat(rowDrug.cells[9].innerHTML);
            ObjectDetails.Amount = parseFloat(rowDrug.cells[13].innerHTML);
            ObjectDetails.Tax = parseFloat(rowDrug.cells[14].innerHTML);
            ObjectDetails.NetAmount = parseFloat(rowDrug.cells[15].innerHTML);
            ObjectDetails.TaxPrecentage = parseFloat(rowDrug.cells[10].innerHTML);
            ObjectDetails.ReturnQty = parseInt(rowDrug.cells[11].getElementsByTagName("input")[0].value);
            ObjectDetails.Rate = parseFloat(rowDrug.cells[12].innerHTML);
            DrugInfo.push(ObjectDetails);
        }
    }
    var Amount = $("#txtRetTotalamt").val();
    if (Amount == "" || Amount == null || Amount == '')
        Amount = 0;
    else
        Amount = parseFloat(Amount);

    var Tax = $("#txtRetTotalVat").val();
    if (Tax == "" || Tax == null || Tax == '')
        Tax = 0;
    else
        Tax = parseFloat(Tax);

    var TotalAmount = $("#txtRetGrandTotal").val();
    if (TotalAmount == "" || TotalAmount == null || TotalAmount == '')
        TotalAmount = 0;
    else
        TotalAmount = parseFloat(TotalAmount);

    var RoundAmount = $("#txtRetRoundTotal").val();
    if (RoundAmount == "" || RoundAmount == null || RoundAmount == '')
        RoundAmount = 0;
    else
        RoundAmount = parseFloat(RoundAmount);

    var NetAmount = $("#txtRetRoundGrandtotal").val();
    if (NetAmount == "" || NetAmount == null || NetAmount == '')
        NetAmount = 0;
    else
        NetAmount = parseFloat(NetAmount);
    var StoreName = $("#ddlReturnStoreName").val();
    if (StoreName !== "Select") {
        var sendJsonData = {
            BillNo: parseFloat($("#txtReturnBillNo").val()),
            StoreName: $("#ddlReturnStoreName option:selected").text(),
            Amount: Amount,
            Tax: Tax,
            TotalAmount: TotalAmount,
            RoundAmount: RoundAmount,
            DisCount: 0,
            NetAmount: NetAmount,
            returnDrugInfos: DrugInfo
        };
        $.ajax({
            url: "/Pharma/SalesReturn/RetBillSave",
            type: 'post',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                var HIS_Active = response.HIS_Active;
                if (HIS_Active == true) {
                    alert("User will not be able to cancel the Bill.");
                    return false; // Prevent further execution
                }
                var HospitalID = parseInt(response.HospitalValue);

                if (HospitalID == 0) {
                    alert("Your session time out please log out and login ");
                }
                else if (HospitalID > 0) {
                    RetrunBillPrint(response);
                    ReturnCancel();
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    else {
        alert('Please Select Pharmacy To Return!!');
    }

}

function RetrunBillPrint(response) {
    if (response.PrintHeader.length > 0) {
        var html = "";
        for (PCHeader = 0; PCHeader < response.PrintHeader.length; PCHeader++) {
            var PH_RET_BILLNO = response.PrintHeader[PCHeader].PH_RET_BILLNO;
            var PH_RET_BILLDT = response.PrintHeader[PCHeader].PH_RET_BILLDT;
            var PH_RET_PATNAME = response.PrintHeader[PCHeader].PH_RET_PATNAME;
            var PH_RET_PATSEX = response.PrintHeader[PCHeader].PH_RET_PATSEX;
            var PH_RET_PATTYPE = response.PrintHeader[PCHeader].PH_RET_PATTYPE;
            var PH_RET_TOTAMOUNT = response.PrintHeader[PCHeader].PH_RET_TOTAMOUNT;
            var gsT = $('#lblSalesGst').html();
            var PH_RET_TAXAMOUNT = parseFloat(response.PrintHeader[PCHeader].PH_RET_TAXAMOUNT);
            var TotalTaxDived = parseFloat(PH_RET_TAXAMOUNT).toFixed(2) / 2;
            TotalTaxDived = TotalTaxDived.toFixed(2);
            var PH_RET_CASHRECIVEDAMT = response.PrintHeader[PCHeader].PH_RET_CASHRECIVEDAMT;
            var PH_CSH_BILLNO = response.PrintHeader[PCHeader].PH_CSH_BILLNO;
            var PH_CSH_BILLDT = response.PrintHeader[PCHeader].PH_CSH_BILLDT;
            var RET_STORENAME = response.PrintHeader[PCHeader].RET_STORENAME;
            var CSH_STORENAME = response.PrintHeader[PCHeader].CSH_STORENAME;
            var PH_RET_CONCESSION = response.PrintHeader[PCHeader].PH_RET_CONCESSION;
            var RET_GST = response.PrintHeader[PCHeader].RET_GST;

            //Header
            html += "<table style='font-family:sans-serif;font-size: 12px;font-weight: 500;'>";
            html += "<tr><td style='width:196px !important;'>Return Voucher No</td><td>:</td><td style='width:341px !important;'>" + PH_RET_BILLNO + "</td>";
            html += "<td style='width:196px !important;'>Date</td><td>:</td><td style='width:341px !important;'>" + PH_RET_BILLDT + "</td></tr>";
            html += "<tr><td>Patient name</td><td>:</td><td style='width:341px !important;'>" + PH_RET_PATNAME + "</td>";
            html += "<td>Bill No / Bill Date</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_BILLNO + " / " + PH_CSH_BILLDT + "</td></tr>";
            html += "<tr><td>Sex/Age</td><td>:</td><td style='width:341px !important;'>" + PH_RET_PATSEX + "</td>";
            html += "<td>Bill type</td><td>:</td><td style='width:341px !important;'>" + PH_RET_PATTYPE + "</td></tr>";
            html += "<tr><td>Return Outlet</td><td>:</td><td style='width:341px !important;'>" + RET_STORENAME + "</td>";
            html += "<td>Sales Outlet</td><td>:</td><td style='width:341px !important;'>" + CSH_STORENAME + "</td></tr>";
            html += "<tr><td>GST NO</td><td>:</td><td style='width:341px !important;'>" + RET_GST + "</td>";
            html += "<td>ARN NO</td><td>:</td><td style='width:341px !important;'></td></tr></table > ";
            //Deatils
            html += "<table border='1' style='font-family:sans-serif;font-size: 12px;font-weight: 500;border-collapse:collapse;width: 100%;'><tr>";
            html += "<td style='width: 53px !important;'>S.No</td>";
            html += "<td style='width: 109px !important;'>Hsn Code</td>";
            html += "<td style='width: 275px !important;'>Particular</td>";
            html += "<td style='width: 140px !important;'>Batch No</td>";
            html += "<td style='width: 53px !important;'>Expiry Date</td>";
            html += " <td align='right' style='width: 53px !important;'>Qty</td>";
            if (PH_RET_CONCESSION > 0)
                html += " <td align='right' style='width: 53px !important;'>MRP</td>";
            html += "<td align='right' style='width: 53px !important;'>Rate</td>";
            html += "<td align='right' style='width: 63px !important;'>Amount</td>";
            if (gsT == "Registered") {
                html += "<td colspan='3' align='center' style='width: 130px !important;'>Tax<table border='1' style='border-collapse:collapse;width: 100%;'>";
                html += "<tbody><tr><td align='right'>SGST</td><td align='right'>CGST</td><td align='right'>%</td></tr></tbody></table></td>";
            }

            html += "<td align='right' style='width: 63px !important;'>Total</td></tr>";
            var Sno = 0;
            for (PCDetails = 0; PCDetails < response.PrintDeatils.length; PCDetails++) {
                Sno = Sno + 1;
                var PH_ITEM_DRUGNAME_BRAND = response.PrintDeatils[PCDetails].PH_ITEM_DRUGNAME_BRAND;
                var PH_RETDTL_DRUGBATCHNO = response.PrintDeatils[PCDetails].PH_RETDTL_DRUGBATCHNO;
                var PH_RETDTL_DRUGEXPIRYDT = response.PrintDeatils[PCDetails].PH_RETDTL_DRUGEXPIRYDT;
                var PH_RETDTL_DRUG_QTY = response.PrintDeatils[PCDetails].PH_RETDTL_DRUG_QTY;
                var PH_RETDTL_DRUG_AMTEACH = response.PrintDeatils[PCDetails].PH_RETDTL_DRUG_AMTEACH;
                var PH_RETDTL_DRUG_ROWTOTALAMT = response.PrintDeatils[PCDetails].PH_RETDTL_DRUG_ROWTOTALAMT;
                var PHRETDTL_DRUG_TAXVALUE = response.PrintDeatils[PCDetails].PHRETDTL_DRUG_TAXVALUE;
                var PH_RETDTL_DRUG_NETTAMT = response.PrintDeatils[PCDetails].PH_RETDTL_DRUG_NETTAMT;
                var DiscountPrecenatge = response.PrintDeatils[PCDetails].DiscountPrecenatge;

                // var Uom = response.PrintDeatils[PCDetails].Uom;

                if (gsT == "Registered") {
                    var PH_RETDTL_DRUG_TAXPERCENT = response.PrintDeatils[PCDetails].PH_RETDTL_DRUG_TAXPERCENT;
                }
                else {
                    var PH_RETDTL_DRUG_TAXPERCENT = "";
                }

                var PH_ITEM_HSNCODE = response.PrintDeatils[PCDetails].PH_ITEM_HSNCODE;
                var TaxDivied = parseFloat(PHRETDTL_DRUG_TAXVALUE).toFixed(2) / 2;
                TaxDivied = TaxDivied.toFixed(2);
                html += "<tr><td style='width: 53px !important;'>" + Sno + "</td>";
                html += "<td style='width: 109px !important;'>" + PH_ITEM_HSNCODE + "</td>";
                html += "<td style='width: 275px !important;'>" + PH_ITEM_DRUGNAME_BRAND + "</td>";
                html += "<td style='width: 140px !important;'>" + PH_RETDTL_DRUGBATCHNO + "</td>";
                html += "<td style='width: 53px !important;'>" + PH_RETDTL_DRUGEXPIRYDT + "</td>";
                html += "<td align='right' style='width: 53px !important;'>" + PH_RETDTL_DRUG_QTY + "</td>";
                html += "<td align='right' style='width: 53px !important;'>" + PH_RETDTL_DRUG_AMTEACH + "</td>";
                if (PH_RET_CONCESSION > 0)
                    html += "<td align='right' style='width: 53px !important;'>" + DiscountPrecenatge + "</td>";
                if (gsT == "Registered") {
                    html += "<td align='right' style='width: 63px !important;'>" + PH_RETDTL_DRUG_ROWTOTALAMT + "</td>";
                    html += "<td colspan='3'><table border='1' style='border-collapse:collapse;width: 100%;'><tbody><tr><td align='right'>" + TaxDivied + "</td><td align='right'>" + TaxDivied + "</td><td align='right'>" + PH_RETDTL_DRUG_TAXPERCENT + "%</td></tr></tbody></table></td>";
                }
                html += "<td align='right' style='width: 63px !important;'>" + PH_RETDTL_DRUG_NETTAMT + "</td></tr>";
            }
            html += "</table>";
            //Amount Details
            html += "<table style='font-family:sans-serif;font-weight: 500;font-size: 12px;'><tr>";
            if (PH_RET_CONCESSION > 0) {
                html += "<td style='width: 188px !important;font-weight: 700;'>Discount Applied</td><td align='right' style='width: 53px !important;font-weight: 700;'>" + PH_RET_CONCESSION + "</td>";
            }
            html += "<td style='width: 275px !important;'></td><td style='width: 100px !important;'></td>";
            html += "<td style='width: 53px !important;'></td><td style='width: 53px !important;'></td><td style='width: 63px !important;'></td>";
            html += "<td style='width: 53px !important;'></td><td>Total:</td><td align='right' style='width: 53px !important;'>" + PH_RET_TOTAMOUNT + "</td></tr>";
            if (gsT == "Registered") {
                html += "<tr><td colspan='8' style='width: 90px !important;'></td><td style='width: 90px !important;'>SGST:</td><td align='right' style='width: 90px !important;'>" + TotalTaxDived + "</td>";
                html += "<tr><td colspan='8' style='width: 53px !important;'></td><td>CGST:</td><td align='right' style='width: 53px !important;'>" + TotalTaxDived + "</td></tr>";
            }
            html += "<tr style='font-size:16px !important;'><td colspan='8' style='width: 53px !important;'></td><td>Net Total:</td><td align='right' style='width: 53px !important;'>" + PH_RET_CASHRECIVEDAMT + "</td></tr>";
            html += "<tr></tr><tr></tr><tr><td colspan='6'></td><td colspan='3'>PHARMACIST SIGNATURE</td></tr></table>";
        }
        sessionStorage.setItem("PrintDetails", html);
        openReturnRequestedPopup();
    }
}
function openReturnRequestedPopup() {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    var url = rootUrl + '/Pharmacy/Dispense/print';
    window.open(url, '_blank');
    sessionStorage.setItem("PrintDetails", "");
}
function ReturnSelectedReprint(selectedrow) {
    var myrow = selectedrow.rowIndex;
    var BillNo = parseFloat(selectedrow.cells[1].innerHTML);
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    $.ajax({
        url: "/Pharma/SalesReturn/GetSelectedReturnBill",
        type: "GET",
        data: {
            BillNo: BillNo
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            RetrunBillPrint(response);
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;

    $("#ModelReturnReprint").modal('hide');
}
function OpenReturnReprint() {
    GetLastReturn100BillHeader();
    $("#ModelReturnReprint").modal('show');
}
function GetLastReturn100BillHeader() {
    $.ajax({
        url: "/Pharma/SalesReturn/GetRetBillHeaderTop100",
        type: "GET",
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                $("#tblRetBillReprint tbody").empty();
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var PH_RET_BILLNO = response[PCHeader].PH_RET_BILLNO;
                    var PH_CSH_BILLNO = response[PCHeader].PH_CSH_BILLNO;
                    var PH_RET_BILLDT = response[PCHeader].PH_RET_BILLDT;
                    var PH_RET_PATNAME = response[PCHeader].PH_RET_PATNAME;
                    var PH_RET_PATSEX = response[PCHeader].PH_RET_PATSEX;
                    var PH_RET_PATID = response[PCHeader].PH_RET_PATID;
                    var PH_RET_NETTAMOUNT = response[PCHeader].PH_RET_NETTAMOUNT;
                    html += "<tr onclick='ReturnSelectedReprint(this)'><td>" + Sno + "</td>";
                    html += "<td>" + PH_RET_BILLNO + "</td>";
                    html += "<td>" + PH_CSH_BILLNO + "</td>";
                    html += "<td>" + PH_RET_BILLDT + "</td>";
                    html += "<td>" + PH_RET_PATID + "</td>";
                    html += "<td>" + PH_RET_PATNAME + "</td>";
                    html += "<td>" + PH_RET_NETTAMOUNT + "</td>";
                    html += "</tr>";
                }
                $("#tblRetBillReprint tbody").append(html);
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function ReturnCancel() {
    $("#tblReturnBil tbody").empty();
    $("#txtRetCashRecived").val('');
    $("#txtRetCashRecived").val('');
    $("#txtRetCashRecived").val('');
    $("#txtReturnBillNo").val('');
    $("#txtRetTotalamt").val('');
    $("#txtRetTotalVat").val('');
    $("#txtRetGrandTotal").val('');
    $("#txtRetRoundTotal").val('');
    $("#txtPatientId").html('');
    $("#txtpatientName").html('');
    $("#lblPharmacyName").html('');
    $("#txtRetRoundGrandtotal").val('');
    $("#txtBillOrderdate").html('');
    $('#txtBillOrderdate').prop('hidden', true);
    $("#lblBillDate").prop('hidden', true);
}
//#region Habib
function GetRetCashBillHeaderByBillNo() {
    var billSearch = $('#txtDisReprintBillSearch').val();
    if (billSearch != "") {
        $('#txtDisReprintBillSearch').val('');
    }
    if ($("#txtModalReturnBillNo").val().length > 0) {
        var BillNo = parseFloat($("#txtModalReturnBillNo").val());
        $.ajax({
            url: "/Pharma/SalesReturn/GetSelectedReturnBill",
            type: "GET",
            data: {
                BillNo: BillNo
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                BindLast100RetBillHeader(response);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
        return false;
    }
    else {
        GetLastReturn100BillHeader();
    }
}
function GetReturnDtlByBillNoandClinic() {
    var billSearch = $('#txtDisReprintBillSearch').val();
    if (billSearch != "") {
        $('#txtDisReprintBillSearch').val('');
    }
    if ($("#txtModalReturnBillNo").val().length > 0) {
        var BillNo = parseFloat($("#txtModalReturnBillNo").val());
        $.ajax({
            url: "/Pharma/SalesReturn/GetReturnDtlByBillNoandClinic",
            type: "GET",
            data: {
                BillNo: BillNo
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                BindLast100RetBillHeader(response);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
        return false;
    }
    else {
        GetLastReturn100BillHeader();
    }
}
function GetReturnCashBillBySearch() {
    try {
        var Search = $("#txtReturnBillSearch").val();
        $.ajax({
            url: "/Pharma/SalesReturn/GetReturnCashBillBySearch",
            type: "GET",
            data: {
                Search: Search
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                BindLast100RetBillHeader(response);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    } catch (e) {
        console.log(e);
    }
}
function BindLast100RetBillHeader(response) {
    $("#tblRetBillReprint tbody").empty();
    if (response.PrintHeader.length > 0) {
        var html = "";
        var Sno = 0;
        for (PCHeader = 0; PCHeader < response.PrintHeader.length; PCHeader++) {
            Sno = PCHeader + 1;
            var PH_RET_BILLNO = response.PrintHeader[PCHeader].PH_RET_BILLNO;
            var PH_RET_BILLDT = response.PrintHeader[PCHeader].PH_RET_BILLDT;
            var PH_RET_PATID = response.PrintHeader[PCHeader].PH_RET_PATID;
            var PH_RET_PATNAME = response.PrintHeader[PCHeader].PH_RET_PATNAME;
            var PH_RET_PATSEX = response.PrintHeader[PCHeader].PH_RET_PATSEX;
            var PH_RET_TOTAMOUNT = response.PrintHeader[PCHeader].PH_RET_TOTAMOUNT;
            var PH_RET_NETTAMOUNT = response.PrintHeader[PCHeader].PH_RET_NETTAMOUNT;
            var gsT = $('#lblSalesGst').html();
            var PH_RET_TAXAMOUNT = parseFloat(response.PrintHeader[PCHeader].PH_RET_TAXAMOUNT);
            var TotalTaxDived = parseFloat(PH_RET_TAXAMOUNT).toFixed(2) / 2;
            TotalTaxDived = TotalTaxDived.toFixed(2);
            var PH_RET_CASHRECIVEDAMT = response.PrintHeader[PCHeader].PH_RET_CASHRECIVEDAMT;
            var PH_CSH_BILLNO = response.PrintHeader[PCHeader].PH_CSH_BILLNO;
            html += "<tr onclick='ReturnSelectedReprint(this)'><td>" + Sno + "</td>";
            html += "<td>" + PH_RET_BILLNO + "</td>";
            html += "<td>" + PH_CSH_BILLNO + "</td>";
            html += "<td>" + PH_RET_BILLDT + "</td>";
            html += "<td>" + PH_RET_PATID + "</td>";
            html += "<td>" + PH_RET_PATNAME + "</td>";
            html += "<td>" + PH_RET_NETTAMOUNT + "</td>";
            html += "</tr>";
        }
        $("#tblRetBillReprint tbody").append(html);
    }
}
//#endregion
function GotoLogin() {
    try {
        window.location.href = "/Login/Login";
    }
    catch (e) {
    }
}