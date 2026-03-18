

var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
$(document).ready(function () {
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

    $('#txtDueFromDate').val(datetime);
    $('#txtDueTodate').val(datetime);
    $('#txtSaveInvoiceTodate').val(datetime);
    $('#txtClaimTodate').val(datetime);
    $('#tblClinic').hide();
    $("#btnClaimBillDetSave").hide();
    $('#Checkbox').prop('checked', true);
    //GetCompanyDueDateByHospital();
    GetClaimBill();
    ClinicBind();
    // SearchCompany();
    // GetAllGroupBillByDate();

});

$(function () {
    var today = new Date();
    var currentyear = today.getFullYear();
    var onetwentyyearback = currentyear - 120;
    var daterange = onetwentyyearback + ':' + currentyear;
    $("#txtDueFromDate").datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: daterange,
        dateFormat: 'dd/mm/yy',
        endDate: "today",
        maxDate: today,
    });
    $("#txtDueTodate").datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: daterange,
        dateFormat: 'dd/mm/yy',
        endDate: "today",
        maxDate: today,
    });
    $("#txtSaveInvoiceFromDate").datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: daterange,
        dateFormat: 'dd/mm/yy',
        endDate: "today",
        maxDate: today
    });
    $("#txtSaveInvoiceTodate").datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: daterange,
        dateFormat: 'dd/mm/yy',
        endDate: "today",
        maxDate: today
    });
    $("#txtClaimFromDate").datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: daterange,
        dateFormat: 'dd/mm/yy',
        endDate: "today",
        maxDate: today,
    });
    $("#txtClaimTodate").datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: daterange,
        dateFormat: 'dd/mm/yy',
        endDate: "today",
        maxDate: today,
    });
});
function GetCompanyDueDateByHospital(checkedVals) {
    //var ClinicIds = $("#ddlCompnayClinicName").text();
    var checkedVals = jQuery('#ddlCompnayClinicName option:selected').toArray().map(item => item.value);
    if (checkedVals.length > 0) {
        ClinicIds = checkedVals.join(" ");
        $.ajax({
            //url: rootUrl + "/Order/GetOrderTestByTestID/?TestId=" + args + "",
            url: rootUrl + "/api/GroupApi/GetCompanyDueDateByHospital",
            type: 'GET',
            data: {
                ClinicIds: ClinicIds,
            },
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (data) {
                if (data != "")
                    $('#txtDueFromDate').val(data);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    else {
        alert('Please Select Clinic');
    }
}
function GetClaimBill() {
    $.ajax({
        //url: rootUrl + "/Order/GetOrderTestByTestID/?TestId=" + args + "",
        url: rootUrl + "/api/GroupApi/GetClaimBill",
        type: 'GET',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (data) {
            if (data.CliamBill == "Yes") {
                $("#liClaimBillSettlement").show();
            }
            else {
                $("#liClaimBillSettlement").hide();
            }
            if (data.Reverse == "Yes") {
                $("#liCompanyReversClaim").show();
            }
            else {
                $("#liCompanyReversClaim").hide();
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
}
function ClinicBind() {
    try {
        $.ajax({
            type: "GET",
            url: rootUrl + "/api/GroupApi/GetGrouperandBillingClinic",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            async: true,
            success: function (response) {
                $('#ddlCompnayClinicName').html('');
                $('#ddlCompnayClinicName').multiselect('destroy');
                var UserArray = new Array();
                //$('#ddlClientStoreName').multiselect('refresh');
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    var ClinicID = response[PCHeader].ClinicID;
                    var ClinicName = response[PCHeader].ClinicName;
                    $('#ddlCompnayClinicName').append($("<option></option>").val(ClinicID).html(ClinicName));

                    UserArray.push(ClinicID);
                    // $('#ddlClientStoreName').append('<option value="' + HIS_PH_STOREMASTER + '">' + HIS_PH_STORENAME + '</option>').multiselect('rebuild');
                }
                //$('#ddlClientStoreName').multiselect("deselectAll", false).multiselect("refresh");
                $('#ddlCompnayClinicName').multiselect({
                    enableFiltering: true,
                    includeSelectAllOption: true,
                    maxHeight: 400,
                    buttonWidth: '100%',
                    dropUp: false
                });
                $('#ddlCompnayClinicName').multiselect('refresh');
                $('#ddlCompnayClinicName').multiselect('select', UserArray, true);
                var checkedVals = jQuery('#ddlCompnayClinicName option:selected').toArray(ClinicID).map(item => item.value);
                GetCompanyDueDateByHospital(checkedVals);
            }
        })
    }
    catch (e) { console.log(e); }
}
function SearchCompany() {

    $("#txtSearchGroupBill").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: rootUrl + "/api/GroupApi/GetAllGroupMasterBySearch",
                type: "GET",
                data: {
                    Search: request.term,
                    GroupTypeId: 1
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el.GroupName,
                            value: el.GroupId
                        };
                    }));
                }
            });
        },
        focus: function (event, ui) {
            event.preventDefault();
        },
        select: function (event, ui) {
            event.preventDefault();
            $("#txtSearchGroupBill").val(ui.item.label);
            $("#hidDueSearchGroupId").val(ui.item.value);
            BindReuseBatch();
        },
        minLength: 0
    });
    $(".PackType").autocomplete("option", "appendTo", ".eventInsForm");
}
function GetAllGroupBillByDate() {
    try {
        var from = $('#txtDueFromDate').val();
        var To = $('#txtDueTodate').val();
        var BillType = $('#drpBillType').val();
        var Searchtxt = $("#txtSearchGroupBill").val();

        var ResultEntryArray = new Array();
        ResultEntryArray.length = 0;
        //var options = document.getElementById('ddlClinic').selectedOptions;
        //values = Array.from(options).map(({ value }) => value);
        var checkedVals = jQuery('#ddlCompnayClinicName option:selected').toArray().map(item => item.value);
        //var checkedVals = $('.clinicChk:checkbox:checked').map(function () {
        //    return this.value;
        //}).get();
        if (checkedVals.length > 0) {
            ClinicIds = checkedVals.join(" ");
            $.ajax({
                url: rootUrl + "/api/GroupApi/GetAllGroupBillByDate",
                type: "GET",
                data: {
                    Search: Searchtxt,
                    FromDate: from,
                    ToDate: To,
                    BillType: BillType,
                    ClinicIds: ClinicIds
                },
                dataType: "json",
                beforeSend: function () { $("#loading").css("display", "block"); },
                success: function (response) {
                    $("#tblCompanyList tbody").empty();
                    ClearAllInDuePage();

                    var html = "";
                    if (response.length > 0) {
                        for (var i = 0; i < response.length; i++) {
                            html += "<tr>";
                            html += "<td style='display:none;'>" + response[i].GroupId + "</td>"; //0
                            html += "<td >" + response[i].GroupName + "</td>"; //1
                            html += "<td >" + response[i].BillCount + "</td>"; //2
                            html += "<td >" + response[i].BillValue + "</td>"; //3
                            html += "<td><input type='checkbox' class='companycheckbox' style='height:20px; width:20px; cursor:pointer;' onclick='OnCheckedCompany(this);' /></td>"; //4
                            html += "</tr>";
                        }

                        $("#tblCompanyList tbody").append(html);
                    }
                },
                complete: function () { $("#loading").css("display", "none"); }
            });
        }
        else {
            alert('Please Select Clinic');
        }
    }
    catch (e) { console.log(e); }
}
function OnCheckedCompany(Selectedrow) {
    try {
        $('.companycheckbox').not(Selectedrow).prop('checked', false);
        var row = Selectedrow.parentNode.parentNode;
        var GroupId = parseFloat(row.cells[0].innerHTML);
        var IsChecked = row.cells[4].children[0].checked;
        if (IsChecked) {
            $('#hidDueSearchGroupId').val(GroupId);
            GetCompanyDueByDate(GroupId);
            BindReuseBatch();
        }
        else {
            ClearAllInDuePage();
        }
    }
    catch (e) { console.log(e); }
}
function GetCompanyDueByDate(GroupId) {
    var from = $('#txtDueFromDate').val();
    var To = $('#txtDueTodate').val();
    //var GroupId = $('#hidDueSearchGroupId').val();
    var BillType = $('#drpBillType').val();
    var checkedVals = $('.clinicChk:checkbox:checked').map(function () {
        return this.value;
    }).get();
    if (GroupId != "") {
        GroupId = parseFloat(GroupId);
        $.ajax({
            url: rootUrl + "/api/GroupApi/GetCompanyDueBillByDate",
            type: "GET",
            data: {
                FromDate: from,
                ToDate: To,
                GroupId: GroupId,
                BillType: BillType,
                ClinicIds: ClinicIds
            },
            dataType: "json",
            success: function (response) {
                BindCompanyDetails(response);
            }
        });
    }
}

