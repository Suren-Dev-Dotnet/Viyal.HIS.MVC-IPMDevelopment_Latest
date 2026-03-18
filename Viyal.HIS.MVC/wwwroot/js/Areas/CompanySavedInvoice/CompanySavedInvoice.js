
$(document).ready(function () {
    SavedClinicBind();
    GetCompanyInvoiceMasterByHospital();
});
function SavedInvoiceSearcReferral() {
    $("#txtSavedInvoiceSearchCompany").autocomplete({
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
            $("#txtSavedInvoiceSearchCompany").val(ui.item.label);
            $("#txtSavedInvoiceSearchCompanyId").val(ui.item.value);
            GetCompanyInvoiceMasterByHospital();
        },
        minLength: 0
    });
    $(".PackType").autocomplete("option", "appendTo", ".eventInsForm");
}
function SavedClinicBind() {
    try {
        $.ajax({
            type: "GET",
            url: rootUrl + "/api/GroupApi/GetCompanyBatchGrouperByHospitalID",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            async: true,
            success: function (data) {
                $("#drpSavedInvoiceClinic").empty();
                $.each(data, function (key, value) {
                    $("#drpSavedInvoiceClinic").append($("<option></option>").val(value.ClinicID).html(value.ClinicName));
                });
            },
            failure: function (response) {
            },
            error: function (response) {
            }
        });
    }
    catch (e) { console.log(e); }
}
function GetCompanyInvoiceMasterByHospital() {
    var from = $('#txtSaveInvoiceFromDate').val();
    var To = $('#txtSaveInvoiceTodate').val();
    var CompanyId = $('#txtSavedInvoiceSearchCompanyId').val();
    var ClaimType = $('#drpSavedInvoiceClaimType').val();
    var ClinicId = $('#drpSavedInvoiceClinic').val();
    if (CompanyId != "") {
        CompanyId = parseFloat(CompanyId);
    }else {
        CompanyId = 0;
    }

    $.ajax({
        url: rootUrl + "/api/GroupApi/GetCompanyInvoiceMasterByHospital",
        type: "GET",
        data: {
            FromDate: from,
            ToDate: To,
            CompanyID: CompanyId,
            ClaimType: ClaimType,
            ClinicID: ClinicId
        },
        dataType: "json",
        success: function (response) {
            var combinedData = response.Invoicegrouper.concat(response.Invoicebilling);
            combinedData.sort(function (a, b) {
                if (a.HIS_BatchID === b.HIS_BatchID) {
                    return new Date(a.HIS_CreateDt) - new Date(b.HIS_CreateDt);
                }
                return a.HIS_BatchID.localeCompare(b.HIS_BatchID);
            });

            var html = "";
            var Sno = 0;
            $("#tblSavedInvoice tbody").empty();

            if (combinedData.length > 0) {
                combinedData.forEach(function (item) {
                    Sno++;
                    var HIS_BatchID = item.HIS_BatchID;
                    var CompanyName = item.CompanyName;
                    var HIS_TotalValue = parseFloat(item.HIS_TotalValue);
                    var HIS_CreateDt = item.HIS_CreateDt;
                    var HIS_FromDate = item.HIS_FromDate;
                    var HIS_ToDate = item.HIS_ToDate;
                    var HIS_CurrentPendingAmt = parseFloat(item.HIS_CurrentPendingAmt);
                    var ClinicName = item.ClinicName;
                    var Status = "";

                    if (HIS_TotalValue === HIS_CurrentPendingAmt)
                        Status = "Claimed";
                    else if (HIS_CurrentPendingAmt === 0)
                        Status = "Settled";
                    else if (HIS_TotalValue !== HIS_CurrentPendingAmt)
                        Status = "Partially Settled";

                    html += "<tr>";
                    html += "<td><input type='image' style='width:32px;height:32px;' src='" + rootUrl + "/Images/details_open.png' onclick='javascript:return CheckTestListSelect(this)'></td>";
                    html += "<td>" + Sno + "</td>";                 
                    html += "<td>" + CompanyName + "</td>";
                    html += "<td>" + HIS_BatchID + "</td>";
                    html += "<td>" + HIS_CreateDt + "</td>";
                    html += "<td>" + HIS_FromDate + "</td>";
                    html += "<td>" + HIS_ToDate + "</td>";
                    html += "<td>" + HIS_TotalValue + "</td>";
                    html += "<td>" + Status + "</td>";
                    html += "<td>" + ClinicName + "</td>";
                    html += "<td><input type='image' src='/images/print.png' style='width:32px' title='print' onclick='return BatchPrintClick(this)' /></td>";
                    html += "<td><input type='button' value='Excel' class='btn btn-outline-primary' onclick='return downloadCompanyClaimReport(this)' /></td>";
                    html += "</tr>";
                });

                var latestDate = moment(combinedData[0].HIS_CreateDt, "DD/MM/YYYY").toDate();
                var formattedDate = moment(latestDate).format("DD/MM/YYYY");
                $("#txtSaveInvoiceFromDate").val(formattedDate);
            } else {
                html += "<tr><td style='text-align:center;' colspan='10'>No Records Found</td></tr>";             
            }

            $("#tblSavedInvoice tbody").append(html);
        },
        error: function (xhr, status, error) {
            console.error("API Error:", status, error);
        }
    });
}