function BindCompanyDetails(response) {
    $("#tblCompanyDueDetails tbody").empty();
    var BillType = $('#drpBillType').val();
    var Sno = 0;
    var html = "";
    var lbltotalAmt = 0;
    var CurrentNetamt = 0;

    if (response.length > 0) {
        var checkedVals = jQuery('#ddlCompnayClinicName option:selected').toArray().map(item => item.value);
        $.ajax({
            url: rootUrl + "/api/GroupApi/GetGrouperClinicType",
            type: "GET",
            data: {
            },
            dataType: "json",
            success: function (data) {
                var Type = data[0].Type;
                if (checkedVals.length > 1 || Type == 'Grouper') {
                    $("#btnCompanyInvoice").prop("hidden", false);
                } else {
                    $("#btnCompanyInvoice").prop("hidden", true);
                }
            }
        });

        for (var i = 0; i < response.length; i++) {
            var OrderID = response[i].OrderID;
            var PatOrderID = response[i].PatOrderID;
            var OrderPatID = response[i].OrderPatID;
            var CreateDt = response[i].CreateDt;
            var Ord_nettotal = response[i].Ord_nettotal;
            var FirstName = response[i].FirstName;
            var SecondName = response[i].SecondName;
            var PatientName = FirstName + " " + SecondName;
            var HIS_TransID = response[i].HIS_TransID;
            var HIS_Active = response[i].HIS_Active;
            var MobileNumber = response[i].MobileNumber;
            if (HIS_Active == false) {
                HIS_TransID = "0";
            }

            if (HIS_TransID === "0" && HIS_Active == false) {
                CurrentNetamt = CurrentNetamt + Ord_nettotal;
                Sno = Sno + 1;
                lbltotalAmt = CurrentNetamt;

                html += "<tr >";
                html += "<td>" + Sno + "</td>";//0
                html += "<td style='display:none;'>" + OrderID + "</td>";//1
                html += "<td>" + PatOrderID + "</td>";//2
                html += "<td>" + CreateDt + "</td>";//3
                html += "<td>" + OrderPatID + "</td>";//4
                html += "<td>" + PatientName + "</td>";//5
                html += "<td >" + Ord_nettotal + "</td>";//6
                html += "<td><input type='checkbox' checked style='height:20px; width:20px; cursor:pointer;' data-amount='" + Ord_nettotal + "' /></td>";//7
                html += "<td style='display:none;'>" + HIS_TransID + "</td>";//8
                html += "<td>" + response[i].ClinicName + "</td>";//9
                html += "<td><input type='image' src='/images/print.png' style='width:32px;' title='print' onclick='DuePrintClick(this);' /></td>";//10
                html += "</tr>";
            }
        }
        $('#divTotalAmt').prop("hidden", false);

    } else {
        $("#btnCompanyInvoice").prop("hidden", true);
    }

    $("#tblCompanyDueDetails tbody").append(html);
    updateTotalAmount();

    $("#tblCompanyDueDetails tbody input[type='checkbox']").change(function () {
        updateTotalAmount();
    });
}

function updateTotalAmount() {
    var totalAmt = 0;
    $("#tblCompanyDueDetails tbody input[type='checkbox']:checked").each(function () {
        totalAmt += parseFloat($(this).data('amount'));
    });
    totalAmt = Math.round(totalAmt * 100) / 100;
    $("#lbltotalAmt").text(totalAmt);
}



//function BindCompanyDetails(response) {
//    $("#tblCompanyDueDetails tbody").empty();
//    var BillType = $('#drpBillType').val();
//    var Sno = 0;
//    var html = "";
//    var lbltotalAmt = 0;

//    if (response.length > 0) {
//        $("#btnCompanyInvoice").prop("hidden", false);
//        var Sno = 0;
//        for (i = 0; i < response.length; i++) {
//            Sno = i + 1;
//            var OrderID = response[i].OrderID;
//            var PatOrderID = response[i].PatOrderID;
//            var OrderPatID = response[i].OrderPatID;
//            var CreateDt = response[i].CreateDt;
//            var Ord_nettotal = response[i].Ord_nettotal;
//            lbltotalAmt = lbltotalAmt + Ord_nettotal;
//            var FirstName = response[i].FirstName;
//            var SecondName = response[i].SecondName;
//            var PatientName = FirstName + " " + SecondName;
//            var HIS_TransID = response[i].HIS_TransID;
//            var HIS_Active = response[i].HIS_Active;
//            var MobileNumber = response[i].MobileNumber; // suren
//            if (HIS_Active == false) {
//                HIS_TransID = "0";
//            }

//            if (HIS_TransID === "0" && HIS_Active == false) {
//                html += "<tr class='head1'>";
//                //else
//                //    html += "<tr  style='color:Blue;' class='head1' >";
//                html += "<td>" + Sno + "</td>";//0
//                html += "<td style='display:none;'>" + OrderID + "</td>";//1
//                html += "<td>" + PatOrderID + "</td>";//2
//                html += "<td>" + CreateDt + "</td>";//3
//                html += "<td>" + OrderPatID + "</td>";//4
//                html += "<td>" + PatientName + "</td>";//5
//                html += "<td style='text-align:right;'>" + Ord_nettotal + "</td>";//6
//                //if (HIS_TransID === "0" && HIS_Active == false) {
//                html += "<td><input type='checkbox' checked  style='height:20px' /></td>";//7
//                //}
//                //else {
//                //    html += "<td><input type='checkbox' checked disabled  style='height:20px' /></td>";//7
//                //}

//                html += "<td style='display:none;'>" + HIS_TransID + "</td>";//8
//                html += "<td>" + response[i].ClinicName + "</td>";//8
//                html += "<td><input type='image' src='/images/print.png' style='height:40px' onclick='DuePrintClick(this)';  /></td>";//9
//                html += "</tr>";
//            }
//        }
//        $('#divTotalAmt').prop("hidden", false);
//    }
//    else {
//        $("#btnCompanyInvoice").prop("hidden", true);
//    }
//    $("#tblCompanyDueDetails tbody").append(html);
//    lbltotalAmt = Math.round(lbltotalAmt * 100) / 100;
//    $("#lbltotalAmt").text(lbltotalAmt);
//}
function DuePrintClick(SelectedRow) {
    var row = SelectedRow.parentNode.parentNode;
    var BillNo = row.cells[1].innerHTML;
    var BillType = $("#drpBillType").val();
    if (BillNo != "") {
        BillNo = parseFloat(BillNo); // suren 
        if (BillType == "OP") {
            $.ajax({
                url: "/Order/GetOrderReprint?OrderID=" + BillNo,
                type: 'GET',
                contentType: "application/json",
                dataType: "json",
                beforeSend: function () { $("#loading").css("display", "block"); },
                success: function (data) {
                    if (data != null && data != '') {
                        sessionStorage.setItem("PrintDetails", data);
                        openRequestedOrderPrintPopup();
                    }
                },
                complete: function () { $("#loading").css("display", "none"); }
            });

        }
        else if (BillType == "IP") {
            //$.ajax({
            //    url: rootUrl + "/api/GroupApi/GetIPPrintDetailsByInvoiceBill?FinalBillNo=" + BillNo,
            //    type: "GET",
            //    dataType: "json",
            //    beforeSend: function () { $("#loading").css("display", "block"); },
            //    success: function (response) {
            //        sessionStorage.setItem("PrintDetails", response);
            //        openRequestedOrderPrintPopup();
            //    },
            //    complete: function () { $("#loading").css("display", "none"); }
            //});
            $.ajax({
                //url: rootUrl + "/api/IPFinalBillApi/GetFinalBillRePrint?FinalBillNo=" + FinalBillNo,

                url: rootUrl + "/api/IPFinalBillApi/GetIPFinalBillPrint?FinalBillNo=" + BillNo,

                type: 'GET',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                beforeSend: function () { $("#loading").css("display", "block"); },
                success: function (data) {
                    sessionStorage.setItem("PrintDetails", data);
                    openRequestedOrderPrintPopup();
                },
                complete: function () { $("#loading").css("display", "none"); }
            });
        }
        else if (BillType == "Pharmacy") {
            $.ajax({
                url: "/Pharma/Dispense/GetBillReprint",
                type: "GET",
                data: {
                    BillNo: BillNo
                },
                dataType: "json",
                beforeSend: function () { $("#loading").css("display", "block"); },
                success: function (response) {
                    PharmacyBillPrint(response);
                },
                complete: function () { $("#loading").css("display", "none"); }
            });
        }
        else if (BillType == "Corporate") {
            $.ajax({
                url: "/api/OrderApi/GetCorpOrderPrint?OrderID=" + BillNo,
                type: 'GET',
                contentType: "application/json",
                dataType: "json",
                beforeSend: function () { $("#loading").css("display", "block"); },
                success: function (data) {
                    if (data != null && data != '') {
                        sessionStorage.setItem("PrintDetails", data);
                        openRequestedOrderPrintPopup1();
                    }
                },
                complete: function () { $("#loading").css("display", "none"); }
            });
        }
    }
}
function PharmacyBillPrint(response) {
    if (response.PrintHeader.length > 0) {
        var html = "";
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
            var PH_CSH_CASHRECIVEDAMT = response.PrintHeader[PCHeader].PH_CSH_CASHRECIVEDAMT.toFixed(2);
            var PH_CSH_NETTAMOUNT = response.PrintHeader[PCHeader].PH_CSH_NETTAMOUNT.toFixed(2);
            var PH_CSH_ROUNDOFF = response.PrintHeader[PCHeader].PH_CSH_ROUNDOFF.toFixed(2);
            //var Warehouse = document.getElementById("ddlStoreName").options[document.getElementById('ddlStoreName').selectedIndex].text;
            var Warehouse = response.PrintHeader[PCHeader].StoreName;
            var PH_CSH_PATTYPE = response.PrintHeader[PCHeader].PH_CSH_PATTYPE;
            var PH_CSH_PENDINGTOPAY = response.PrintHeader[PCHeader].PH_CSH_PENDINGTOPAY;
            var PatinetAge = response.PrintHeader[PCHeader].PatinetAge;
            var PH_CSH_PHONE = response.PrintHeader[PCHeader].PH_CSH_PHONE;
            var PH_CSH_PATID = response.PrintHeader[PCHeader].PH_CSH_PATID;
            var BillDt = response.PrintHeader[PCHeader].BillDt;
            var IsIntent = response.PrintHeader[PCHeader].IsIntent;
            var UserName = response.PrintHeader[PCHeader].UserName;
            var PH_CSH_Company = response.PrintHeader[PCHeader].PH_CSH_Company;
            var PH_CSH_Department = response.PrintHeader[PCHeader].PH_CSH_Department;
            var PH_CSH_StaffCode = response.PrintHeader[PCHeader].PH_CSH_StaffCode;
            var PH_CSH_CONCESSION = parseFloat(response.PrintHeader[PCHeader].PH_CSH_CONCESSION);
            var CashAmt = parseFloat(response.PrintHeader[PCHeader].CashAmt);
            var CreditCardAmt = parseFloat(response.PrintHeader[PCHeader].CreditCardAmt);
            var DebitCardAmt = parseFloat(response.PrintHeader[PCHeader].DebitCardAmt);
            var ThroughBankAmt = parseFloat(response.PrintHeader[PCHeader].ThroughBankAmt);
            var ChequeAmt = parseFloat(response.PrintHeader[PCHeader].ChequeAmt);
            var PatientType = $("#lblPatType").text();
            var IsInsuranceBill = response.PrintHeader[PCHeader].IsInsuranceBill;
            var InsuranceId = parseFloat(response.PrintHeader[PCHeader].InsuranceId);
            var InsuranceName = response.PrintHeader[PCHeader].InsuranceName;
            var PH_REF_DOCTOR = response.PrintHeader[PCHeader].PH_REF_DOCTOR;
            var NoOfDrug = 15;
            if (response.ClientDetails.length > 0) {
                //Client Deatils
                NoOfDrug = parseInt(response.ClientDetails[0].NoOfDrug);
                var ClientName = response.ClientDetails[PCHeader].ClientName;
                var Address1 = response.ClientDetails[PCHeader].Address1;
                var Address2 = response.ClientDetails[PCHeader].Address2;
                var Email = response.ClientDetails[PCHeader].Email;
                var PhoneNumber = response.ClientDetails[PCHeader].PhoneNumber;
                var GstNo = response.ClientDetails[PCHeader].Gst;
                var ARNNo = response.ClientDetails[PCHeader].ARNNo;
                var CityName = response.ClientDetails[PCHeader].CityName;
                var StateName = response.ClientDetails[PCHeader].StateName;
                var CountryName = response.ClientDetails[PCHeader].CountryName;
                var BillHeader = response.ClientDetails[PCHeader].BillHeader;
                var DLNOs = response.ClientDetails[PCHeader].DLNo;

                //var gstTypes = $('#lblGst').html();
                html += "<hr>";
                html += "<div style='text-align:center;'>" + ClientName + "</div>";
                html += "<div style='text-align:center;'>" + Address1 + "</div>";
                html += "<div style='text-align:center;'>" + Address2 + "</div>";
                html += "<div style='text-align: center;'>Phone: " + PhoneNumber + "  </div>";
                if (ARNNo != "" && ARNNo != null) {
                    html += "<div style='text-align:center;'>D.L No: " + ARNNo + "</div>";

                }
                if (DLNOs != "" && DLNOs != null) {
                    html += "<div style='text-align:center;'>D.L No:2" + DLNOs + "</div>";
                    /* html += "<div style='text-align:right;margin-top:-28px;'>D.L No2: " + DLNOs + "</div>";*/
                }
                html += "<hr>";
            }
            if (BillHeader == false) {
                html = "";
                html = "";
            }
            //Header
            if (IsIntent == true) {
                html += "<table style='font-family:sans-serif;font-size: 12px;font-weight: 500;'>";
                html += "<tr><td style='width:196px !important;'>Invoice number</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_BILLNO + "</td>";
                html += "<td style='width:196px !important;'>Date</td><td>:</td><td style='width:341px !important;'>" + BillDt + "</td></tr>";
                html += "<tr><td>Name</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATNAME + "</td>";
                html += "<td>Outlet</td><td>:</td><td style='width:341px !important;'>" + Warehouse + "</td></tr>";

                html += "</table>";
            }
            else {
                html += "<table style='font-family:sans-serif;font-size: 12px;font-weight: 500;'>";
                html += "<tr><td style='width:196px !important;'>Invoice number</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_BILLNO + "</td>";
                html += "<td style='width:196px !important;'>Date</td><td>:</td><td style='width:341px !important;'>" + BillDt + "</td></tr>";
                html += "<tr><td>Patient ID</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATID + "</td>";
                html += "<td>Patient Name:</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATNAME + "</td></tr>";
                html += "<tr><td>Sex/Age:</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATSEX + " / " + PatinetAge + "</td>";
                html += "<td>Patient Type</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATTYPE + "</td></tr>";
                html += "<tr><td>Relation</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_Relation + "</td><td>Outlet</td><td>:</td><td style='width:341px !important;'>" + Warehouse + "</td></tr>";

                if (PH_CSH_Company != "") {
                    html += "<tr><td>Staff Id</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_StaffCode + "</td>";
                    html += "<td>Department</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_Department + "</td></tr>";
                    html += "<tr><td>Company Name</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_Company + "</td>";
                    html += "<td>Bill Type</td><td>:</td><td style='width:341px !important;'>Credit Bill</td></tr>";
                }
                else if (IsInsuranceBill && InsuranceId > 0) {
                    html += "<tr><td>Insurance Name</td><td>:</td><td style='width:341px !important;'>" + InsuranceName + "</td>";
                    html += "<td>Bill Type</td><td>:</td><td style='width:341px !important;'>Credit Bill</td></tr>";
                }

                //if (gstTypes == "Registered")
                if (GstNo != null) {
                    html += "<tr><td>Doctor Name</td><td>:</td><td style='width:341px !important;'>" + PH_REF_DOCTOR + "</td>";
                    html += "<td>Gst No:</td><td>:</td><td style='width:341px !important;'>" + GstNo + "</td></tr>";
                }
                else {
                    html += "<tr><td>Doctor Name</td><td>:</td><td style='width:341px !important;'>" + PH_REF_DOCTOR + "</td></tr>";
                }
                html += "</table>";
            }

            //Deatils
            html += "<table border='1' style='font-family:sans-serif;font-size: 12px;font-weight: 500;border-collapse:collapse;width: 100%;'><tr>";
            html += "<td style='width: 53px !important;'>S.No</td>";
            html += "<td style='width: 109px !important;'>Hsn Code</td>";
            html += "<td style='width: 275px !important;'>Particular</td>";
            html += "<td style='width: 140px !important;'>Batch No</td>";
            html += "<td style='width: 53px !important;'>ExpiryDt</td>";
            html += " <td align='right' style='width: 53px !important;'>Qty</td>";
            html += " <td align='right' style='width: 53px !important;'>Rate</td>";

            if (PH_CSH_CONCESSION > 0) {
                html += "<td align='right' style='width: 83px !important;'>DiscRate</td>";
            }
            //html += "<td align='right' style='width: 63px !important;'>Amount</td>";

            //if (gstTypes == "Registered")
            if (GstNo != null) {
                html += "<td align='right' style='width: 63px !important;'>Amount</td>";
                html += "<td align='right' style='width: 73px !important;'>GST</td>";
                html += "<td align='right'>SGST</td><td align='right'>CGST</td>";
            }

            html += "<td align='right' style='width: 63px !important;'>Total</td></tr>";
            var Sno = 0;
            if (response.PrintDeatils.length > 0) {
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
                    var DiscountPrecenatge = response.PrintDeatils[PCDetails].DiscountPrecenatge;
                    //if (gstTypes == "Registered")
                    if (GstNo != null) {
                        var PH_CSHDTL_DRUG_TAXPERCENT = response.PrintDeatils[PCDetails].PH_CSHDTL_DRUG_TAXPERCENT;
                    }
                    else {
                        var PH_CSHDTL_DRUG_TAXPERCENT = "";
                    }

                    var PH_ITEM_HSNCODE = response.PrintDeatils[PCDetails].PH_ITEM_HSNCODE;
                    var TaxDivied = parseFloat(PHCSHDTL_DRUG_TAXVALUE).toFixed(2) / 2;
                    TaxDivied = TaxDivied.toFixed(2);
                    if (PCDetails % NoOfDrug == 0 && PCDetails != 0) {
                        html += "</table>";
                        html += "<div style='page-break-after: always;'></div>";

                        //Header
                        html += "<table style='font-family:sans-serif;font-size: 12px;font-weight: 500;'>";
                        html += "<tr><td style='width:196px !important;'>Invoice number</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_BILLNO + "</td>";
                        html += "<td style='width:196px !important;'>Date</td><td>:</td><td style='width:341px !important;'>" + BillDt + "</td></tr>";
                        html += "<tr><td>Patient ID</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATID + "</td>";
                        html += "<td>Patient Name:</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATNAME + "</td></tr>";
                        html += "<tr><td>Sex/Age:</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATSEX + " / " + PatinetAge + "</td>";
                        html += "<td>Patient Type</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATTYPE + "</td></tr>";
                        html += "<tr><td>Relation:</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_Relation + "</td><td>Outlet</td><td>:</td><td style='width:341px !important;'>" + Warehouse + "</td></tr>";
                        html += "<tr><td>Staff Id</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_StaffCode + "</td>";
                        html += "<td>Department</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_Department + "</td></tr>";
                        html += "</table>";
                        //Deatils
                        html += "<table border='1' style='font-family:sans-serif;font-size: 12px;font-weight: 500;border-collapse:collapse;width: 100%;'><tr>";
                        html += "<td style='width: 53px !important;'>S.No</td>";
                        html += "<td style='width: 109px !important;'>Hsn Code</td>";
                        html += "<td style='width: 275px !important;'>Particular</td>";
                        html += "<td style='width: 140px !important;'>Batch No</td>";
                        html += "<td style='width: 53px !important;'>ExpiryDt</td>";
                        html += " <td align='right' style='width: 53px !important;'>Qty</td>";
                        html += " <td align='right' style='width: 53px !important;'>Rate</td>";

                        if (PH_CSH_CONCESSION > 0) {
                            html += "<td align='right' style='width: 83px !important;'>DiscRate</td>";
                        }
                        //html += "<td align='right' style='width: 63px !important;'>Amount</td>";

                        //if (gstTypes == "Registered")
                        if (GstNo != null) {
                            html += "<td align='right' style='width: 63px !important;'>Amount</td>";
                            html += "<td align='right' style='width: 63px !important;'>GST</td>";
                            html += "<td align='right'>SGST</td><td align='right'>CGST</td>";
                        }
                        //else if (gstTypes == "UnRegistered") {
                        //    html += "<td align='right' style='width: 53px !important;'>Rate</td>";
                        //}
                        html += "<td align='right' style='width: 63px !important;'>Total</td></tr>";
                    }
                    html += "<tr><td style='width: 53px !important;'>" + Sno + "</td>";
                    html += "<td style='width: 109px !important;'>" + PH_ITEM_HSNCODE + "</td>";
                    html += "<td style='width: 275px !important;'>" + PH_CUR_DRUGBRANDNAME + "</td>";
                    html += "<td style='width: 140px !important;'>" + PH_CSHDTL_DRUGBATCHNO + "</td>";
                    html += "<td style='width: 53px !important;'>" + PH_CSHDTL_DRUGEXPIRYDT + "</td>";
                    html += "<td align='right' style='width: 53px !important;'>" + PH_CSHDTL_DRUG_QTY + "</td>";
                    html += "<td align='right' style='width: 53px !important;'>" + PH_CSHDTL_DRUG_AMTEACH.toFixed(2) + "</td>";
                    if (PH_CSH_CONCESSION > 0) {
                        html += "<td align='right' style='width: 53px !important;'>" + DiscountPrecenatge + "</td>";
                        //html += "<td align='right' style='width: 63px !important;'>" + PH_CSHDTL_DRUG_ROWTOTALAMT.toFixed(2) + "</td>";
                    }

                   //if (gstTypes == "Registered")
                   if (GstNo != null) {
                        html += "<td align='right' style='width: 63px !important;'>" + PH_CSHDTL_DRUG_ROWTOTALAMT.toFixed(2) + "</td>";
                        html += "<td align='right' style='width: 63px !important;'>" + PH_CSHDTL_DRUG_TAXPERCENT + " %</td>";
                        html += "<td align='right' style='width: 63px !important;'>" + TaxDivied + "</td>";
                        html += "<td align='right' style='width: 63px !important;'>" + TaxDivied + "</td>";
                    }

                    html += "<td align='right' style='width: 63px !important;'>" + PH_CSHDTL_DRUG_NETTAMT.toFixed(2) + "</td>";

                    html += "</tr>";
                }
                html += "<tr><td colspan='12' style='height:8px;'></td></tr>";
                //if (gstTypes == "Registered")
                if (GstNo != null) {
                    if (PH_CSH_CONCESSION > 0) {
                        html += "<tr style='font-size: 13px;font-weight: 700;'><td colspan='8'>Total</td><td align='right' style='width: 63px !important;'>" + PH_CSH_TOTAMOUNT.toFixed(2) + "</td>";
                    }
                    else {
                        html += "<tr style='font-size: 13px;font-weight: 700;'><td colspan='7'>Total</td><td align='right' style='width: 63px !important;'>" + PH_CSH_TOTAMOUNT.toFixed(2) + "</td>";
                    }
                }
                else {
                    html += "<tr style='font-size: 13px;font-weight: 700;'><td colspan='7'>Total</td>";
                    //<td align='right' style='width: 63px !important;'>" + PH_CSH_TOTAMOUNT.toFixed(2) + "</td>
                }
                //if (gstTypes == "Registered")
                 if (GstNo != null) {
                    html += "<td align='right' style='width: 63px !important;'></td>";
                    html += "<td align='right' style='width: 63px !important;'>" + TotalTaxDived + "</td>";
                    html += "<td align='right' style='width: 63px !important;'>" + TotalTaxDived + "</td>";
                }
                html += "<td align='right' style='width: 63px !important;'>" + PH_CSH_NETTAMOUNT + "</td>";
                html += "</tr>";
            }
            html += "</table>";
            //Amount Details
            html += "<table style='font-family:sans-serif;font-size: 12px;margin-top:-36px;'>";
            if (PH_CSH_Company != "") {
                // html += "<tr><td>Payment Type : </td><td style='width: 350px !important;'>" + PH_CSH_Company + "</td></tr>";
                html += "<tr><td>Payment Type :" + PH_CSH_Company + "</td></tr>";

            }
            else if (IsInsuranceBill && InsuranceId > 0) {
                // html += "<tr><td>Payment Type : </td><td style='width: 350px !important;'>" + InsuranceName + "</td></tr>";
                html += "<tr><td>Payment Type :" + InsuranceName + "</td></tr>";
            }
            else {
                html += "<tr>";
                if (CashAmt > 0)
                    // html += "<td style='width: 40px !important;'>Cash:</td><td style='width: 50px !important;'>" + CashAmt + "</td>";

                    html += "<td style='width: 40px !important;'>Cash:" + CashAmt + "</td>";

                else
                    html += "<td style='width: 40px !important;'></td><td style='width: 50px !important;'></td>";
                if (CreditCardAmt > 0)
                    //html += "<td style='width: 110px !important;'>Credit Card:</td><td style='width: 50px !important;'>" + CreditCardAmt + "</td>";
                    html += "<td style='width: 40px !important;'>Credit Card:" + CreditCardAmt + "</td>";
                else
                    html += "<td style='width: 110px !important;'></td><td style='width: 50px !important;'></td>";
                if (DebitCardAmt > 0)
                    //html += "<td style='width: 110px !important;'>Debit Card:</td><td style='width: 50px !important;'>" + DebitCardAmt + "</td>";
                    html += "<td style='width: 40px !important;'>Debit Card:" + DebitCardAmt + "</td>";
                else
                    html += "<td style='width: 110px !important;'></td><td style='width: 50px !important;'></td>";
                if (ThroughBankAmt > 0)
                    //html += "<td style='width: 40px !important;'>Bank:</td><td style='width: 50px !important;'>" + ThroughBankAmt + "</td>";
                    html += "<td style='width: 40px !important;'>Bank/UPI:" + ThroughBankAmt + "</td>";
                else
                    html += "<td style='width: 40px !important;'></td><td style='width: 50px !important;'></td>";
                if (ChequeAmt > 0)
                    // html += "<td style='width: 50px !important;'>Cheque:</td><td style='width: 50px !important;'>" + ChequeAmt + "</td>";
                    html += "<td style='width: 40px !important;'>Cheque/Other Cards:" + ChequeAmt + "</td>";

                else
                    html += "<td style='width: 50px !important;'></td><td style='width: 50px !important;'></td>";

                html += "</tr>";
            }

            if (PH_CSH_ROUNDOFF != 0) {
                html += "<tr>";
                html += "<td colspan='10'></td><td>Round off:</td><td align='right' style='width: 53px !important;'>" + PH_CSH_ROUNDOFF + "</td>";
                html += "</tr>";
            }
            html += "<tr style='font-size:16px !important;'><td colspan='11' style='width: 79%;' ></td><td style='width: 188px !important;'>Net Total:</td><td align='right' style='width: 53px !important;'>" + PH_CSH_NETTAMOUNT + "</td></tr>";
            //if (PH_CSH_Company == "" && PatientType != "IP")
            if (PH_CSH_Company == "" && PH_CSH_PATTYPE != "IP") {
                html += "<tr>";
                if (PH_CSH_CONCESSION > 0) {
                    //html += "<td style='width: 188px !important;font-weight: 700;'>Discount Applied</td><td align='right' style='width: 53px !important;font-weight: 700;text-align:left;'>" + PH_CSH_CONCESSION + "</td>";
                    html += "<tr><td style='width: 188px !important;font-weight: 700;'>Discount Applied:" + PH_CSH_CONCESSION + "</td></tr>";
                    html += "<td colspan='10'></td><td style='width: 188px !important;'>Paid:</td><td align='right' style='width: 53px !important;'>" + PH_CSH_CASHRECIVEDAMT + "</td></tr>";
                }
                else {
                    html += "<td colspan='10'></td><td style='width: 188px !important;'>Paid:</td><td align='right' style='width: 53px !important;'>" + PH_CSH_CASHRECIVEDAMT + "</td></tr>";
                }
                if (PH_CSH_PENDINGTOPAY != "" && PH_CSH_PENDINGTOPAY != 0) {
                    html += "<tr><td colspan='10'></td><td style='width: 188px !important;'>Due:</td><td align='right' style='width: 53px !important;'>" + PH_CSH_PENDINGTOPAY.toFixed(2) + "</td></tr>";
                }
            }
            else {
                if (PH_CSH_PENDINGTOPAY != "" && PH_CSH_PENDINGTOPAY != 0) {
                    html += "<tr><td colspan='11'></td><td style='width: 201px !important;'>Due:</td><td align='right' style='width: 53px !important;'>" + PH_CSH_PENDINGTOPAY.toFixed(2) + "</td></tr>";
                }
                if (PH_CSH_Company != "" || (IsInsuranceBill && InsuranceId > 0)) {
                    if (PH_CSH_CONCESSION > 0) {
                        // html += "<tr><td style='width: 188px !important;font-weight: 700;'>Discount Applied:</td><td  align='right' style='width: 53px !important;font-weight: 700;text-align:left;'>" + PH_CSH_CONCESSION + "</td>";
                        html += "<tr><td style='width: 188px !important;font-weight: 700;'>Discount Applied:" + PH_CSH_CONCESSION + "</td></tr>";
                        html += "<td colspan='10'></td><td style='width: 188px !important;'></td><td align='right' style='width: 53px !important;'></td></tr>";
                    }
                }
                else {
                    if (PH_CSH_CONCESSION > 0) {
                        // html += "<tr><td style='width: 188px !important;font-weight: 700;'>Discount Applied:</td><td  align='right' style='width: 53px !important;font-weight: 700;text-align:left;'>" + PH_CSH_CONCESSION + "</td>";
                        html += "<tr><td style='width: 188px !important;font-weight: 700;'>Discount Applied:" + PH_CSH_CONCESSION + "</td></tr>";
                        html += "<td colspan='10'></td><td style='width: 188px !important;'>Paid:</td><td align='right' style='width: 53px !important;'>" + PH_CSH_CASHRECIVEDAMT + "</td></tr>";
                    }
                    else {
                        html += "<tr><td colspan='10'></td><td style='width: 188px !important;'>Paid:</td><td align='right' style='width: 53px !important;'>" + PH_CSH_CASHRECIVEDAMT + "</td></tr>";
                    }
                }

            }

            html += "<tr><td style='width:47%;'>Prepared by :" + UserName + "</td><tr>";
            // html += "<tr><td style='width:6%;'>Prepared by :</td><td >" + UserName + "</td></tr>";

            //if (PH_CSH_Company != "") {
            //    html += "<tr></tr><br/><br/><tr><td style='font-family:sans-serif;font-size: 13px;font-weight: 600;' colspan='3'>Payment Type:" + PH_CSH_Company + "</td></tr><tr><td colspan='3'></td><td colspan='3'>PHARMACIST SIGNATURE</td></tr></table>";
            //}
            //else if (IsInsuranceBill && InsuranceId > 0) {
            //    html += "<tr></tr><br/><br/><tr><td style='font-family:sans-serif;font-size: 13px;font-weight: 600;' colspan='3'>Payment Type:" + InsuranceName + "</td></tr><tr><td colspan='3'></td><td colspan='3'>PHARMACIST SIGNATURE</td></tr></table>";
            //}
            //else {
            //    html += "<tr></tr><br/><br/><tr><td style='font-family:sans-serif;font-size: 13px;font-weight: 600;' colspan='3' >Payment Type:Cash</td></tr><tr><td colspan='3'></td><td colspan='3'>PHARMACIST SIGNATURE</td></tr>";
            //}
            html += "<tr></tr><br/><br/>";
            
            if (response.ReturnDetails &&
                (Array.isArray(response.ReturnDetails) ? response.ReturnDetails.length > 0 : Object.keys(response.ReturnDetails).length > 0)) {
                let Sno = 0;
                html += "<tr><td style='width:47% !important;font-weight: 700;'>Cancelled</td></tr>";
                html += "<table border='1' style='font-family:sans-serif;font-size: 12px;font-weight: 500;border-collapse:collapse;width: 100%;'>";
                html += "<tr>";
                html += "<td style='width: 53px !important;'>S.No</td>";
                html += "<td style='width: 275px !important;'>Particular</td>";
                html += "<td style='width: 140px !important;'>Batch No</td>";
                html += "<td style='width: 53px !important;'>ExpiryDt</td>";
                html += "<td align='right' style='width: 53px !important;'>Qty</td>";
                html += "<td align='right' style='width: 53px !important;'>Discount Rate</td>";
                html += "<td align='right' style='width: 53px !important;'>Amount</td>";
                html += "</tr>";
                for (PCDetails = 0; PCDetails < response.ReturnDetails.length; PCDetails++) {
                    Sno += 1;

                    var PH_ITEM_DRUGNAME_BRAND = response.ReturnDetails[PCDetails].PH_ITEM_DRUGNAME_BRAND;
                    var PH_RETDTL_DRUGBATCHNO = response.ReturnDetails[PCDetails].PH_RETDTL_DRUGBATCHNO;
                    var PH_RETDTL_DRUGEXPIRYDT = response.ReturnDetails[PCDetails].PH_RETDTL_DRUGEXPIRYDT;
                    var PH_RETDTL_DRUG_QTY = response.ReturnDetails[PCDetails].PH_RETDTL_DRUG_QTY;
                    var PH_RETDTL_DRUG_AMTEACH = response.ReturnDetails[PCDetails].PH_RETDTL_DRUG_AMTEACH;
                    var PH_CSHDTL_DRUG_ROWTOTALAMT = response.ReturnDetails[PCDetails].PH_RETDTL_DRUG_ROWTOTALAMT;
                    var PH_RETDTL_DRUG_NETTAMT = response.ReturnDetails[PCDetails].PH_RETDTL_DRUG_NETTAMT;

                    html += "<tr><td style='width: 53px !important;'>" + Sno + "</td>";
                    html += "<td style='width: 275px !important;'>" + PH_ITEM_DRUGNAME_BRAND + "</td>";
                    html += "<td style='width: 140px !important;'>" + PH_RETDTL_DRUGBATCHNO + "</td>";
                    html += "<td style='width: 53px !important;'>" + PH_RETDTL_DRUGEXPIRYDT + "</td>";
                    html += "<td align='right' style='width: 53px !important;'>" + PH_RETDTL_DRUG_QTY + "</td>";
                    html += "<td align='right' style='width: 53px !important;'>" + PH_RETDTL_DRUG_AMTEACH.toFixed(2) + "</td>";
                    html += "<td align='right' style='width: 53px !important;'>" + PH_CSHDTL_DRUG_ROWTOTALAMT.toFixed(2) + "</td>";
                    html += "</tr>";


                }
                html += "</table>";

            }
          
            //html += "<tr><td colspan='9'></td><td colspan='3'>PHARMACIST SIGNATURE</td></tr></table>";
            html += "<tr></tr><br/><br/>";
            html += "<table>";
            html += "<tr><td colspan='8'></td><td colspan='4' style='width: 1233px;font-size:12px; text-align: right;'>PHARMACIST SIGNATURE</td></tr>";
            html += "</table>";

            // html += "<tr><td colspan='3'></td><td colspan='3'>PHARMACIST SIGNATURE</td></tr></table>";
            // html += "</table>";

        }
        sessionStorage.setItem("PrintDetails", html);
        openRequestedOrderPrintPopup1();
    }
}