function BatchPrintClick(SelectedRow) {
    var row = SelectedRow.parentNode.parentNode;
    var BatchNo = row.cells[3].innerHTML;
    var ClaimType = $("#drpSavedInvoiceClaimType").val();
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
                var HospitalAddress = "";
                var HospitalAddress1 = "";
                var HospitalAddress2 = "";
                if (response.Hospital.length > 0) {
                    var HospitalName = response.Hospital[0].HospitalName

                    HospitalAddress = response.Hospital[0].HospitalAddress
                    if (HospitalAddress == null) { HospitalAddress = ""; }

                    if (response.Hospital[0].ClinicAddress1 != "") {
                        HospitalAddress1 = response.Hospital[0].HospitalAddress1
                    }
                    if (response.Hospital[0].ClinicAddress2 != "") {
                        HospitalAddress2 = response.Hospital[0].HospitalAddress2
                    }
                    var City = response.Hospital[0].City;
                    var HospitalMobileNo = response.Hospital[0].HospitalMobileNo;
                    var HospitalLogoUrl = response.Hospital[0].HospitalLogoUrl;
                    var OtherLogoUrl = response.Hospital[0].OtherLogoUrl;
                    var HospitalEmail = response.Hospital[0].HospitalEmail
                    var HospitalWebsite = response.Hospital[0].HospitalWebsite;
                    var HospitalPanNo = response.Hospital[0].HospitalPanNo;
                    var ClinicPin = response.Hospital[0].ClinicPin;
                    var ClinicLandlineNo = response.Hospital[0].ClinicLandlineNo;
                    var ClinicLandlineNo1 = response.Hospital[0].ClinicLandlineNo1;
                    var HospitalLandlineNo = response.Hospital[0].HospitalLandlineNo;
                    var HospitalLandlineNo1 = response.Hospital[0].HospitalLandlineNo1;
                    var Pin = response.Hospital[0].Pin;

                    if (HospitalEmail == null) { HospitalEmail = ""; }
                    if (ClinicLandlineNo == null) { ClinicLandlineNo = ""; }
                    if (ClinicLandlineNo1 == null) { ClinicLandlineNo1 = ""; }

                    html += "<table id='main - report'>";
                    html += "<thead style='font-weight:bold;'>";
                    html += "<tr>";// first row
                    html += "<td colspan='8' style='border-top: 2px solid #999;border-bottom: 2px solid #999;'>";
                    html += "<table>";
                    html += "<tr>";
                    html += "<td style='text-align:left;width:66%;'>" + HospitalName + "</td>";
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

                        html += "<tr>";//second row start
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

                        //html += "<tr>";
                        //  html += "<td>Bill Date From : " + HIS_FromDate + " To : " + HIS_ToDateotne t + "</td>";
                        //  html += "</tr>";


                        //html += "<tr>";
                        //html += "<td>" +GroupCity+"-"+GroupPincode  + "</td> ";
                        //html += "</tr>";



                        html += "<tr>";
                        html += "<td style='text-align:left;width:66%;'>Company GST No: " + GroupGST + "</td>";
                        html += "</tr>";



                    }
                    html += "</table>";
                    html += "</td></tr>";//second row end
                    //if (response.GroupMaster.length > 0) {
                    //     var HIS_BatchID = response.InvoiceHeader[0].HIS_BatchID;
                    //var BillingDate = response.InvoiceHeader[0].BillingDate;
                    //var HIS_FromDate = response.InvoiceHeader[0].HIS_FromDate;
                    //var HIS_ToDate = response.InvoiceHeader[0].HIS_ToDate;
                    //var HIS_BillAMT = response.OPtotalAmt;
                    //    var GroupName = response.GroupMaster[0].GroupName;
                    //    var GroupCity = response.GroupMaster[0].CityName;
                    //    var GroupState = response.GroupMaster[0].StateName;
                    //    var GroupCountry = response.GroupMaster[0].CountryName;
                    //    var GroupAddress1 = response.GroupMaster[0].GroupAddress1;
                    //    var GroupAddress2 = response.GroupMaster[0].GroupAddress2;
                    //    var Address = GroupAddress1 + " " + GroupAddress2 + " " + GroupCity + " " + GroupState + " " + GroupCountry;
                    //    var GroupArea = response.GroupMaster[0].GroupArea;
                    //    var GroupGST = response.GroupMaster[0].GroupGST;
                    //    var GroupPhone = response.GroupMaster[0].GroupPhone;
                    //    var GroupMobileNo = response.GroupMaster[0].GroupMobileNo;
                    //    var GroupEmailId = response.GroupMaster[0].GroupEmailId;
                    //    var GroupContactPerson = response.GroupMaster[0].GroupContactPerson;
                    //    var GroupFax = response.GroupMaster[0].GroupFax;
                    //    var GroupPanNo = response.GroupMaster[0].GroupPanNo;
                    //html += "<tr>";//Third row start
                    //html += "<td colspan='8'>";
                    //html += "<table>";
                    //html += "<tr style='font-size: 12px;'>
                    //html += "<td>Batch Date:" + BillingDate + "</td>";

                    //html += "</tr>";
                    //html += "<tr style='font-size: 12px;'><td>" + GroupAddress1 + "</td>";
                    //html += "<td>Batch No :" + HIS_BatchID + "</td>";

                    //html += "</tr>";
                    //html += "<tr style='font-size: 12px;'><td>" + GroupAddress2 +","+GroupArea+ "</td>";
                    //html += "</tr>";
                    //html += "<tr><td>Bill Date From : " + HIS_FromDate + " To : " + HIS_ToDate + "</td>";

                    ////html += "</tr>";
                    //html += "<tr style='font-size: 12px;'><td>" +GroupCity+"-"+GroupPincode  + "</td>";
                    //html += "</tr>";
                    //html += "<tr style='font-size: 12px;'><td>Company Pan No: " + GroupPanNo + "</td>";
                    //html += "</tr>";
                    //html += "<tr style='font-size: 12px;'><td>Company GST No: " + GroupGST + "</td></tr>";
                    //html += "</table>";
                    //html += "</td></tr>";//Third row end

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
                    //}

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
                    console.log(html);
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
function CheckTestListSelect(SelectedRow) {
    var row = SelectedRow.parentNode.parentNode;
    var myrow = SelectedRow.parentNode.parentNode;
    var rowIndex = row.rowIndex - 1;
    var Batch = row.cells[3].innerHTML;
    var ClinicId = $('#drpSavedInvoiceClinic').val();

    var className = myrow.cells[0].getElementsByTagName("input")[0].className;
    if (className === "shown") {
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('src', '../Images/details_open.png');
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('class', 'abc');
        $('#tblSavedInvoice > tbody > tr').eq(rowIndex).next().remove();
    }
    else {
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('src', '../Images/details_close.png');
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('class', 'shown');

        var arg = Batch;
        $.ajax({
            url: rootUrl + "/api/GroupApi/GetCompanyInvoiceDtlByBatch/?Batch=" + arg + "&ClinicId=" + ClinicId + "",
            type: 'Get',
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response.length > 0) {
                    var sno = 0;
                    var html = "";
                    html += "<table id='tblinnerview' class='table'>";
                    html += "<thead style='background-color:#96c1da;color:black;'><tr>";
                    html += "<th>S.No</th><th>Service No</th><th>Patient ID</th><th>Service Date</th><th>Amount</th><th>Clinic</th><th>Print</th></tr></thead>";
                    for (var i = 0; i < response.length; i++) {
                        sno = i + 1;
                        html += "<tr>";
                        html += "<td >" + sno + "</td>";
                        html += "<td style='display:none;';>" + response[i].HIS_BillNO + "</td>";
                        html += "<td >" + response[i].PatOrderID + "</td>";
                        html += "<td >" + response[i].HIS_PatientID + "</td>";
                        html += "<td >" + response[i].HIS_CreateDt + "</td>";
                        html += "<td>" + response[i].HIS_BillAMT + "</td>";
                        html += "<td>" + response[i].ClinicName + "</td>";
                        html += "<td><input type='image' src='/images/print.png' style='width:32px' title='print' onclick='return BillPrintClick(this)' /></td>";
                        html += "</tr>";
                    }
                    html += "<table>";
                    var newRow = $('<tr><td></td><td colspan="12">' + html + '</td></tr>');
                    $('#tblSavedInvoice > tbody > tr').eq(rowIndex).after(newRow);
                }
                else {
                    var newRow = $('<tr><td></td><td colspan="12">No Data Found</td></tr>');
                    $('#tblSavedInvoice > tbody > tr').eq(rowIndex).after(newRow);
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    return false;
}
function BillPrintClick(SelectedRow) {
    var row = SelectedRow.parentNode.parentNode;
    var BillNo = row.cells[1].innerHTML;
    var BillType = $("#drpSavedInvoiceClaimType").val();
    if (BillNo != "") {
        BillNo = parseFloat(BillNo);
        if (BillType == "OP") {
            $.ajax({
                url: rootUrl + "/api/GroupApi/GetPrintDetailsByInvoiceBill?BillNo=" + BillNo,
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
                        var HospitalName = response.Hospital[0].ClinicName; //HospitalName;
                        var HospitalAddress = response.Hospital[0].ClinicAddress; //HospitalAddress
                        var HospitalAddress1 = response.Hospital[0].ClinicAddress1;//HospitalAddress1;
                        var HospitalAddress2 = response.Hospital[0].ClinicAddress2 //HospitalAddress2;
                        var City = response.Hospital[0].City;
                        var HospitalMobileNo = response.Hospital[0].ClinicMobileNo;//HospitalMobileNo;
                        var HospitalLogoUrl = response.Hospital[0].HospitalLogoUrl;
                        var OtherLogoUrl = response.Hospital[0].OtherLogoUrl;
                        var HospitalEmail = response.Hospital[0].EmailAddress; //HospitalEmail;
                        var HospitalWebsite = response.Hospital[0].HospitalWebsite;
                        var ClinicPin = response.Hospital[0].ClinicPin;
                        var ClinicLandlineNo = response.Hospital[0].ClinicLandlineNo;
                        var ClinicLandlineNo1 = response.Hospital[0].ClinicLandlineNo1;
                        if (HospitalAddress == null) { HospitalAddress = ""; }
                        if (HospitalAddress1 == null) { HospitalAddress1 = ""; }
                        if (HospitalAddress2 == null) { HospitalAddress2 = ""; }
                        if (ClinicLandlineNo == null) { ClinicLandlineNo = ""; }
                        if (ClinicLandlineNo1 == null) { ClinicLandlineNo1 = ""; }
                        MainHeader += "<table style='width:100%;'>";
                        MainHeader += "<tr>";
                        MainHeader += "<td style = 'width:20%'>";
                        MainHeader += "<table> ";
                        //MainHeader += "<tr>";
                        //MainHeader += "<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + HospitalLogoUrl + "' width='90%' style='margin-left: 25px;'></td>";
                        //MainHeader += "</tr>";
                        MainHeader += "</table>";
                        MainHeader += "</td>";
                        MainHeader += "<td style = 'width:60%'>";
                        MainHeader += "<table style='width:100%;'> ";
                        MainHeader += "<tr>";
                        MainHeader += "<td style='text-align:center;font-size:25px;width:100%;'>" + HospitalName + "</td>";
                        MainHeader += "</tr>";
                        MainHeader += "<tr>";
                        MainHeader += "<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalAddress + " " + HospitalAddress1 + "</td>";
                        MainHeader += "</tr>";
                        if (HospitalAddress2 != "" || City != "") {
                            MainHeader += "<tr>";
                            if (HospitalAddress2 != "" && City != "") {
                                MainHeader += "<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalAddress2 + ", " + City + "-" + ClinicPin + "</td> ";
                            }
                            else if (HospitalAddress2 != "") {
                                MainHeader += "<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalAddress2 + "</td> ";
                            }
                            else {
                                MainHeader += "<td style='text-align:center;font-size:20px;width:100%;'>" + City + "</td> ";
                            }
                            MainHeader += "</tr>";
                        }

                        MainHeader += "<tr>";
                        //  MainHeader += "<td style='text-align:center;font-size:20px;width:100%;'>Phone: " + HospitalMobileNo + "</td>";
                        MainHeader += "<td style='text-align:center;font-size:20px;width:100%;'>Tel: " + ClinicLandlineNo + "," + ClinicLandlineNo1 + "," + HospitalMobileNo + "</td>";

                        MainHeader += "</tr>";
                        if (HospitalEmail != "") {
                            MainHeader += "<tr>";
                            MainHeader += "<td style='text-align:center;font-size:20px;width:100%;'>";
                            MainHeader += HospitalEmail;
                            MainHeader += "</td>";
                            MainHeader += "</tr>";
                        }
                        if (HospitalWebsite != "") {
                            MainHeader += "<tr>";
                            MainHeader += "<td style='text-align:center;font-size:20px;width:100%;'>";
                            MainHeader += HospitalWebsite;
                            MainHeader += "</td>";
                            MainHeader += "</tr>";
                        }
                        if (response.InvoiceHeader.length > 0) {
                            var HIS_BatchID = response.InvoiceHeader[0].HIS_BatchID;
                            var BillingDate = response.InvoiceHeader[0].BillingDate;
                        }
                        MainHeader += "</table>";
                        MainHeader += "</td>";
                        MainHeader += "<td style = 'width:20%'>";
                        MainHeader += "<table> ";
                        MainHeader += "<tr>";
                        MainHeader += "</tr>";
                        MainHeader += "</table>";
                        MainHeader += "</td>";
                        MainHeader += "</tr>";
                        MainHeader += "<tr>";
                        MainHeader += "<td colspan='5' style='font-weight: bold;border-top: solid 1px black;'></td>";
                        MainHeader += "</tr>";
                        if (response.InvoiceHeader.length > 0) {
                            MainHeader += "<td style='font-size: 14px;font-weight: 500;width:156px !important;font-weight:bold;'>Batch No :" + HIS_BatchID + "</td>";
                            /*                    MainHeader += "<tr><td colspan='2' style='font-size: 14px;font-weight: 500;'>Referral From:" + FromDate + " To: " + ToDate + "</td>";*/
                            /* MainHeader += "<td colspan='2' style='font-size: 14px;font-weight: 500;text-align:right;'>Batch Date:" + BillingDate + "</td></tr>";*/
                        }
                        MainHeader += "</table>";
                        html += MainHeader;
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


                            PatientHeader += "<table style='font-size: 14px;font-weight: 500;width:100% !important;'>";
                            PatientHeader += "<tr>";
                            PatientHeader += "<td style='width:85% !important;'>";
                            PatientHeader += "<table>";

                            PatientHeader += "<tr><td colspan='2' style='width:156px !important;font-weight:bold;'>" + GroupName + "</td>";
                            PatientHeader += "</tr>";
                            PatientHeader += "<tr><td colspan='2' style='width:156px !important;font-weight:bold;'>" + Address + "</td></tr>";

                            PatientHeader += "<tr>";
                            PatientHeader += "</tr>";
                            PatientHeader += "<table style='font-size: 14px;font-weight: 500;width:100% !important;'>";
                            PatientHeader += "</table>";
                            PatientHeader += "</td>";
                            PatientHeader += "</tr>";
                            PatientHeader += "</table>";
                            ReportHeader += "<table style='width:100%;font-size: 14px;font-weight: 500;'>";
                            ReportHeader += "<thead>";
                            ReportHeader += "<tr><td colspan='10' style ='border-top:1px solid black'></td ></tr>";
                            ReportHeader += "<tr>";
                            ReportHeader += "<td style='font-weight:bold;'>S.No</td>";
                            ReportHeader += "<td style='font-weight:bold;'>Bill No</td>";
                            ReportHeader += "<td style='font-weight:bold;'>Bill Date</td>";
                            ReportHeader += "<td style='font-weight:bold;'>Patient Id</td>";
                            ReportHeader += "<td style='font-weight:bold;'>Patient Name</td>";
                            ReportHeader += "<td style='font-weight:bold;'>Bill Amount</td>";
                            ReportHeader += "</tr>";
                            ReportHeader += "<tr><td colspan='10' style ='border-top:1px solid black'></td ></tr>";
                            ReportHeader += "</thead>";
                            ReportHeader += "<tbody style='border-top: 100px solid transparent;'>";
                            /*html += ReportHeader;*/

                        }

                        var HeaderTotal = 0;
                        var Sno = 0;

                        HeaderTotal = 0;
                        OrderPatientHeader += "   <table style='float:left;font-size:14px;width:30%;' class='OrederReprint'>";
                        OrderPatientHeader += "<tr><td  style='width:156px !important;font-weight:bold;'>" + GroupName + "</td>";
                        OrderPatientHeader += "</tr>";
                        OrderPatientHeader += "<tr><td  style='width:156px !important;font-weight:bold;'>" + Address + "</td></tr>";
                        OrderPatientHeader += " </table>";
                        OrderPatientHeader += "   <table style='float:left;font-size:14px;width:30%;' class='OrederReprint'>";
                        OrderPatientHeader += "       <tr>";
                        OrderPatientHeader += "         <td>Bill No</td>";
                        OrderPatientHeader += "        <td>:</td>";
                        OrderPatientHeader += "        <td style='font-size:14px;'>" + response.lstPatient[0].PatOrderID + " </td>";
                        OrderPatientHeader += "    </tr>";
                        OrderPatientHeader += " <tr><td>UHID No</td>";
                        OrderPatientHeader += "    <td>:</td>";
                        OrderPatientHeader += " <td style='font-size:14px;'>" + response.lstPatient[0].PatientID + "</td> </tr>";
                        OrderPatientHeader += "      <td>Age  </td>";
                        OrderPatientHeader += "      <td>:</td>";
                        OrderPatientHeader += "     <td style='font-size:14px;'>" + response.lstPatient[0].Age + "/" + response.lstPatient[0].Gender + "</td>";
                        OrderPatientHeader += " </tr> ";

                        //OrderPatientHeader += "     <tr>  <td>Gender  </td>";
                        //OrderPatientHeader += "      <td>:</td>";
                        //OrderPatientHeader += "     <td style='font-size:14px;'>" + response.lstPatient[0].Gender + " </td>";
                        //OrderPatientHeader += "  </tr>";
                        //OrderPatientHeader += "  <tr>";
                        //OrderPatientHeader += "      <td>Cell No  </td>";
                        //OrderPatientHeader += "      <td>:</td>";
                        //OrderPatientHeader += "     <td style='font-size:14px;'>" + response.lstPatient[0].MobileNumber + " </td>";
                        //OrderPatientHeader += "  </tr>";
                        OrderPatientHeader += " </table>";
                        OrderPatientHeader += "   <table style='float: left;font-size:14px;width:40%;' class='OrederReprint'>";
                        //OrderPatientHeader+="       <tr>";
                        //OrderPatientHeader+="        <td colspan='3' style='font: bold; margin-top:-20px; font-size: 16px;font-family:" + font1 + ";'>*" + lstresult[0].PatientID + "*</td> "; //+ ds.Tables[0].Rows[0]["Lis_Patient_Id"].ToString() +
                        //OrderPatientHeader+="    </tr>";

                        OrderPatientHeader += "     <tr>";
                        OrderPatientHeader += "        <td>Bill Date </td>";
                        OrderPatientHeader += "       <td>:</td>";
                        OrderPatientHeader += "     <td style='font-size:14px;'>" + response.lstPatient[0].BillDate + "</td>";
                        OrderPatientHeader += "   </tr>";
                        OrderPatientHeader += " <tr><td>Patient Name</td> ";
                        OrderPatientHeader += "    <td>:</td>";
                        OrderPatientHeader += " <td style='font-size:14px;'>" + response.lstPatient[0].FirstName + " " + response.lstPatient[0].SecondName + "</td> </tr>";
                        //OrderPatientHeader += "   <tr>";
                        //OrderPatientHeader += "    <td>Consultant Name</td>";
                        //OrderPatientHeader += "    <td>:</td>";
                        //OrderPatientHeader += "   <td style='font-size:14px;'>" + response.lstPatient[0].DoctorName + "</td>";
                        //OrderPatientHeader += "  </tr>";
                        OrderPatientHeader += "</table>";
                        if (response.OrderDetails.length > 0) {
                            /*    html += MainHeader;*/
                            html += OrderPatientHeader;
                            html += "<table style='font-size: 14px;font-weight: 500;width:100% !important;'>";
                            /*  html += "<tr><td style='text-align: center;font-size: 16px;font-weight: 500;'>Detailed  Report</td ></tr>";*/
                            html += "</table>";

                            IsPageBreak = true;

                            ReportDetailHeader += "<table style='width:100%;font-size: 14px;font-weight: 500;'>";
                            ReportDetailHeader += "<thead>";
                            ReportDetailHeader += "<tr><td colspan='5' style ='border-top:1px solid black'></td ></tr>";
                            ReportDetailHeader += "<tr>";
                            ReportDetailHeader += "<td style='font-weight:bold;'>S.No</td>";
                            /*        ReportDetailHeader += "<td style='font-weight:bold;'>Bill No</td>";*/
                            ReportDetailHeader += "<td style='font-weight:bold;'>Test Id</td>";
                            ReportDetailHeader += "<td style='font-weight:bold;'>Test Name</td>";
                            ReportDetailHeader += "<td style='font-weight:bold;'>Total Amount</td>";
                            ReportDetailHeader += "</tr>";
                            ReportDetailHeader += "<tr><td colspan='5' style ='border-top:1px solid black'></td ></tr>";
                            ReportDetailHeader += "</thead>";
                            ReportDetailHeader += "<tbody style='border-top: 100px solid transparent;'>";
                            html += ReportDetailHeader;

                            for (k = 0; k < response.OrderDetails.length; k++) {
                                var SNo = response.OrderDetails[k].SNo;
                                var OrderId = response.OrderDetails[k].OrderId;
                                var TestId = response.OrderDetails[k].TestID;
                                var TestName = response.OrderDetails[k].TestName;
                                var Ord_nettotal = response.OrderDetails[k].Ordtotal;
                                var Ord_Granddiscount = response.OrderDetails[k].Ord_Granddiscount;
                                HeaderTotal = HeaderTotal + Ord_nettotal;
                                html += "<tr><td>" + SNo + "</td>";
                                /* html += "<td>" + OrderId + "</td>";*/
                                html += "<td >" + TestId + "</td>";
                                html += "<td>" + TestName + "</td>";
                                html += "<td>" + Ord_nettotal + "</td>";
                                html += "</tr>";
                                if (LineHeight % 30 == 0 && LineHeight != 0) {
                                    html += "</tbody>";
                                    html += "</table>";
                                    html += "<div style='page-break-after: always;'></div>";
                                    html += MainHeader;
                                    html += OrderPatientHeader;
                                    html += ReportDetailHeader;
                                    IsPageBreak = true;
                                }
                                else {
                                    IsPageBreak = false;
                                }

                            }
                            if (!IsPageBreak) {
                                if (LineHeight % 25 == 0 && LineHeight != 0) {
                                    html += "</tbody>";
                                    html += "</table>";
                                    html += "<div style='page-break-after: always;'></div>";
                                    html += MainHeader;
                                    html += OrderPatientHeader;
                                    html += ReportDetailHeader;
                                    IsPageBreak = true;
                                }
                            }
                            html += "<tr>";
                            html += " <td colspan='7' style='border-top:1px solid black'></td>";
                            html += "</tr>";
                            if (Ord_Granddiscount != 0 || Ord_Granddiscount != 0.00 || Ord_Granddiscount != "0.00") {
                                html += "<tr>";
                                html += "<td></td>";
                                html += "<td></td>";
                                HeaderTotal = HeaderTotal - Ord_Granddiscount;
                                html += " <td style='font-size:14px;'>Discount Amt</td>";
                                html += " <td style='font-size:14px;'>" + Ord_Granddiscount + "</td>";
                                html += "</tr>";
                            }
                            html += "<tr>";
                            html += "<td></td>";
                            html += "<td></td>";
                            html += " <td style='font-size:14px;'>Total Amt</td>";
                            html += " <td style='font-size:14px;'>" + HeaderTotal.toFixed(2); + "</td>";
                            html += "</tr>";
                            html += "<tr>";
                            html += "<tr>";
                            html += " <td colspan='7' style='border-top:1px solid black'></td>";
                            html += "</tr>";
                        }
                        //html += "<tr>";
                        //html += "<td colspan='5' style='text-align:center;' >End Of Report</td>";
                        //html += "</tr>";
                        //html += "<tr>";
                        //html += "<td colspan='5' style='border-top:1px dotted black;' ></td>";
                        //html += "</tr>";
                        html += "</table>";
                        sessionStorage.setItem("PrintDetails", html);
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
                url: "/api/GroupApi/GetPharmacyPrintDetailsByInvoiceBill",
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
    }
}
function openRequestedOrderPrintPopup() {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    var url = rootUrl + '/Home/CompanyInvoice';
    //var url = '@Url.Action("LabPrint", "Home")';
    window.open(url, '_blank');
    sessionStorage.setItem("PrintDetails", "");
}
function OpenPrintByClaim() {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    var url = rootUrl + '/Home/CompanyInvoice';
    //var url = '@Url.Action("LabPrint", "Home")';
    window.open(url, '_blank');
    sessionStorage.setItem("PrintDetails", "");
}

function downloadCompanyClaimReport(SelectedRow) {
    try {
        var html = "";
        var row = SelectedRow.parentNode.parentNode;
        var BatchNo = row.cells[3].innerHTML;
        var ClaimType = $("#drpSavedInvoiceClaimType").val();
        if (ClaimType == "OP") {
            $.ajax({
                url: rootUrl + "/api/GroupApi/GetPrintDetailsByBatchNo?BatchNo=" + BatchNo + "&ClaimType=" + ClaimType,
                type: "GET",
                dataType: "json",
                beforeSend: function () { $("#loading").css("display", "block"); },
                async: false,
                success: function (response) {
                    html = "";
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

                        html += "<table style='width:100%;'>";
                        html += "<tr>";
                        html += "<td style = 'width:20%'>";
                        html += "<table> ";
                        //html += "<tr>";
                        //html += "<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + HospitalLogoUrl + "' width='90%' style='margin-left: 25px;'></td>";
                        //html += "</tr>";
                        html += "</table>";
                        html += "</td>";
                        html += "<td style = 'width:60%'>";
                        html += "<table style='width:100%;'> ";
                        html += "<tr>";
                        html += "<td style='text-align:center;font-size:12px;width:100%;'>" + HospitalName + "</td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td style='text-align:center;font-size:12px;width:100%;'>" + HospitalAddress + " " + HospitalAddress1 + "</td>";
                        html += "</tr>";
                        if (HospitalAddress2 != "" || City != "") {
                            html += "<tr>";
                            if (HospitalAddress2 != "" && City != "") {
                                html += "<td style='text-align:center;font-size:12px;width:100%;'>" + HospitalAddress2 + ", " + City + "</td> ";
                            }
                            else if (HospitalAddress2 != "") {
                                html += "<td style='text-align:center; font - size: 12px; width: 100 %; '>" + HospitalAddress2 + "</td> ";
                            }
                            else {
                                html += "<td style='text-align:center;font-size:12px;width:100%;'>" + City + "</td> ";
                            }
                            html += "</tr>";
                        }

                        html += "<tr>";
                        html += "<td style='text-align:center;font-size:12px;width:100%;'>Phone: " + HospitalMobileNo + "</td>";
                        html += "</tr>";
                        if (HospitalEmail != "") {
                            html += "<tr>";
                            html += "<td style='text-align:center;font-size:12px;width:100%;'>";
                            html += HospitalEmail;
                            html += "</td>";
                            html += "</tr>";
                        }
                        if (HospitalWebsite != "") {
                            html += "<tr>";
                            html += "<td style='text-align:center;font-size:12px;width:100%;'>";
                            html += HospitalWebsite;
                            html += "</td>";
                            html += "</tr>";
                        }
                        if (HospitalPanNo != "") {
                            html += "<tr>";
                            html += "<td style='text-align:center;font-size:12px;width:100%;'>";
                            html += "PAN NO: " + HospitalPanNo;
                            html += "</td>";
                            html += "</tr>";
                        }
                        var HIS_BatchID = response.InvoiceHeader[0].HIS_BatchID;
                        var BillingDate = response.InvoiceHeader[0].BillingDate;
                        var HIS_FromDate = response.InvoiceHeader[0].HIS_FromDate;
                        var HIS_ToDate = response.InvoiceHeader[0].HIS_ToDate;
                        html += "</table>";
                        html += "</td>";
                        html += "<td style = 'width:20%'>";
                        html += "<table> ";
                        html += "<tr>";
                        html += "</tr>";
                        html += "</table>";
                        html += "</td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td colspan='9' style='font-weight: bold;border-top: solid 1px black;'></td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td style='font-size: 12px;font-weight: 500;width:156px !important;'>Batch No :" + HIS_BatchID + "</td>";
                        /* MainHeader += "<tr><td colspan='2' style='font-size: 14px;font-weight: 500;'>Referral From:" + FromDate + " To: " + ToDate + "</td>";*/
                        html += "<td colspan='2' style='font-size: 12px;font-weight: 500;text-align:right;'>Batch Date:" + BillingDate + "</td></tr>";
                        html += "<tr><td colspan='5' style='font-size: 12px;font-weight: 500;'>Bill Date From : " + HIS_FromDate + " To : " + HIS_ToDate + "</td></tr>";
                        html += "</table>";
                        html += MainHeader;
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



                            html += "<table style='font-size: 12px;font-weight: 500;width:100% !important;'>";
                            html += "<tr>";
                            html += "<td style='width:85% !important;'>";
                            html += "<table>";
                            html += "<tr style='font-size: 12px;'><td>" + GroupName + "</td>";
                            html += "</tr>";
                            html += "<tr style='font-size: 12px;'><td>" + Address + "</td></tr>";
                            html += "<tr style='font-size: 12px;'><td>Company Pan No: " + GroupPanNo + "</td></tr>";
                            html += "<tr style='font-size: 12px;'><td>Company GST No: " + GroupGST + "</td></tr>";
                            html += "<table style='font-size: 12px;font-weight: 500;width:100% !important;'>";
                            html += "</table>";
                            html += "</td>";
                            html += "</tr>";
                            html += "</table>";
                            html += "<table style='width:100%;font-size: 12px;font-weight: 500;'>";
                            html += "<thead>";
                            html += "<tr><td colspan='9' style ='border-top:1px solid black'></td ></tr>";
                            html += "<tr>";
                            html += "<td style='font-weight:bold;font-size: 10px;width:0px' >S.No</td>";
                            html += "<td style='font-weight:bold;font-size: 10px;width:0px' >Bill No</td>";
                            html += "<td style='font-weight:bold;font-size: 10px;width:0px' >Bill Date</td>";
                            html += "<td style='font-weight:bold;font-size: 10px;width:0px'>Patient Id</td>";
                            html += "<td style='font-weight:bold;font-size: 10px;width:0px'>Patient Name</td>";
                            html += "<td style='font-weight:bold;font-size: 10px;width:0px'>Staff ID</td>";
                            html += "<td style='font-weight:bold;font-size: 10px;width:0px'>Department</td>";
                            html += "<td style='font-weight:bold;font-size: 10px;width:0px'>Amount</td>";
                            html += "</tr>";
                            html += "<tr><td colspan='9' style ='border-top:1px solid black'></td ></tr>";
                            html += "</thead>";
                            html += "<tbody style='border-top: 100px solid transparent;width:100%'>";

                        }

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
                            html += "<tr style=font-size:10px;'><td>" + Sno + "</td>";
                            html += "<td style='font-size: 10px;'>" + PatOrderID; + "</td>";
                            html += "<td style='font-size: 10px;'>" + CreateDt + "</td>";
                            html += "<td style='font-size: 10px;'>" + OrderPatID + "</td>";
                            html += "<td style='font-size: 10px;'>" + PatientName + "</td>";
                            html += "<td style='font-size: 10px;'>" + StaffID + "</td>";
                            html += "<td style='font-size: 10px;'>" + StaffDepartment + "</td>";
                            html += "<td style='font-size: 10px;'>" + Ord_nettotal + "</td>";
                            html += "</tr>";
                        }
                        html += "</tbody>";

                        html += "<tr>";
                        html += " <td colspan='9' style='border-top:1px solid black'></td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td></td>";
                        html += "<td></td>";
                        html += "<td></td>";
                        html += "<td></td>";
                        html += "<td></td>";
                        html += "<td></td>";
                        html += " <td style='font-size:12px;'>Total Amt</td>";
                        html += " <td style='font-size:12px;'>" + HeaderTotal.toFixed(2); + "</td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<tr>";
                        html += " <td colspan='9' style='border-top:1px solid black'></td>";
                        html += "</tr>";
                        html += "</table>";
                        if (response.Hospital[0].CompanyDisclaimer != "") {
                            html += "<p style='font-size:15px;'>Disclaimer : " + response.Hospital[0].CompanyDisclaimer + "</p>";
                        }

                        //if (response.OrderDetails.length > 0) {
                        //    html += MainHeader;
                        //    html += OrderPatientHeader;
                        //    html += "<table style='font-size: 14px;font-weight: 500;width:100% !important;'>";
                        //    /*    html += "<tr><td style='text-align: center;font-size: 16px;font-weight: 500;'>Detailed  Report</td ></tr>";*/
                        //    html += "</table>";

                        //    IsPageBreak = true;

                        //    ReportDetailHeader += "<table style='width:100%;font-size: 14px;font-weight: 500;'>";
                        //    ReportDetailHeader += "<thead>";
                        //    ReportDetailHeader += "<tr><td colspan='5' style ='border-top:1px solid black'></td ></tr>";
                        //    ReportDetailHeader += "<tr>";
                        //    ReportDetailHeader += "<td style='font-weight:bold;'>S.No</td>";
                        //    /*        ReportDetailHeader += "<td style='font-weight:bold;'>Bill No</td>";*/
                        //    ReportDetailHeader += "<td style='font-weight:bold;'>Test Id</td>";
                        //    ReportDetailHeader += "<td style='font-weight:bold;'>Test Name</td>";
                        //    ReportDetailHeader += "<td style='font-weight:bold;'>Total Amount</td>";
                        //    ReportDetailHeader += "</tr>";
                        //    ReportDetailHeader += "<tr><td colspan='5' style ='border-top:1px solid black'></td ></tr>";
                        //    ReportDetailHeader += "</thead>";
                        //    ReportDetailHeader += "<tbody style='border-top: 100px solid transparent;'>";
                        //    html += ReportDetailHeader;
                        //    var CheckOrderid = 0;
                        //    var Check = false;
                        //    var IsPatient = false;
                        //    var discount = 0;
                        //    var FinalDiscount = 0;
                        //    var Ord_nettotal = 0;
                        //    var Ord_Grandtotal = 0;
                        //    for (k = 0; k < response.OrderDetails.length; k++) {
                        //        var SNo = response.OrderDetails[k].SNo;
                        //        var OrderId = response.OrderDetails[k].OrderId;
                        //        var PatOrderID = response.OrderDetails[k].PatOrderID;
                        //        var Ord_Granddiscount = response.OrderDetails[k].Ord_Granddiscount;
                        //        Ord_nettotal = response.OrderDetails[k].Ord_nettotal;
                        //        Ord_Grandtotal = response.OrderDetails[k].Ord_Grandtotal;
                        //        if (k == 0) {
                        //            CheckOrderid = OrderId;
                        //            IsPatient = true;
                        //        }

                        //        if (CheckOrderid != OrderId) {
                        //            Check = true;
                        //            IsPatient = true;
                        //            CheckOrderid = OrderId;
                        //            OrderPatientHeader = "";
                        //            for (m = 0; m < response.lstPatient.length; m++) {
                        //                var BillNo = response.lstPatient[m].BillNo;
                        //                var PatOrderID = response.lstPatient[m].PatOrderID;
                        //                if (BillNo == OrderId && IsPatient == true) {
                        //                    OrderPatientHeader += "   <table style='float:left;font-size:14px;width:30%;' class='OrederReprint'>";
                        //                    OrderPatientHeader += "<tr><td  style='width:156px !important;font-weight:bold;'>" + GroupName + "</td>";
                        //                    OrderPatientHeader += "</tr>";
                        //                    OrderPatientHeader += "<tr><td  style='width:156px !important;font-weight:bold;'>" + Address + "</td></tr>";
                        //                    OrderPatientHeader += " </table>";
                        //                    OrderPatientHeader += "   <table style='float:left;font-size:14px;width:30%;' class='OrederReprint'>";
                        //                    OrderPatientHeader += "       <tr>";
                        //                    OrderPatientHeader += "         <td>Bill No</td>";
                        //                    OrderPatientHeader += "        <td>:</td>";
                        //                    OrderPatientHeader += "        <td style='font-size:14px;'>" + response.lstPatient[m].PatOrderID + " </td>";
                        //                    OrderPatientHeader += "    </tr>";
                        //                    OrderPatientHeader += " <tr><td>UHID No</td>";
                        //                    OrderPatientHeader += "    <td>:</td>";
                        //                    OrderPatientHeader += " <td style='font-size:14px;'>" + response.lstPatient[m].PatientID + "</td> </tr>";
                        //                    OrderPatientHeader += "      <td>Age  </td>";
                        //                    OrderPatientHeader += "      <td>:</td>";
                        //                    OrderPatientHeader += "     <td style='font-size:14px;'>" + response.lstPatient[m].Age + "/" + response.lstPatient[m].Gender + "</td>";
                        //                    OrderPatientHeader += " </tr> ";

                        //                    //OrderPatientHeader += "   <tr>";
                        //                    //OrderPatientHeader += "    <td>Consultant Name</td>";
                        //                    //OrderPatientHeader += "    <td>:</td>";
                        //                    //OrderPatientHeader += "   <td style='font-size:14px;'>" + response.lstPatient[0].DoctorName + "</td>";
                        //                    //OrderPatientHeader += "  </tr>";
                        //                    OrderPatientHeader += "</table>";
                        //                    OrderPatientHeader += "   <table style='float: left;font-size:14px;width:40%;' class='OrederReprint'>";
                        //                    //OrderPatientHeader+="       <tr>";
                        //                    //OrderPatientHeader+="        <td colspan='3' style='font: bold; margin-top:-20px; font-size: 16px;font-family:" + font1 + ";'>*" + lstresult[0].PatientID + "*</td> "; //+ ds.Tables[0].Rows[0]["Lis_Patient_Id"].ToString() +
                        //                    //OrderPatientHeader+="    </tr>";

                        //                    OrderPatientHeader += "     <tr>";
                        //                    OrderPatientHeader += "        <td>Bill Date </td>";
                        //                    OrderPatientHeader += "       <td>:</td>";
                        //                    OrderPatientHeader += "     <td style='font-size:14px;'>" + response.lstPatient[m].BillDate + "</td>";
                        //                    OrderPatientHeader += "   </tr>";
                        //                    OrderPatientHeader += " <tr><td>Patient Name</td> ";
                        //                    OrderPatientHeader += "    <td>:</td>";
                        //                    OrderPatientHeader += " <td style='font-size:14px;'>" + response.lstPatient[m].FirstName + " " + response.lstPatient[m].SecondName + "</td> </tr>";

                        //                    //OrderPatientHeader += "   <tr>";
                        //                    //OrderPatientHeader += "    <td>Consultant Name</td>";
                        //                    //OrderPatientHeader += "    <td>:</td>";
                        //                    //OrderPatientHeader += "   <td style='font-size:14px;'>" + response.lstPatient[0].DoctorName + "</td>";
                        //                    //OrderPatientHeader += "  </tr>";
                        //                    IsPatient = false;
                        //                }

                        //            }
                        //            if (Check == true) {
                        //                html += "</tbody>";
                        //                html += "<tr>";
                        //                html += " <td colspan='7' style='border-top:1px solid black'></td>";
                        //                html += "</tr>";
                        //                if (discount != 0 || discount != 0.00 || discount != "0.00") {
                        //                    html += "<tr>";
                        //                    html += "<td></td>";
                        //                    html += "<td></td>";
                        //                    HeaderTotal = HeaderTotal - discount;
                        //                    html += " <td style='font-size:14px;'>Discount Amt</td>";
                        //                    html += " <td style='font-size:14px;'>" + discount + "</td>";
                        //                    html += "</tr>";
                        //                }
                        //                html += "<tr>";
                        //                html += "<td></td>";
                        //                html += "<td></td>";
                        //                /*   html += "</tr>";*/
                        //                html += " <td style='font-size:14px;'>Total Amt</td>";
                        //                html += " <td style='font-size:14px;'>" + HeaderTotal + "</td>";
                        //                html += "</tr>";
                        //                html += "<tr>";
                        //                html += "<tr>";
                        //                html += " <td colspan='7' style='border-top:1px solid black'></td>";
                        //                html += "</tr>";
                        //                html += "</table>";
                        //                html += "<div style='page-break-after: always;'></div>";
                        //                html += MainHeader;
                        //                html += OrderPatientHeader;
                        //                html += ReportDetailHeader;
                        //                IsPageBreak = true;
                        //                HeaderTotal = 0;
                        //                if (Ord_Granddiscount == 0) {
                        //                    discount = 0;
                        //                }
                        //                else {
                        //                    discount = Ord_Granddiscount;
                        //                }

                        //                /* FinalDiscount = 0;*/

                        //            }
                        //            /*discount = Ord_Granddiscount;*/
                        //            FinalDiscount = Ord_Granddiscount;

                        //        }
                        //        else {
                        //            CheckOrderid = OrderId;
                        //            Check = false;
                        //            discount = Ord_Granddiscount;
                        //            FinalDiscount = Ord_Granddiscount;

                        //        }



                        //        var TestId = response.OrderDetails[k].TestID;
                        //        var TestName = response.OrderDetails[k].TestName;
                        //        var Ord_nettotal = response.OrderDetails[k].Ordtotal;
                        //        HeaderTotal = HeaderTotal + Ord_nettotal;
                        //        html += "<tr><td>" + SNo + "</td>";
                        //        /* html += "<td>" + OrderId + "</td>";*/
                        //        html += "<td >" + TestId + "</td>";
                        //        html += "<td>" + TestName + "</td>";
                        //        html += "<td>" + Ord_nettotal + "</td>";
                        //        html += "</tr>";
                        //        if (LineHeight % 30 == 0 && LineHeight != 0) {
                        //            html += "</tbody>";
                        //            html += "</table>";
                        //            html += "<div style='page-break-after: always;'></div>";
                        //            html += MainHeader;
                        //            html += OrderPatientHeader;
                        //            html += ReportDetailHeader;
                        //            IsPageBreak = true;
                        //        }
                        //        else {
                        //            IsPageBreak = false;
                        //        }
                        //    }


                        //    if (HeaderTotal != 0) {
                        //        html += "</tbody>";
                        //        html += "<tr>";
                        //        html += " <td colspan='7' style='border-top:1px solid black'></td>";
                        //        html += "</tr>";
                        //        if (FinalDiscount != 0 || FinalDiscount != 0.00 || FinalDiscount != "0.00") {
                        //            html += "<tr>";
                        //            html += "<td></td>";
                        //            html += "<td></td>";
                        //            HeaderTotal = HeaderTotal - FinalDiscount;
                        //            html += " <td style='font-size:14px;'>Discount Amt</td>";
                        //            html += " <td style='font-size:14px;'>" + FinalDiscount + "</td>";
                        //            html += "</tr>";
                        //        }
                        //        html += "<tr>";
                        //        html += "<td></td>";
                        //        html += "<td></td>";
                        //        /*   html += "</tr>";*/
                        //        html += " <td style='font-size:14px;'>Total Amt</td>";
                        //        html += " <td style='font-size:14px;'>" + HeaderTotal + "</td>";
                        //        html += "</tr>";
                        //        html += "<tr>";
                        //        html += "<tr>";
                        //        html += " <td colspan='7' style='border-top:1px solid black'></td>";
                        //        html += "</tr>";
                        //        html += "</table>";
                        //        html += "<div style='page-break-after: always;'></div>";
                        //        discount = 0;

                        //    }
                        //}

                        /*      html += "</table>";*/
                        var a = document.createElement('a');
                        var data_type = 'data:application/vnd.ms-excel';
                        var filename = "CompanyClaimExport";
                        a.href = data_type + ', ' + encodeURIComponent(html);
                        a.download = filename + '.xls';
                        a.click();
                        //sessionStorage.setItem("PrintDetails", html);
                        //openRequestedOrderPrintPopup();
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
                async: false,
                success: function (response) {
                    html = "";
                    html = html + response;
                    var a = document.createElement('a');
                    var data_type = 'data:application/vnd.ms-excel';
                    var filename = "CompanyClaimExport";
                    a.href = data_type + ', ' + encodeURIComponent(html);
                    a.download = filename + '.xls';
                    a.click();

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
                async: false,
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

                        if (response.ClientDetails.length > 0) {
                            //Client Deatils
                            var ClientName = response.ClientDetails[0].ClientName;
                            var Address1 = response.ClientDetails[0].Address1;
                            var Address2 = response.ClientDetails[0].Address2;
                            var Email = response.ClientDetails[0].Email;
                            var PhomeNumber = response.ClientDetails[0].PhomeNumber;
                            var GstNo = response.ClientDetails[0].Gst;
                            var ARNNo = response.ClientDetails[0].ARNNo;
                            var CityName = response.ClientDetails[0].CityName;
                            var StateName = response.ClientDetails[0].StateName;
                            var CountryName = response.ClientDetails[0].CountryName;
                            var BillHeader = response.ClientDetails[0].BillHeader;

                            MainHeader += "<table style='width:100%;'>";
                            MainHeader += "<tr>";
                            MainHeader += "<td style = 'width:20%'>";
                            MainHeader += "</td>";
                            MainHeader += "<td style = 'width:60%'>";
                            MainHeader += "<table style='width:100%;'> ";
                            MainHeader += "<tr>";
                            MainHeader += "<td style='text-align:center;font-size:12px;width:100%;'>" + ClientName + "</td>";
                            MainHeader += "</tr>";
                            MainHeader += "<tr>";
                            MainHeader += "<td style='text-align:center;font-size:12px;width:100%;'>" + Address1 + "</td>";
                            MainHeader += "</tr>";
                            if (Address2 != "" || CityName != "") {
                                MainHeader += "<tr>";
                                if (Address2 != "" && CityName != "") {
                                    MainHeader += "<td style='text-align:center;font-size:12px;width:100%;'>" + Address2 + ", " + CityName + "</td> ";
                                }
                                else if (Address2 != "") {
                                    MainHeader += "<td style='text-align:center; font - size: 12px; width: 100 %; '>" + Address2 + "</td> ";
                                }
                                else {
                                    MainHeader += "<td style='text-align:center;font-size:12px;width:100%;'>" + CityName + "</td> ";
                                }
                                MainHeader += "</tr>";
                            }

                            MainHeader += "<tr>";
                            MainHeader += "<td style='text-align:center;font-size:12px;width:100%;'>Phone: " + PhomeNumber + "</td>";
                            MainHeader += "</tr>";
                            if (Email != "") {
                                MainHeader += "<tr>";
                                MainHeader += "<td style='text-align:center;font-size:12px;width:100%;'>";
                                MainHeader += Email;
                                MainHeader += "</td>";
                                MainHeader += "</tr>";
                            }
                            if (GstNo != "") {
                                MainHeader += "<tr>";
                                MainHeader += "<td style='text-align:center;font-size:12px;width:100%;'>";
                                MainHeader += "GST NO: " + GstNo;
                                MainHeader += "</td>";
                                MainHeader += "</tr>";
                            }
                            var HIS_BatchID = response.InvoiceHeader[0].HIS_BatchID;
                            var BillingDate = response.InvoiceHeader[0].BillingDate;
                            var HIS_FromDate = response.InvoiceHeader[0].HIS_FromDate;
                            var HIS_ToDate = response.InvoiceHeader[0].HIS_ToDate;

                            MainHeader += "</table>";
                            MainHeader += "</td>";
                            MainHeader += "<td style = 'width:20%'>";
                            MainHeader += "<table> ";
                            MainHeader += "<tr>";
                            MainHeader += "</tr>";
                            MainHeader += "</table>";
                            MainHeader += "</td>";
                            MainHeader += "</tr>";
                            MainHeader += "<tr>";
                            MainHeader += "<td colspan='5' style='font-weight: bold;border-top: solid 1px black;'></td>";
                            MainHeader += "</tr>";
                            MainHeader += "<tr>";
                            MainHeader += "<td style='font-size: 12px;font-weight: 500;width:156px !important;'>Batch No :" + HIS_BatchID + "</td>";
                            /*                    MainHeader += "<tr><td colspan='2' style='font-size: 14px;font-weight: 500;'>Referral From:" + FromDate + " To: " + ToDate + "</td>";*/
                            MainHeader += "<td colspan='2' style='font-size: 12px;font-weight: 500;text-align:right;'>Batch Date:" + BillingDate + "</td></tr>";
                            MainHeader += "<tr><td colspan='5' style='font-size: 12px;font-weight: 500;'>Bill Date From : " + HIS_FromDate + " To : " + HIS_ToDate + "</td></tr>";
                            MainHeader += "</table>";
                            html += MainHeader;
                        }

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

                            PatientHeader += "<table style='font-size: 12px;font-weight: 500;width:100% !important;'>";
                            PatientHeader += "<tr>";
                            PatientHeader += "<td style='width:85% !important;'>";
                            PatientHeader += "<table>";
                            PatientHeader += "<tr><td style='font-size: 12px;'>" + GroupName + "</td>";
                            PatientHeader += "</tr>";
                            PatientHeader += "<tr><td style='font-size: 12px;'>" + Address + "</td></tr>";
                            PatientHeader += "<tr><td style='font-size: 12px;'>Company GST No: " + GroupGST + "</td></tr>";
                            PatientHeader += "<tr><td style='font-size: 12px;'>Company Pan No: " + GroupPanNo + "</td></tr>";
                            PatientHeader += "<table style='font-size: 12px;font-weight: 500;width:100% !important;'>";
                            PatientHeader += "</table>";
                            PatientHeader += "</td>";
                            PatientHeader += "</tr>";
                            PatientHeader += "</table>";
                            html += PatientHeader;
                            ReportHeader += "<table style='width:100%;font-size: 14px;font-weight: 500;'>";
                            ReportHeader += "<thead>";
                            ReportHeader += "<tr><td colspan='10' style ='border-top:1px solid black'></td ></tr>";
                            ReportHeader += "<tr>";
                            ReportHeader += "<td style='font-weight:bold;font-size: 10px;'>S.No</td>";
                            ReportHeader += "<td style='font-weight:bold;font-size: 10px;'>Bill No</td>";
                            ReportHeader += "<td style='font-weight:bold;font-size: 10px;'>Bill Date</td>";
                            ReportHeader += "<td style='font-weight:bold;font-size: 10px;'>Patient Id</td>";
                            ReportHeader += "<td style='font-weight:bold;font-size: 10px;'>Patient Name</td>";
                            ReportHeader += "<td style='font-weight:bold;font-size: 10px;'>Staff ID</td>";
                            ReportHeader += "<td style='font-weight:bold;font-size: 10px;'>Department</td>";
                            ReportHeader += "<td style='font-weight:bold;font-size: 10px;'>Amount</td>";
                            ReportHeader += "</tr>";
                            ReportHeader += "<tr><td colspan='10' style ='border-top:1px solid black'></td ></tr>";
                            ReportHeader += "</thead>";
                            ReportHeader += "<tbody style='border-top: 100px solid transparent;'>";
                            html += ReportHeader;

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
                            html += "<tr><td style='font-size: 10px;'>" + Sno + "</td>";
                            html += "<td style='font-size: 10px;'>" + OrderID + "</td>";
                            html += "<td style='font-size: 10px;'>" + BillDate + "</td>";
                            html += "<td style='font-size: 10px;'>" + OrderPatID + "</td>";
                            html += "<td style='font-size: 10px;'>" + PatientName + "</td>";
                            html += "<td style='font-size: 10px;'>" + StaffID + "</td>";
                            html += "<td style='font-size: 10px;'>" + StaffDepartment + "</td>";
                            html += "<td style='font-size: 10px;'>" + Ord_nettotal + "</td>";
                            html += "</tr>";

                            if (LineHeight % 25 == 0 && LineHeight != 0) {
                                html += "</tbody>";
                                html += "</table>";
                                html += "<div style='page-break-after: always;'></div>";
                                html += MainHeader;
                                html += PatientHeader;
                                html += ReportHeader;
                                IsPageBreak = true;
                            }
                            else {
                                IsPageBreak = false;
                            }
                        }
                        html += "</tbody>";

                        html += "<tr>";
                        html += " <td colspan='9' style='border-top:1px solid black'></td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td></td>";
                        html += "<td></td>";
                        html += "<td></td>";
                        html += "<td></td>";
                        html += "<td></td>";
                        html += "<td></td>";
                        html += " <td style='font-size:12px;'>Total Amt</td>";
                        html += " <td style='font-size:12px;'>" + HeaderTotal.toFixed(2) + "</td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<tr>";
                        html += " <td colspan='9' style='border-top:1px solid black'></td>";
                        html += "</tr>";
                        html += "</table>";

                        if (response.TaxGroupBy.length > 0) {
                            html += "</br>";
                            html += "<table border='1' style='font-size:14px;font-weight:bold;border-collapse:collapse;width:100%;'>";
                            html += "<tr style='text-align:center;'>";
                            html += "<td style='font-size: 10px;'>GST %</td>";
                            html += "<td style='font-size: 10px;'>Taxable</td>";
                            html += "<td style='font-size: 10px;'>SGST %</td>";
                            html += "<td style='font-size: 10px;'>Amount</td>";
                            html += "<td style='font-size: 10px;'>CGST %</td>";
                            html += "<td style='font-size: 10px;'>Amount</td>";
                            html += "<td style='font-size: 10px;'>Total Amount</td>";
                            html += "</tr>";

                            for (var t = 0; t < response.TaxGroupBy.length; t++) {
                                var cgstpercent = response.TaxGroupBy[t].PH_CSHDTL_DRUG_TAXPERCENT / 2;
                                var cgstvalue = response.TaxGroupBy[t].PHCSHDTL_DRUG_TAXVALUE / 2;
                                html += "<tr style='text-align:right;'>";
                                html += "<td style='font-size: 10px;'>" + response.TaxGroupBy[t].PH_CSHDTL_DRUG_TAXPERCENT + " %</td>";
                                html += "<td style='font-size: 10px;'>" + response.TaxGroupBy[t].PH_CSHDTL_DRUG_ROWTOTALAMT + " </td>";
                                html += "<td style='font-size: 10px;'>" + cgstpercent + "</td>";
                                html += "<td style='font-size: 10px;'>" + cgstvalue + "</td>";
                                html += "<td style='font-size: 10px;'>" + cgstpercent + "</td>";
                                html += "<td style='font-size: 10px;'>" + cgstvalue + "</td>";
                                html += "<td style='font-size: 10px;'>" + response.TaxGroupBy[t].PH_CSHDTL_DRUG_NETTAMT + "</td>";
                                html += "</tr>";
                            }

                            if (response.CashBillHeader.length > 0) {
                                for (var c = 0; c < response.CashBillHeader.length; c++) {
                                    html += "<tr style='text-align:right;'>";
                                    html += "<td style='font-size: 10px;'>Total</td>";
                                    html += "<td style='font-size: 10px;'>" + response.CashBillHeader[c].PH_CSH_TOTAMOUNT + "</td>";
                                    html += "<td ></td>";
                                    html += "<td style='font-size: 10px;'>" + response.CashBillHeader[c].PH_CSH_TAXAMOUNT / 2 + "</td>";
                                    html += "<td></td>";
                                    html += "<td style='font-size: 10px;'>" + response.CashBillHeader[c].PH_CSH_TAXAMOUNT / 2 + "</td>";
                                    html += "<td style='font-size: 10px;'>" + response.CashBillHeader[c].PH_CSH_NETTAMOUNT + "</td>";
                                    html += "</tr>";

                                    //html += "<tr style='text-align:right;'>";
                                    //html += "<td></td>";
                                    //html += "<td></td>";
                                    //html += "<td></td>";
                                    //html += "<td></td>";
                                    //html += "<td></td>";
                                    //html += "<td>Round Off</td>";
                                    //html += "<td>" + response.CashBillHeader[c].PH_CSH_ROUNDOFF + "</td>";
                                    //html += "</tr>";

                                    //html += "<tr style='text-align:right;'>";
                                    //html += "<td></td>";
                                    //html += "<td></td>";
                                    //html += "<td></td>";
                                    //html += "<td></td>";
                                    //html += "<td></td>";
                                    //html += "<td>Net Total</td>";
                                    //html += "<td>" + response.CashBillHeader[c].PH_CSH_NETTAMOUNT + "</td>";
                                    //html += "</tr>";
                                }
                            }

                            html += "</table>";
                        }

                        if (response.Hospital[0].CompanyDisclaimer != "") {
                            html += "<p style='font-size:10px;'>Disclaimer : " + response.Hospital[0].CompanyDisclaimer + "</p>";
                        }
                        html += "<div style='page-break-after: always;'></div>";
                        HeaderTotal = 0;

                        //if (response.PrintHeader.length > 0) {
                        //    for (PCHeader = 0; PCHeader < response.PrintHeader.length; PCHeader++) {
                        //        var PH_CSH_BILLNO = response.PrintHeader[PCHeader].PH_CSH_BILLNO;
                        //        var PH_CSH_BILLDT = response.PrintHeader[PCHeader].PH_CSH_BILLDT;
                        //        var PH_CSH_PATNAME = response.PrintHeader[PCHeader].PH_CSH_PATNAME;
                        //        var PH_CSH_Relation = response.PrintHeader[PCHeader].PH_CSH_Relation;
                        //        var PH_CSH_PATSEX = response.PrintHeader[PCHeader].PH_CSH_PATSEX;
                        //        var PH_CSH_TOTAMOUNT = response.PrintHeader[PCHeader].PH_CSH_TOTAMOUNT;
                        //        var PH_CSH_TAXAMOUNT = parseFloat(response.PrintHeader[PCHeader].PH_CSH_TAXAMOUNT);
                        //        var TotalTaxDived = parseFloat(PH_CSH_TAXAMOUNT).toFixed(2) / 2;
                        //        TotalTaxDived = TotalTaxDived.toFixed(2);
                        //        var PH_CSH_CASHRECIVEDAMT = response.PrintHeader[PCHeader].PH_CSH_CASHRECIVEDAMT.toFixed(2);
                        //        var PH_CSH_NETTAMOUNT = response.PrintHeader[PCHeader].PH_CSH_NETTAMOUNT.toFixed(2);
                        //        var PH_CSH_ROUNDOFF = response.PrintHeader[PCHeader].PH_CSH_ROUNDOFF.toFixed(2);
                        //        //var Warehouse = document.getElementById("ddlStoreName").options[document.getElementById('ddlStoreName').selectedIndex].text;
                        //        var Warehouse = response.PrintHeader[PCHeader].StoreName;
                        //        var PH_CSH_PATTYPE = response.PrintHeader[PCHeader].PH_CSH_PATTYPE;
                        //        var PH_CSH_PENDINGTOPAY = response.PrintHeader[PCHeader].PH_CSH_PENDINGTOPAY;
                        //        var PatinetAge = response.PrintHeader[PCHeader].PatinetAge;
                        //        var PH_CSH_PHONE = response.PrintHeader[PCHeader].PH_CSH_PHONE;
                        //        var PH_CSH_PATID = response.PrintHeader[PCHeader].PH_CSH_PATID;
                        //        var BillDt = response.PrintHeader[PCHeader].BillDt;
                        //        var IsIntent = response.PrintHeader[PCHeader].IsIntent;
                        //        var UserName = response.PrintHeader[PCHeader].UserName;
                        //        var PH_CSH_Company = response.PrintHeader[PCHeader].PH_CSH_Company;
                        //        var PatientType = $("#lblPatType").text();
                        //        if (response.ClientDetails.length > 0) {
                        //            //Client Deatils
                        //            var ClientName = response.ClientDetails[0].ClientName;
                        //            var Address1 = response.ClientDetails[0].Address1;
                        //            var Address2 = response.ClientDetails[0].Address2;
                        //            var Email = response.ClientDetails[0].Email;
                        //            var PhomeNumber = response.ClientDetails[0].PhomeNumber;
                        //            var GstNo = response.ClientDetails[0].Gst;
                        //            var ARNNo = response.ClientDetails[0].ARNNo;
                        //            var CityName = response.ClientDetails[0].CityName;
                        //            var StateName = response.ClientDetails[0].StateName;
                        //            var CountryName = response.ClientDetails[0].CountryName;
                        //            var BillHeader = response.ClientDetails[0].BillHeader;
                        //            var gstTypes = $('#lblGst').html();

                        //            html += "<hr>";
                        //            html += "<div style='text-align: Center;'>" + ClientName + "</div><br/>";
                        //            html += "<div style='text-align: Center;'>" + Address1 + "</div><br/>";
                        //            html += "<div style='text-align: Center;'>" + Address2 + "</div><br/>";
                        //            if (ARNNo != "" && ARNNo != null) {
                        //                html += "<div style='margin-right:10px;float:left;'>D.L No: " + ARNNo + "</div>";
                        //            }

                        //            if (gstTypes == "Registered") {
                        //                html += "<div style='margin-right:10px;float:right;'>GST No: " + GstNo + "</div><br/>";
                        //            }
                        //            else {
                        //                html += "<div style='margin-right:10px;float:right;'></div><br/>";
                        //            }

                        //            html += "<hr>";
                        //        }
                        //        if (BillHeader == false) {
                        //            html = "";
                        //        }
                        //        //Header
                        //        if (IsIntent == true) {
                        //            html += "<table style='font-family:sans-serif;font-size: 12px;font-weight: 500;'>";
                        //            html += "<tr><td style='width:196px !important;'>Invoice number</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_BILLNO + "</td>";
                        //            html += "<td style='width:196px !important;'>Date</td><td>:</td><td style='width:341px !important;'>" + BillDt + "</td></tr>";
                        //            html += "<tr><td>Name</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATNAME + "</td>";
                        //            html += "<td>Outlet</td><td>:</td><td style='width:341px !important;'>" + Warehouse + "</td></tr>";
                        //            html += "</table>";
                        //        }
                        //        else {
                        //            html += "<table style='font-family:sans-serif;font-size: 12px;font-weight: 500;'>";
                        //            if (response.InvoiceHeader.length > 0) {
                        //                var HIS_BatchID = response.InvoiceHeader[0].HIS_BatchID;
                        //                var BillingDate = response.InvoiceHeader[0].BillingDate;

                        //                html += "<tr><td style='width:196px !important;'>Batch No</td><td>:</td><td style='width:341px !important;'>" + HIS_BatchID + "</td>";
                        //                html += "<td style='width:196px !important;'>Batch Date</td><td>:</td><td style='width:341px !important;'>" + BillingDate + "</td></tr>";

                        //            }
                        //            html += "<tr><td style='width:196px !important;'>Invoice number</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_BILLNO + "</td>";
                        //            html += "<td style='width:196px !important;'>Date</td><td>:</td><td style='width:341px !important;'>" + BillDt + "</td></tr>";
                        //            html += "<tr><td>Patient ID</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATID + "</td>";
                        //            html += "<td>Patient Name:</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATNAME + "</td></tr>";
                        //            html += "<tr><td>Sex/Age:</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATSEX + " / " + PatinetAge + "</td>";
                        //            html += "<td>Patient Type</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATTYPE + "</td></tr>";
                        //            html += "<tr><td>Relation</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_Relation + "</td><td>Outlet</td><td>:</td><td style='width:341px !important;'>" + Warehouse + "</td></tr>";
                        //            if (PH_CSH_Company != "") {
                        //                html += "<tr><td>Company Name</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_Company + "</td>";
                        //                html += "<td>Bill Type</td><td>:</td><td style='width:341px !important;'>Credit Bill</td></tr>";
                        //            }
                        //            html += "</table>";
                        //        }

                        //        //Deatils
                        //        html += "<table border='1' style='font-family:sans-serif;font-size: 12px;font-weight: 500;border-collapse:collapse;width: 100%;'><tr>";
                        //        html += "<td style='width: 53px !important;'>S.no</td>";
                        //        html += "<td style='width: 109px !important;'>Hsn Code</td>";
                        //        html += "<td style='width: 275px !important;'>Particular</td>";
                        //        html += "<td style='width: 140px !important;'>Batch No</td>";
                        //        html += "<td style='width: 53px !important;'>ExpiryDt</td>";
                        //        html += " <td align='right' style='width: 53px !important;'>Qty</td>";
                        //        html += "<td align='right' style='width: 53px !important;'>Rate</td>";
                        //        if (gstTypes == "Registered") {
                        //            html += "<td align='right' style='width: 63px !important;'>Amount</td>";
                        //            html += "<td align='right' style='width: 63px !important;'>GST</td>";
                        //            html += "<td align='right'>SGST</td><td align='right'>CGST</td>";
                        //        }
                        //        html += "<td align='right' style='width: 63px !important;'>Total</td></tr>";
                        //        var Sno = 0;
                        //        if (response.PrintDeatils.length > 0) {
                        //            for (PCDetails = 0; PCDetails < response.PrintDeatils.length; PCDetails++) {
                        //                Sno = Sno + 1;
                        //                var PH_CUR_DRUGBRANDNAME = response.PrintDeatils[PCDetails].PH_CUR_DRUGBRANDNAME;
                        //                var PH_CSHDTL_DRUGBATCHNO = response.PrintDeatils[PCDetails].PH_CSHDTL_DRUGBATCHNO;
                        //                var PH_CSHDTL_DRUGEXPIRYDT = response.PrintDeatils[PCDetails].PH_CSHDTL_DRUGEXPIRYDT;
                        //                var PH_CSHDTL_DRUG_QTY = response.PrintDeatils[PCDetails].PH_CSHDTL_DRUG_QTY;
                        //                var PH_CSHDTL_DRUG_AMTEACH = response.PrintDeatils[PCDetails].PH_CSHDTL_DRUG_AMTEACH;
                        //                var PH_CSHDTL_DRUG_ROWTOTALAMT = response.PrintDeatils[PCDetails].PH_CSHDTL_DRUG_ROWTOTALAMT;
                        //                var PHCSHDTL_DRUG_TAXVALUE = response.PrintDeatils[PCDetails].PHCSHDTL_DRUG_TAXVALUE;
                        //                var PH_CSHDTL_DRUG_NETTAMT = response.PrintDeatils[PCDetails].PH_CSHDTL_DRUG_NETTAMT;
                        //                var Uom = response.PrintDeatils[PCDetails].Uom;
                        //                if (gstTypes == "Registered") {
                        //                    var PH_CSHDTL_DRUG_TAXPERCENT = response.PrintDeatils[PCDetails].PH_CSHDTL_DRUG_TAXPERCENT;
                        //                }
                        //                else {
                        //                    var PH_CSHDTL_DRUG_TAXPERCENT = "";
                        //                }

                        //                var PH_ITEM_HSNCODE = response.PrintDeatils[PCDetails].PH_ITEM_HSNCODE;
                        //                var TaxDivied = parseFloat(PHCSHDTL_DRUG_TAXVALUE).toFixed(2) / 2;
                        //                TaxDivied = TaxDivied.toFixed(2);
                        //                if (PCDetails % 15 == 0 && PCDetails != 0) {
                        //                    html += "</table>";
                        //                    html += "<div style='page-break-after: always;'></div>";

                        //                    //Header
                        //                    html += "<table style='font-family:sans-serif;font-size: 12px;font-weight: 500;'>";
                        //                    html += "<tr><td style='width:196px !important;'>Invoice number</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_BILLNO + "</td>";
                        //                    html += "<td style='width:196px !important;'>Date</td><td>:</td><td style='width:341px !important;'>" + BillDt + "</td></tr>";
                        //                    html += "<tr><td>Patient ID</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATID + "</td>";
                        //                    html += "<td>Patient Name:</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATNAME + "</td></tr>";
                        //                    html += "<tr><td>Sex/Age:</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATSEX + " / " + PatinetAge + "</td>";
                        //                    html += "<td>Patient Type</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_PATTYPE + "</td></tr>";
                        //                    html += "<tr><td>Relation:</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_Relation + "</td><td>Outlet</td><td>:</td><td style='width:341px !important;'>" + Warehouse + "</td></tr>";
                        //                    html += "</table>";
                        //                    //Deatils
                        //                    html += "<table border='1' style='font-family:sans-serif;font-size: 12px;font-weight: 500;border-collapse:collapse;width: 100%;'><tr>";
                        //                    html += "<td style='width: 53px !important;'>S.no</td>";
                        //                    html += "<td style='width: 109px !important;'>Hsn Code</td>";
                        //                    html += "<td style='width: 275px !important;'>Particular</td>";
                        //                    html += "<td style='width: 140px !important;'>Batch No</td>";
                        //                    html += "<td style='width: 53px !important;'>ExpiryDt</td>";
                        //                    html += " <td align='right' style='width: 53px !important;'>Qty</td>";
                        //                    html += "<td align='right' style='width: 53px !important;'>Rate</td>";
                        //                    if (gstTypes == "Registered") {
                        //                        html += "<td align='right' style='width: 63px !important;'>Amount</td>";
                        //                        html += "<td align='right' style='width: 63px !important;'>GST</td>";
                        //                        html += "<td align='right'>SGST</td><td align='right'>CGST</td>";
                        //                    }
                        //                    html += "<td align='right' style='width: 63px !important;'>Total</td></tr>";
                        //                }
                        //                html += "<tr><td style='width: 53px !important;'>" + Sno + "</td>";
                        //                html += "<td style='width: 109px !important;'>" + PH_ITEM_HSNCODE + "</td>";
                        //                html += "<td style='width: 275px !important;'>" + PH_CUR_DRUGBRANDNAME + "</td>";
                        //                html += "<td style='width: 140px !important;'>" + PH_CSHDTL_DRUGBATCHNO + "</td>";
                        //                html += "<td style='width: 53px !important;'>" + PH_CSHDTL_DRUGEXPIRYDT + "</td>";
                        //                html += "<td align='right' style='width: 53px !important;'>" + PH_CSHDTL_DRUG_QTY + "</td>";
                        //                html += "<td align='right' style='width: 53px !important;'>" + PH_CSHDTL_DRUG_AMTEACH.toFixed(2) + "</td>";
                        //                html += "<td align='right' style='width: 63px !important;'>" + PH_CSHDTL_DRUG_ROWTOTALAMT.toFixed(2) + "</td>";
                        //                if (gstTypes == "Registered") {
                        //                    html += "<td align='right' style='width: 63px !important;'>" + PH_CSHDTL_DRUG_TAXPERCENT + " %</td>";
                        //                    html += "<td align='right' style='width: 63px !important;'>" + TaxDivied + "</td>";
                        //                    html += "<td align='right' style='width: 63px !important;'>" + TaxDivied + "</td>";
                        //                    html += "<td align='right' style='width: 63px !important;'>" + PH_CSHDTL_DRUG_NETTAMT.toFixed(2) + "</td>";
                        //                }
                        //                html += "</tr>";
                        //            }
                        //            html += "<tr><td colspan='12' style='height:8px;'></td></tr>";
                        //            if (gstTypes == "Registered") {
                        //                html += "<tr style='font-size: 13px;font-weight: 700;'><td colspan='7'>Total</td><td align='right' style='width: 63px !important;'>" + PH_CSH_TOTAMOUNT.toFixed(2) + "</td>";
                        //            }
                        //            else {
                        //                html += "<tr style='font-size: 13px;font-weight: 700;'><td colspan='6'>Total</td><td align='right' style='width: 63px !important;'>" + PH_CSH_TOTAMOUNT.toFixed(2) + "</td>";
                        //            }
                        //            if (gstTypes == "Registered") {
                        //                html += "<td align='right' style='width: 63px !important;'></td>";
                        //                html += "<td align='right' style='width: 63px !important;'>" + TotalTaxDived + "</td>";
                        //                html += "<td align='right' style='width: 63px !important;'>" + TotalTaxDived + "</td>";
                        //            }
                        //            html += "<td align='right' style='width: 63px !important;'>" + PH_CSH_NETTAMOUNT + "</td>";
                        //            html += "</tr>";
                        //        }
                        //        html += "</table>";
                        //        //Amount Details
                        //        html += "<table style='font-family:sans-serif;font-weight: 700;font-size: 16px;'><tr>";
                        //        html += "<td style='width: 53px !important;'></td><td style='width: 109px !important;'></td><td style='width: 275px !important;'></td><td style='width: 100px !important;'></td>";
                        //        html += "<td style='width: 53px !important;'></td><td style='width: 53px !important;'></td><td style='width: 63px !important;'></td>";
                        //        html += "<td style='width: 53px !important;'></td><td>Round off:</td><td align='right' style='width: 53px !important;'>" + PH_CSH_ROUNDOFF + "</td></tr>";
                        //        html += "<tr style='font-size:16px !important;'><td colspan='8'></td><td style='width: 188px !important;'>Net Total:</td><td align='right' style='width: 53px !important;'>" + PH_CSH_NETTAMOUNT + "</td></tr>";
                        //        if (PH_CSH_Company == "" && PatientType != "IP") {
                        //            html += "<tr style='font-size:16px !important;'><td colspan='8'></td><td style='width: 188px !important;'>Paid:</td><td align='right' style='width: 53px !important;'>" + PH_CSH_CASHRECIVEDAMT + "</td></tr>";

                        //            if (PH_CSH_PENDINGTOPAY != "" && PH_CSH_PENDINGTOPAY != 0) {
                        //                html += "<tr style='font-size:16px !important;'><td colspan='8'></td><td style='width: 188px !important;'>Due:</td><td align='right' style='width: 53px !important;'>" + PH_CSH_PENDINGTOPAY.toFixed(2) + "</td></tr>";
                        //            }
                        //        }

                        //        // html += "<tr><td></td><td style='width:17%;'>Prepared by :</td><td >" + UserName + "</td></tr>";
                        //        html += "<tr></tr><br/><br/><tr><td colspan='6'></td><td colspan='3'>PHARMACIST SIGNATURE</td></tr></table>";
                        //    }
                        //}

                        html += "";

                    }
                    var a = document.createElement('a');
                    var data_type = 'data:application/vnd.ms-excel';
                    var filename = "CompanyClaimExport";
                    a.href = data_type + ', ' + encodeURIComponent(html);
                    a.download = filename + '.xls';
                    a.click();
                },
                complete: function () { $("#loading").css("display", "none"); }
            });
        }
        var tab_text = "<table border='2px'><tr>";

    }
    catch (e) {
        alert('No Data Found');
    }

}