function openRequestedOrderPrintPopup1() {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    var url = rootUrl + '/Home/Print';
    //var url = '@Url.Action("Print", "Home")';
    window.open(url, '_blank');
    sessionStorage.setItem("PrintDetails", "");
}



function openRequestedOrderPrintPopup() {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    //var url = rootUrl + '/Home/Print';
    var url = rootUrl + '/Dispense/Print';
    //var url = '@Url.Action("Print", "Home")';
    window.open(url, '_blank');
    sessionStorage.setItem("PrintDetails", "");
}



function SelectAllrows(SelectedRow) {
    var checkAll = SelectedRow.checked;
    if (checkAll) {
        $('#tblCompanyDueDetails tbody tr td input[type="checkbox"]').each(function () {
            $(this).prop('checked', true);
        });
        updateTotalAmount();
    } else {
        $('#tblCompanyDueDetails tbody tr td input[type="checkbox"]').each(function () {
            $(this).prop('checked', false);
        });
        updateTotalAmount();
    }
}

//function SelectAllrows(SelectedRow) {
//    var checkAll = SelectedRow.checked;
//    if (checkAll) {
//        $('#tblCompanyDueDetails tbody tr td input[type="checkbox"]').each(function () {
//            $(this).prop('checked', true);
//        });
//    } else {
//        $('#tblCompanyDueDetails tbody tr td input[type="checkbox"]').each(function () {
//            $(this).prop('checked', false);
//        });
//    }
//}
var loading = false;
function CompanyInvoice() {
    if (loading) { 
        return false;
    }
    loading = true;
    try {
        SaveCompanyDue();
    }
    catch (error) {
        console.error("Error Saving Order:", error);
    } finally {
        loading = false;
    }
    return false;
}



function SaveCompanyDue() {
    var CompanyId = $('#hidDueSearchGroupId').val();
    CompanyId = parseFloat(CompanyId);
    var HIS_ClaimType = $("#drpBillType").val();
    var ReUseBatchID = $("#drpReuseBatch").val();
    var OrderDeatils = new Array();
    var tblOrder = document.getElementById("tblCompanyDueDetails");
    var rowtblOrder = tblOrder.rows.length;
    for (k = 1; k < rowtblOrder; k++) {
        var rowOrder = tblOrder.rows[k];
        var objDetails = new Object();
        var checkbox = rowOrder.cells[7].getElementsByTagName("input");
        if ($(checkbox).is(':checked')) {
            objDetails.OrderID = parseInt(rowOrder.cells[1].innerHTML);
            objDetails.OrderPatientID = rowOrder.cells[4].innerHTML;
            objDetails.BillAmount = parseFloat(rowOrder.cells[6].innerHTML);
            objDetails.CreateDt = rowOrder.cells[3].innerHTML;
            var TransID = rowOrder.cells[8].innerHTML;
            if (TransID === "0")
                OrderDeatils.push(objDetails);
        }
    }
    if (OrderDeatils.length > 0) {
        var sendJsonData = {
            CompanyId: CompanyId,
            FromDate: $('#txtDueFromDate').val(),
            ToDate: $('#txtDueTodate').val(),
            HIS_ClaimType: HIS_ClaimType,
            CompanyDtls: OrderDeatils,
            ReUseBatchID: ReUseBatchID
        };
        $.ajax({
            url: rootUrl + "/api/GroupApi/CompanyInvoiceCreation",
            type: 'post',
            contentType: "application/json",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (data) {
                if (data != "") {
                    DueBatchPrintClick(data);
                    ClearAllInDuePage();
                    $("#tblCompanyList tbody").empty();
                }

            },
            complete: function () { $("#loading").css("display", "none"); }
            , error: function () {
                loading = false;
            }
        });
    }
    else {
        alert('Please Select Bill');
    }
}

function ClearAllInDuePage() {
    $('#txtDueSearchGroup').val("");
    $('#hidDueSearchGroupId').val("");
    $("#tblCompanyDueDetails tbody").empty();
    $('#lbltotalAmt').text("");
    $('#divTotalAmt').prop("hidden", true);
    $('#btnCompanyInvoice').prop("hidden", true);
    $('#divReverseBatch').prop('hidden', true);
}
function BindReuseBatch() {
    try {
        var CompanyId = $('#hidDueSearchGroupId').val();
        if (CompanyId != "") {
            CompanyId = parseFloat(CompanyId);
            if (CompanyId > 0) {
                $.ajax({
                    url: rootUrl + "/api/GroupApi/GetAllReuseBatchByCompanyID?CompanyID=" + CompanyId,
                    type: "GET",
                    dataType: "json",
                    success: function (response) {
                        if (response.length > 0) {
                            $('#divReverseBatch').prop('hidden', false);
                            $('#drpReuseBatch').empty();
                            $('#drpReuseBatch').append($("<option></option>").val(0).text("--Select--"));
                            for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                                var HIS_BatchID = response[PCHeader].HIS_BatchID;
                                $('#drpReuseBatch').append($("<option></option>").val(HIS_BatchID).text(HIS_BatchID));
                            }
                        }
                        else {
                            $('#divReverseBatch').prop('hidden', true);
                        }
                    }
                });
            }
        }
    }
    catch (e) { console.log(e); }
}
function DueBatchPrintClick(BatchNo) {
    var ClaimType = $("#drpBillType").val();
    if (ClaimType == "OP" || ClaimType == "Corporate") {
        $.ajax({
            url: rootUrl + "/api/GroupApi/GetPrintDetailsByBatchNo?BatchNo=" + BatchNo + "&ClaimType=" + ClaimType,
            type: "GET",
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                var html = "";
                var MainHeader = "";
                var PatientHeader = "";
                var ReportHeader = "";
                var LineHeight = 0;
                var ReportDetailHeader = "";
                var OrderPatientHeader = "";
                var FromDate = "17/02/2022";
                var ToDate = $('#txtDueTodate').val();
                if (response.Hospital.length > 0) {
                    var HospitalName = response.Hospital[0].HospitalName;
                    var HospitalAddress = response.Hospital[0].HospitalAddress;
                    var HospitalAddress1 = response.Hospital[0].HospitalAddress1;
                    var HospitalAddress2 = response.Hospital[0].HospitalAddress2;
                    var City = response.Hospital[0].City;
                    var HospitalMobileNo = response.Hospital[0].HospitalMobileNo;
                    var HospitalLogoUrl = response.Hospital[0].HospitalLogoUrl;
                    var OtherLogoUrl = response.Hospital[0].OtherLogoUrl;
                    var HospitalEmail = response.Hospital[0].HospitalEmail;
                    var HospitalWebsite = response.Hospital[0].HospitalWebsite;
                    var HospitalPanNo = response.Hospital[0].HospitalPanNo;

                    var HospitalLandlineNo = response.Hospital[0].HospitalLandlineNo;
                    var HospitalLandlineNo1 = response.Hospital[0].HospitalLandlineNo1;
                    var Pin = response.Hospital[0].Pin;


                    html += "<table id='main - report'>";
                    html += "<thead style='font-weight:bold;'>";
                    html += "<tr>";// first row
                    html += "<td colspan='8' style='border-top: 2px solid #999;border-bottom: 2px solid #999;'>";
                    html += "<table>";
                    html += "<tr>";
                    html += "<td style='text-align:left;'>" + HospitalName + "</td>";
                    html += "<td style='text-align:left;'>Tel:" + HospitalLandlineNo + "," + HospitalLandlineNo1 + "</td>";

                    html += "</tr>";
                    html += "<tr>";
                    html += "<td style='text-align:left;width:66%;'>" + HospitalAddress + "</td>";
                    html += "<td style='text-align:left;'>Mobile:" + HospitalMobileNo + "</td>";
                    html += "</tr>";

                    html += "<tr>";
                    html += "<td style='text-align:left;width:66%;'>" + HospitalAddress1 + "," + HospitalAddress2 + "</td>";
                    html += "<td style='text-align:left;'>" + HospitalEmail + "</td>";
                    html += "</tr>";
                    if (Pin != "" || City != "") {
                        html += "<tr>";
                        if (Pin != "" && City != "") {
                            html += "<td style='text-align:left;width:66%;'>" + City + "-" + Pin + "</td> ";
                            html += "<td style='text-align:left;'>" + HospitalWebsite + "</td>";
                        }
                        else if (City != "") {
                            html += "<td style='text-align:left;width:66%;'>" + City + "</td> ";
                        }
                        else {
                            html += "<td style='text-align:left;width:66%;'>" + Pin + "</td> ";
                        }
                        html += "</tr>";
                    }

                    html += "<tr>";
                    html += "<td style='text-align:left;width:66%;'>PAN NO: " + HospitalPanNo + "</td>";
                    html += "</tr>";

                    if (HospitalEmail != "") {
                        MainHeader += "<tr>";
                        MainHeader += "<td style='text-align:left;'>";
                        MainHeader += HospitalEmail;
                        MainHeader += "</td>";
                        MainHeader += "</tr>";
                    }
                    if (HospitalWebsite != "") {
                        MainHeader += "<tr>";
                        MainHeader += "<td style='text-align:left;'>";
                        MainHeader += HospitalWebsite;
                        MainHeader += "</td>";
                        MainHeader += "</tr>";
                    }
                    if (HospitalPanNo != "") {
                        MainHeader += "<tr>";
                        MainHeader += "<td style='text-align:left;'>";
                        MainHeader += "PAN NO: " + HospitalPanNo;
                        MainHeader += "</td>";
                        MainHeader += "</tr>";
                    }
                    html += "</table>";
                    html += "</td>";
                    html += "</tr>";//first row end
                    var HIS_BatchID = response.InvoiceHeader[0].HIS_BatchID;
                    var BillingDate = response.InvoiceHeader[0].BillingDate;
                    var HIS_FromDate = response.InvoiceHeader[0].HIS_FromDate;
                    var HIS_ToDate = response.InvoiceHeader[0].HIS_ToDate;
                    var HIS_BillAMT = response.OPtotalAmt;

                    if (response.GroupMaster.length > 0) {
                        var HIS_BatchID = response.InvoiceHeader[0].HIS_BatchID;
                        var BillingDate = response.InvoiceHeader[0].BillingDate;
                        var HIS_FromDate = response.InvoiceHeader[0].HIS_FromDate;
                        var HIS_ToDate = response.InvoiceHeader[0].HIS_ToDate;
                        var HIS_BillAMT = response.OPtotalAmt;
                        var GroupName = response.GroupMaster[0].GroupName;
                        var GroupCity = response.GroupMaster[0].CityName;
                        var GroupState = response.GroupMaster[0].StateName;
                        var GroupCountry = response.GroupMaster[0].CountryName;
                        var GroupAddress1 = response.GroupMaster[0].GroupAddress1;
                        var GroupAddress2 = response.GroupMaster[0].GroupAddress2;
                        var Address = GroupAddress1 + " " + GroupAddress2 + " " + GroupCity + " " + GroupState + " " + GroupCountry;
                        var GroupArea = response.GroupMaster[0].GroupArea;
                        var GroupGST = response.GroupMaster[0].GroupGST;
                        var GroupPhone = response.GroupMaster[0].GroupPhone;
                        var GroupMobileNo = response.GroupMaster[0].GroupMobileNo;
                        var GroupEmailId = response.GroupMaster[0].GroupEmailId;
                        var GroupContactPerson = response.GroupMaster[0].GroupContactPerson;
                        var GroupFax = response.GroupMaster[0].GroupFax;
                        var GroupPanNo = response.GroupMaster[0].GroupPanNo;
                        html += "<tr>";//Third row start
                        html += "<td colspan='8'>";
                        html += "<table>";
                        html += "<tr>";
                        html += "<td style='text-align:left;width:66%;'>" + GroupName + "</td>";

                        html += "<td style='text-align:left'>Batch Date:" + BillingDate + "</td></tr>";
                        html += "<tr>";
                        html += "<td style='text-align:left;width:66%;'>" + GroupAddress1 + "</td>";
                        html += "<td style='text-align:left'>Batch No :" + HIS_BatchID + "</td>";
                        //html += "<td>Bill Date From : " + HIS_FromDate + " To : " + HIS_ToDate + "</td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td style='text-align:left;width:66%;'>" + GroupAddress2 + "," + GroupArea + "</td>";
                        //html += "<td>Batch No :" + HIS_BatchID + "</td>";
                        html += "<td style='text-align:left'>Period: " + HIS_FromDate + " To : " + HIS_ToDate + "</td>";

                        html += "</tr>";

                        html += "<tr>";
                        html += "<td style='text-align:left;width:66%;'>Company Pan No: " + GroupPanNo + "</td>";
                        html += "</tr>";

                        html += "<tr>";
                        html += "<td style='text-align:left;width:66%;'>Company GST No: " + GroupGST + "</td>";
                        html += "</tr>";





                        html += "</table>";
                        html += "</td></tr>";//Third row end

                        html += "<tr>";//Forth row
                        html += "<td colspan='8' style='border-top: 2px solid #999;border-bottom: 2px solid #999;'>";
                        html += "<table>";
                        html += "<tr>";
                        html += "<td style='width:4%'>S.No</td>";
                        html += "<td style='width:14%'>Bill No</td>";
                        html += "<td style='width:8%'>Bill Date</td>";
                        html += "<td style='width:11%'>Patient Id</td>";
                        html += "<td style='width:10%'>Patient Name</td>";
                        html += "<td style='width:8%'>Staff ID</td>";
                        html += "<td style='width:10%'>Department</td>";
                        html += "<td style='width:10%'>Amount</td>";
                        html += "</tr>";
                        html += "</table>";
                        html += "</td></tr>";//Forth row end

                        //html += "</tr>";
                        html += "</td>";

                        html += "</thead>";//header End
                    }

                    html += "<tbody>";
                    var HeaderTotal = 0;
                    var Sno = 0;
                    for (k = 0; k < response.InvoiceHeader.length; k++) {
                        LineHeight = LineHeight + 1;
                        Sno = k + 1;
                        var OrderID = response.InvoiceHeader[k].HIS_BillNO;
                        var PatOrderID = response.InvoiceHeader[k].PatOrderID;
                        var OrderPatID = response.InvoiceHeader[k].HIS_PatientID;
                        var CreateDt = response.InvoiceHeader[k].HIS_CreateDt;
                        var Ord_nettotal = response.InvoiceHeader[k].HIS_BillAMT;
                        HeaderTotal = HeaderTotal + Ord_nettotal;
                        var FirstName = response.InvoiceHeader[k].FirstName;
                        var SecondName = response.InvoiceHeader[k].SecondName;
                        var PatientName = FirstName + " " + SecondName;
                        var StaffID = response.InvoiceHeader[k].StaffID;
                        var StaffDepartment = response.InvoiceHeader[k].StaffDepartment;
                        html += "<tr><td style='width:4%'>" + Sno + "</td>";
                        html += "<td style='width:14%'>" + PatOrderID + "</td>";
                        html += "<td style='width:8%'>" + CreateDt + "</td>";
                        html += "<td style='width:11%'>" + OrderPatID + "</td>";
                        html += "<td style='width:10%'>" + PatientName + "</td>";
                        html += "<td style='width:8%'>" + StaffID + "</td>";
                        html += "<td style='width:10%'>" + StaffDepartment + "</td>";
                        html += "<td style='width:10%'>" + Ord_nettotal + "</td>";
                        html += "</tr>";
                    }

                    html += "<tr style='font-weight:bold;border-top: 2px solid #999;border-bottom: 2px solid #999;'>";
                    html += "<td style='width:4%'></td>";
                    html += "<td style='width:14%'></td>";
                    html += "<td style='width:8%'></td>";
                    html += "<td style='width:11%'></td>";
                    html += "<td style='width:10%'></td>";
                    html += "<td style='width:8%'></td>";
                    html += "<td style='width:10%'>Total</td>";
                    html += "<td style='width:10%'>" + HIS_BillAMT + "</td>";
                    html += "</tr>";

                    html += "</tbody>";
                    html += "<tfoot style='font-weight:bold;'>";
                    html += "<tr>";//Forth row
                    html += "<td colspan='8'>";
                    html += "<table>";
                    html += "<tr>";
                    html += "<td style='width:4%'></td>";
                    html += "<td style='width:14%'></td>";
                    html += "<td style='width:8%'></td>";
                    html += "<td style='width:11%'></td>";
                    html += "<td style='width:10%'></td>";
                    html += "<td style='width:8%'></td>";
                    html += "<td style='width:10%'></td>";
                    html += "<td style='width:10%'></td>";
                    html += "</tr>";
                    html += "</table>";
                    html += "</td></tr>";
                    html += "</tfoot>";
                    html += "</table>";

                    sessionStorage.setItem("PrintDetails", html);
                    OpenPrintByClaim();
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    else if (ClaimType == "IP") {
        $.ajax({
            url: rootUrl + "/api/GroupApi/GetIPPrintDetailsByBatchNo?BatchNo=" + BatchNo,
            type: "GET",
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                sessionStorage.setItem("PrintDetails", response);
                openRequestedOrderPrintPopup();
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    else if (ClaimType == "Pharmacy") {
        $.ajax({
            url: rootUrl + "/api/GroupApi/GetPharmacyPrintDetailsByBatchNo?BatchNo=" + BatchNo,
            type: "GET",
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                var html = "";
                var MainHeader = "";
                var PatientHeader = "";
                var ReportHeader = "";
                var LineHeight = 0;
                var ReportDetailHeader = "";
                var OrderPatientHeader = "";
                var FromDate = "17/02/2022";
                var ToDate = $('#txtDueTodate').val();
                if (response.Hospital.length > 0) {
                    var HospitalName = response.Hospital[0].HospitalName;
                    var HospitalAddress = response.Hospital[0].HospitalAddress;
                    var HospitalAddress1 = response.Hospital[0].HospitalAddress1;
                    var HospitalAddress2 = response.Hospital[0].HospitalAddress2;
                    var City = response.Hospital[0].City;
                    var HospitalMobileNo = response.Hospital[0].HospitalMobileNo;
                    var HospitalLogoUrl = response.Hospital[0].HospitalLogoUrl;
                    var OtherLogoUrl = response.Hospital[0].OtherLogoUrl;
                    var HospitalEmail = response.Hospital[0].HospitalEmail;
                    var HospitalWebsite = response.Hospital[0].HospitalWebsite;
                    var HospitalPanNo = response.Hospital[0].HospitalPanNo;
                    var GstNo = response.ClientDetails[0].Gst;
                    var ClientName = response.ClientDetails[0].ClientName;

                    html += "<table id='main - report'>";
                    html += "<thead style='font-weight:bold;'>";
                    html += "<tr>";// first row
                    html += "<td colspan='8' style='border-top: 2px solid #999;border-bottom: 2px solid #999;'>";
                    html += "<table>";
                    html += "<tr>";
                    html += "<td style='text-align:center;'>" + ClientName + "</td>";
                    html += "</tr>";
                    html += "<tr>";
                    html += "<td style='text-align:center;'>" + HospitalAddress + " " + HospitalAddress1 + "</td>";
                    html += "</tr>";
                    if (HospitalAddress2 != "" || City != "") {
                        html += "<tr>";
                        if (HospitalAddress2 != "" && City != "") {
                            html += "<td style='text-align:center;'>" + HospitalAddress2 + ", " + City + "</td> ";
                        }
                        else if (HospitalAddress2 != "") {
                            html += "<td style='text-align:center;'>" + HospitalAddress2 + "</td> ";
                        }
                        else {
                            html += "<td style='text-align:center;'>" + City + "</td> ";
                        }
                        html += "</tr>";
                    }

                    html += "<tr>";
                    html += "<td style='text-align:center;'>Phone: " + HospitalMobileNo + ",GST No: " + GstNo + "</td>";
                    html += "</tr>";

                    if (HospitalEmail != "") {
                        MainHeader += "<tr>";
                        MainHeader += "<td style='text-align:center;'>";
                        MainHeader += HospitalEmail;
                        MainHeader += "</td>";
                        MainHeader += "</tr>";
                    }
                    if (HospitalWebsite != "") {
                        MainHeader += "<tr>";
                        MainHeader += "<td style='text-align:center;'>";
                        MainHeader += HospitalWebsite;
                        MainHeader += "</td>";
                        MainHeader += "</tr>";
                    }
                    if (HospitalPanNo != "") {
                        MainHeader += "<tr>";
                        MainHeader += "<td style='text-align:center;'>";
                        MainHeader += "PAN NO: " + HospitalPanNo;
                        MainHeader += "</td>";
                        MainHeader += "</tr>";
                    }
                    html += "</table>";
                    html += "</td>";
                    html += "</tr>";//first row end
                    var HIS_BatchID = response.InvoiceHeader[0].HIS_BatchID;
                    var BillingDate = response.InvoiceHeader[0].BillingDate;
                    var HIS_FromDate = response.InvoiceHeader[0].HIS_FromDate;
                    var HIS_ToDate = response.InvoiceHeader[0].HIS_ToDate;
                    var HIS_BillAMT = response.OPtotalAmt;
                    html += "<tr>";//second row start
                    html += "<td colspan='8'>";
                    html += "<table>";
                    html += "<tr>";
                    html += "<td>Batch No :" + HIS_BatchID + "</td>";
                    html += "<td>Batch Date:" + BillingDate + "</td></tr>";
                    html += "<tr><td>Bill Date From : " + HIS_FromDate + " To : " + HIS_ToDate + "</td></tr>";
                    html += "</table>";
                    html += "</td></tr>";//second row end
                    if (response.GroupMaster.length > 0) {

                        var GroupName = response.GroupMaster[0].GroupName;
                        var GroupCity = response.GroupMaster[0].CityName;
                        var GroupState = response.GroupMaster[0].StateName;
                        var GroupCountry = response.GroupMaster[0].CountryName;
                        var GroupAddress1 = response.GroupMaster[0].GroupAddress1;
                        var GroupAddress2 = response.GroupMaster[0].GroupAddress2;
                        var Address = GroupAddress1 + " " + GroupAddress2 + " " + GroupCity + " " + GroupState + " " + GroupCountry;
                        var GroupArea = response.GroupMaster[0].GroupArea;
                        var GroupGST = response.GroupMaster[0].GroupGST;
                        var GroupPhone = response.GroupMaster[0].GroupPhone;
                        var GroupMobileNo = response.GroupMaster[0].GroupMobileNo;
                        var GroupEmailId = response.GroupMaster[0].GroupEmailId;
                        var GroupContactPerson = response.GroupMaster[0].GroupContactPerson;
                        var GroupFax = response.GroupMaster[0].GroupFax;
                        var GroupPanNo = response.GroupMaster[0].GroupPanNo;
                        html += "<tr>";//Third row start
                        html += "<td colspan='8'>";
                        html += "<table>";
                        html += "<tr style='font-size: 12px;'><td>" + GroupName + "</td>";
                        html += "</tr>";
                        html += "<tr style='font-size: 12px;'><td>" + Address + "</td></tr>";
                        html += "<tr style='font-size: 12px;'><td>Company Pan No: " + GroupPanNo + "</td></tr>";
                        html += "<tr style='font-size: 12px;'><td>Company GST No: " + GroupGST + "</td></tr>";
                        html += "</table>";
                        html += "</td></tr>";//Third row end

                        html += "<tr>";//Forth row
                        html += "<td colspan='8' style='border-top: 2px solid #999;border-bottom: 2px solid #999;'>";
                        html += "<table>";
                        html += "<tr>";
                        html += "<td style='width:4%'>S.No</td>";
                        html += "<td style='width:14%'>Bill No</td>";
                        html += "<td style='width:8%'>Bill Date</td>";
                        html += "<td style='width:11%'>Patient Id</td>";
                        html += "<td style='width:10%'>Patient Name</td>";
                        html += "<td style='width:8%'>Staff ID</td>";
                        html += "<td style='width:10%'>Department</td>";
                        html += "<td style='width:10%'>Amount</td>";
                        html += "</tr>";
                        html += "</table>";
                        html += "</td></tr>";//Forth row end

                        //html += "</tr>";
                        html += "</td>";

                        html += "</thead>";//header End
                    }
                    var HeaderTotal = 0;
                    var Sno = 0;
                    for (k = 0; k < response.InvoiceHeader.length; k++) {
                        LineHeight = LineHeight + 1;
                        Sno = k + 1;
                        var OrderID = response.InvoiceHeader[k].HIS_BillNO;
                        var OrderPatID = response.InvoiceHeader[k].HIS_PatientID;
                        var CreateDt = response.InvoiceHeader[k].HIS_CreateDt;
                        var Ord_nettotal = response.InvoiceHeader[k].HIS_BillAMT;
                        HeaderTotal = HeaderTotal + Ord_nettotal;
                        var FirstName = response.InvoiceHeader[k].FirstName;
                        var SecondName = response.InvoiceHeader[k].SecondName;
                        var PatientName = FirstName + " " + SecondName;
                        var StaffID = response.InvoiceHeader[k].StaffID;
                        var StaffDepartment = response.InvoiceHeader[k].StaffDepartment;
                        var BillDate = response.InvoiceHeader[k].BillDate;
                        html += "<tr><td style='width:4%'>" + Sno + "</td>";
                        html += "<td style='width:14%'>" + OrderID + "</td>";
                        html += "<td style='width:8%'>" + BillDate + "</td>";
                        html += "<td style='width:11%'>" + OrderPatID + "</td>";
                        html += "<td style='width:10%'>" + PatientName + "</td>";
                        html += "<td style='width:8%'>" + StaffID + "</td>";
                        html += "<td style='width:10%'>" + StaffDepartment + "</td>";
                        html += "<td style='width:10%'>" + Ord_nettotal + "</td>";
                        html += "</tr>";
                    }

                    html += "<tr style='font-weight:bold;border-top: 2px solid #999;'>";
                    html += "<td style='width:4%'></td>";
                    html += "<td style='width:14%'></td>";
                    html += "<td style='width:8%'></td>";
                    html += "<td style='width:11%'></td>";
                    html += "<td style='width:10%'></td>";
                    html += "<td style='width:8%'></td>";
                    html += "<td style='width:10%'>Total</td>";
                    html += "<td style='width:10%'>" + HeaderTotal.toFixed(2) + "</td>";
                    html += "</tr>";

                    if (response.TaxGroupBy.length > 0) {
                        html += "<tr>";
                        html += "<td colspan='8'>";
                        html += "<table border='1' style='font-weight:bold;border-collapse:collapse;width:100%;'>";
                        html += "<tr style='font-weight:bold;border-top: 2px solid #999;border-bottom: 2px solid #999;'>";
                        html += "<td style='width:5%;'>GST %</td>";
                        html += "<td style='width:7%'>Taxable</td>";
                        html += "<td style='width:10%'>SGST %</td>";
                        html += "<td style='width:10%'>Amount</td>";
                        html += "<td style='width:10%'>CGST %</td>";
                        html += "<td style='width:10%'>Amount</td>";
                        html += "<td style='width:10%'>Total Amount</td>";
                        html += "</tr>";

                        for (var t = 0; t < response.TaxGroupBy.length; t++) {
                            var cgstpercent = response.TaxGroupBy[t].PH_CSHDTL_DRUG_TAXPERCENT / 2;
                            var cgstvalue = response.TaxGroupBy[t].PHCSHDTL_DRUG_TAXVALUE / 2;
                            html += "<tr style='font-weight:bold;border-top: 2px solid #999;border-bottom: 2px solid #999;'>";
                            html += "<td style='width:5%'>" + response.TaxGroupBy[t].PH_CSHDTL_DRUG_TAXPERCENT + " %</td>";
                            html += "<td style='width:7%'>" + response.TaxGroupBy[t].PH_CSHDTL_DRUG_ROWTOTALAMT + " </td>";
                            html += "<td style='width:10%'>" + cgstpercent + "</td>";
                            html += "<td style='width:10%'>" + cgstvalue + "</td>";
                            html += "<td style='width:10%'>" + cgstpercent + "</td>";
                            html += "<td style='width:10%'>" + cgstvalue + "</td>";
                            html += "<td style='width:10%'>" + response.TaxGroupBy[t].PH_CSHDTL_DRUG_NETTAMT + "</td>";
                            html += "</tr>";
                        }

                        if (response.CashBillHeader.length > 0) {
                            for (var c = 0; c < response.CashBillHeader.length; c++) {
                                html += "<tr style='font-weight:bold;border-top: 2px solid #999;border-bottom: 2px solid #999;'>";
                                html += "<td style='width:5%'>Total</td>";
                                html += "<td style='width:7%'>" + response.CashBillHeader[c].PH_CSH_TOTAMOUNT + "</td>";
                                html += "<td style='width:10%'></td>";
                                html += "<td style='width:10%'>" + response.CashBillHeader[c].PH_CSH_TAXAMOUNT / 2 + "</td>";
                                html += "<td style='width:10%'></td>";
                                html += "<td style='width:10%'>" + response.CashBillHeader[c].PH_CSH_TAXAMOUNT / 2 + "</td>";
                                html += "<td style='width:10%'>" + response.CashBillHeader[c].PH_CSH_NETTAMOUNT + "</td>";
                                html += "</tr>";
                            }
                        }

                        html += "</table>";
                        html += "</tr>";
                        html += "</td>";
                    }
                    html += "</tbody>";
                    html += "<tfoot style='font-weight:bold;'>";
                    html += "<tr>";//Forth row
                    html += "<td colspan='8'>";
                    html += "<table>";
                    html += "<tr>";
                    html += "<td style='width:4%'></td>";
                    html += "<td style='width:14%'></td>";
                    html += "<td style='width:8%'></td>";
                    html += "<td style='width:11%'></td>";
                    html += "<td style='width:10%'></td>";
                    html += "<td style='width:8%'></td>";
                    html += "<td style='width:10%'></td>";
                    html += "<td style='width:10%'></td>";
                    html += "</tr>";
                    html += "</table>";
                    html += "</td></tr>";
                    html += "</tfoot>";
                    html += "</table>";
                    sessionStorage.setItem("PrintDetails", html);
                    OpenPrintByClaim();
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
}