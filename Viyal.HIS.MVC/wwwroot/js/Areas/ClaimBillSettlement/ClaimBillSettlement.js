
function isNumberKey(evt) {
        var charCode = (evt.which) ? evt.which : event.keyCode
        if (charCode > 32 && (charCode < 48 || charCode > 57) || (charCode == 32))

    return false;

    return true;
    }
function ClaimSearchCompany() {
        $("#txtClaimSearchCompany").autocomplete({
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
                $("#txtClaimSearchCompany").val(ui.item.label);
                $("#txtClaimSearchCompanyId").val(ui.item.value);
                GetCompanyInvoiceDueByID();
            },
            minLength: 0
        });
    $(".PackType").autocomplete("option", "appendTo", ".eventInsForm");
    }
function GetCompanyInvoiceDueByID() {
    $("#btnClaimBillDetSave").hide();
    var from = $('#txtClaimFromDate').val();
    var To = $('#txtClaimTodate').val();
    var CompanyId = $('#txtClaimSearchCompanyId').val();
    if (CompanyId != "") {
        CompanyId = parseFloat(CompanyId);

        $.ajax({
            url: rootUrl + "/api/GroupApi/GetCompanyInvoiceDueByID",
            type: "GET",
            data: {
                CompanyID: CompanyId,
                FromDate: from,
                ToDate: To
            },
            dataType: "json",
            success: function (response) {
                var combinedData = response.Header.concat(response.BillingHeader);
                combinedData.sort(function (a, b) {
                    if (a.HIS_BatchID === b.HIS_BatchID) {
                        return new Date(a.HIS_CreateDt) - new Date(b.HIS_CreateDt);
                    }
                    return a.HIS_BatchID.localeCompare(b.HIS_BatchID);
                });

                var html = "";
                var bindhtml = "";
                var Sno = 0;
                bindhtml += "<option value='Cash'>Cash</option>";
                bindhtml += "<option value='Credit Card' >Credit Card</option>";
                bindhtml += "<option value='Debit Card' >Debit Card</option>";
                bindhtml += "<option value='Bank' >Bank</option>";
                bindhtml += "<option value='Cheque' >Cheque</option>";
                $("#tblClaimBillDue tbody").empty();

                if (combinedData.length > 0) {
                    for (var i = 0; i < combinedData.length; i++) {
                        Sno++;
                        var HIS_BatchID = combinedData[i].HIS_BatchID;
                        var GroupName = combinedData[i].GroupName;
                        var HIS_TotalValue = parseFloat(combinedData[i].HIS_TotalValue);
                        // HIS_TotalValue = Math.round(HIS_TotalValue);
                        var HIS_CreateDt = combinedData[i].HIS_CreateDt;
                        var HIS_CurrentPendingAmt = parseFloat(combinedData[i].HIS_CurrentPendingAmt);
                        // *** changed
                        var CurrentDate = combinedData[i].CurrentDate;
                        var HIS_TransID = combinedData[i].HIS_TransID;
                        var HIS_ClaimType = combinedData[i].HIS_ClaimType;
                        var HIS_ClaimPending = parseFloat(combinedData[i].HIS_ClaimPendingAmt); // *** changed
                        var Status = "";
                        if (HIS_TotalValue === HIS_CurrentPendingAmt)
                            Status = "Not Settled";
                        else if (HIS_CurrentPendingAmt === 0)
                            Status = "Settled";
                        else
                            Status = "Partially Settled";
                        //else if (HIS_TotalValue !== HIS_CurrentPendingAmt)
                        //    Status = "Partially Settled";
                        var HIS_ClaimDeduction = combinedData[i].HIS_ClaimDeduction;
                        var HIS_ClaimWriteoff = combinedData[i].HIS_ClaimWriteoff;
                        var ReceviedAmt = HIS_TotalValue - HIS_CurrentPendingAmt;
                        var HIS_ReceiveClaimDate = combinedData[i].HIS_ReceiveClaimDate;
                        var HIS_TransReferenceNo = combinedData[i].HIS_TransReferenceNo;
                        var HIS_ClaimTransType = combinedData[i].HIS_ClaimTransType;
                        var BatchClinicID = combinedData[i].ClinicID;
                        var UserClinicId = response.ClinicID;

                        html += "<tr>";
                        if (HIS_ClaimType === 'Corporate') {
                            html += " <td></td > ";
                        }
                          else {
                        html += "<td><input type='image' style='width:32px;height:32px;' src='" + rootUrl + "/Images/details_open.png' onclick='javascript:return CheckClaimbillListSelect(this)'></td>";
                        }                       
                        html += "<td>" + Sno + "</td>"; //1
                        html += "<td style='display:none;'>" + GroupName + "</td>"; //2
                        html += "<td>" + HIS_BatchID + "</td>"; //3
                        html += "<td>" + HIS_CreateDt + "<br /><span style='color:red'>" + HIS_ClaimType + "</span></td>"; //4
                        html += "<td>" + HIS_TotalValue + "</td>"; //5
                        html += "<td class='DueCell'>" + HIS_CurrentPendingAmt + "</td>"; //6

                        if (HIS_CurrentPendingAmt === 0) {
                            html += "<td ><input class='CollectCell form-control' value='" + combinedData[i].HIS_ReceiveClaimAmt +
                                "' disabled  style='width: 100px;' type=\"Text\" onkeypress='return isNumberAndDecimal(this,event)' onchange='DueAmountChecking(this);'></td>"; //7
                            html += "<td ><input value='" + HIS_ClaimDeduction +
                                "' disabled class='form-control' type=\"Text\"style='width: 100px;' onkeypress='return isNumberAndDecimal(this,event)' onchange='TDSChanging(this);'></td>"; //8
                            html += "<td ><input value='" + HIS_ClaimWriteoff +
                                "' disabled class='form-control' type=\"Text\" style='width: 100px;'onkeypress='return isNumberAndDecimal(this,event)' onchange='WriteOffChanges(this);'></td>"; //9
                            html += "<td >0</td>"; //10  HIS_ClaimPending
                            html +=
                                "<td><input type=\"date\" disabled class='form-control' style='width: 140px;' data-date-format='DD/MM/YYYY' disabled value='" +
                                HIS_ReceiveClaimDate + "' max='" + CurrentDate + "'></td>"; //11
                            var DropdownOptions = SelectedTransValue(HIS_ClaimTransType);
                            html += "<td><select id='ddlRefDoctor' disabled class='form-control' style='width: 100px;'>" +
                                DropdownOptions + "</select></td>"; //12
                            html += "<td><input value='" + HIS_TransReferenceNo +
                                "' disabled class='form-control' style='width: 100px;' type=\"Text\"></td>"; //13
                            html += "<td style='display:none;'>" + HIS_TransID + "</td>"; //14
                            if (BatchClinicID == UserClinicId)
                                html += "<td>" + Status + "</td>"; //15
                            else
                                html += "<td>" + Status + "</td>"; //16
                            html += "<td style='display:none;'>" + HIS_ClaimType + "</td>"; //17
                            html += "<td style='display:none;'>" + UserClinicId + "</td>"; //18
                            html += "<td style='display:none;'>" + BatchClinicID + "</td>"; //19
                            html +=
                                "<td><input type='image' src='/images/print.png' style='width:32px;' title='print' onclick='return ClaimBatchPrint(this)'></td>"; //20
                            html += "</tr>";
                        }
                        else if (HIS_CurrentPendingAmt !== HIS_TotalValue) {
                            html += "<td ><input class='CollectCell form-control'  value='' disabled  style='width: 100px;' type=\"Text\" onkeypress='return isNumberAndDecimal(this,event)' onchange='DueAmountChecking(this);'></td>"; //7
                            html += "<td ><input value='' disabled class='form-control' type=\"Text\"style='width: 100px;' onkeypress='return isNumberAndDecimal(this,event)' onchange='TDSChanging(this);'></td>"; //8
                            html += "<td ><input value='' disabled class='form-control' type=\"Text\" style='width: 100px;'onkeypress='return isNumberAndDecimal(this,event)' onchange='WriteOffChanges(this);'></td>"; //9
                            html += "<td ></td>"; //10  HIS_ClaimPending
                            html +=
                                "<td><input type=\"date\" disabled class='form-control' style='width: 140px;' data-date-format='DD/MM/YYYY' disabled value='" +
                                HIS_ReceiveClaimDate + "' max='" + CurrentDate + "'></td>"; //11
                            var DropdownOptions = SelectedTransValue(HIS_ClaimTransType);
                            html += "<td><select id='ddlRefDoctor' disabled class='form-control' style='width: 100px;'>" +
                                DropdownOptions + "</select></td>"; //12
                            html += "<td><input value='" + HIS_TransReferenceNo +
                                "' disabled class='form-control' style='width: 100px;' type=\"Text\"></td>"; //13
                            html += "<td style='display:none;'>" + HIS_TransID + "</td>"; //14
                            if (BatchClinicID == UserClinicId)
                                html += "<td>" + Status + "</td>"; //15
                            else
                                html += "<td>" + Status + "</td>"; //16
                            html += "<td style='display:none;'>" + HIS_ClaimType + "</td>"; //17
                            html += "<td style='display:none;'>" + UserClinicId + "</td>"; //18
                            html += "<td style='display:none;'>" + BatchClinicID + "</td>"; //19
                            html +=
                                "<td><input type='image' src='/images/print.png' style='width:32px;' title='print' onclick='return ClaimBatchPrint(this)'></td>"; //20
                            html += "</tr>";
                        }
                        else {
                            if (BatchClinicID == UserClinicId) {
                                html +=
                                    "<td><input class='CollectCell form-control'  value=''  style='width: 100px;' type=\"Text\" onkeypress='return isNumberAndDecimal(this,event)' onchange='DueAmountChecking(this);'></td>"; //7
                                html +=
                                    "<td><input value='' class='form-control' type=\"Text\" style='width: 100px;' onkeypress='return isNumberAndDecimal(this,event)' onchange='TDSChanging(this);'></td>"; //8
                                html +=
                                    "<td><input value='' class='form-control' style='width: 100px;' type=\"Text\" onkeypress='return isNumberAndDecimal(this,event)' onchange='WriteOffChanges(this);'></td>"; //9
                                html += "<td></td>"; //10
                                html +=
                                    "<td><input type=\"date\"class='form-control' style='width: 140px;' data-date-format='DD/MM/YYYY' value='" +
                                    CurrentDate + "' max='" + CurrentDate + "'></td>"; //11

                                html += "<td><select id='ddlRefDoctor' class='form-control' style='width: 100px;'>" + bindhtml +
                                    "</select></td>"; //12
                                html += "<td><input value=''class='form-control' style='width: 100px;' type=\"Text\"></td>"; //13

                                html += "<td style='display:none;'>" + HIS_TransID + "</td>"; //14

                                html += "<td>" + Status + "</td>"; //15
                                html += "<td style='display:none;'>" + HIS_ClaimType + "</td>"; //16
                                html += "<td style='display:none;'>" + UserClinicId + "</td>"; //17
                                html += "<td style='display:none;'>" + BatchClinicID + "</td>"; //18
                                if (Status == "Not Settled") {
                                    html += "<td></td>";
                                } else {
                                    html +=
                                        "<td><input type='image' src='/images/print.png'  style='width:32px;' title='print'onclick='ClaimBatchPrint(this)'></td>"; //15
                                }
                                html += "</tr>";
                                $("#btnClaimBillSave").show();
                                $("#btnClaimBillDetSave").hide();
                            } else {
                                //html +=
                                //    "<td ><input class='CollectCell form-control'  disabled  value=''   style='width: 100px;' type=\"Text\" onkeypress='return isNumberAndDecimal(this,event)' onchange='DueAmountChecking(this);'></td>"; //7
                                //html +=
                                //    "<td ><input value=''  disabled class='form-control' style='width: 100px;' type=\"Text\" onkeypress='return isNumberAndDecimal(this,event)' onchange='TDSChanging(this);'></td>"; //8
                                //html +=
                                //    "<td ><input value=''  disabled class='form-control' style='width: 100px;' type=\"Text\" onkeypress='return isNumberAndDecimal(this,event)' onchange='WriteOffChanges(this);'></td>"; //9
                                //html += "<td ></td>"; //10
                                //html +=
                                //    "<td><input type=\"date\" class='form-control' style='width: 140px;' data-date-format='DD/MM/YYYY' value='" +
                                //    CurrentDate + "' max='" + CurrentDate + "'></td>"; //11
                                //html += "<td><select id='ddlRefDoctor' class='form-control'>" + bindhtml + "</select></td>"; //12
                                //html += "<td><input value='' class='form-control' style='width: 100px;' type=\"Text\"></td>"; //13
                                //html += "<td style='display:none;'>" + HIS_TransID + "</td>"; //14
                                //html += "<td>" + combinedData[i].ClinicName + "</td>"; //15
                                //html += "<td style='display:none;'>" + HIS_ClaimType + "</td>"; //16
                                //html += "<td style='display:none;'>" + UserClinicId + "</td>"; //17
                                //html += "<td style='display:none;'>" + BatchClinicID + "</td>"; //18
                                html += "<td ><input class='CollectCell form-control' value='" + combinedData[i].HIS_ReceiveClaimAmt +
                                    "' disabled  style='width: 100px;' type=\"Text\" onkeypress='return isNumberAndDecimal(this,event)' onchange='DueAmountChecking(this);'></td>"; //7
                                html += "<td ><input value='" + HIS_ClaimDeduction +
                                    "' disabled class='form-control' type=\"Text\"style='width: 100px;' onkeypress='return isNumberAndDecimal(this,event)' onchange='TDSChanging(this);'></td>"; //8
                                html += "<td ><input value='" + HIS_ClaimWriteoff +
                                    "' disabled class='form-control' type=\"Text\" style='width: 100px;'onkeypress='return isNumberAndDecimal(this,event)' onchange='WriteOffChanges(this);'></td>"; //9
                                html += "<td >0</td>"; //10  HIS_ClaimPending
                                html +=
                                    "<td><input type=\"date\" disabled class='form-control' style='width: 140px;' data-date-format='DD/MM/YYYY' disabled value='" +
                                    HIS_ReceiveClaimDate + "' max='" + CurrentDate + "'></td>"; //11
                                var DropdownOptions = SelectedTransValue(HIS_ClaimTransType);
                                html += "<td><select id='ddlRefDoctor' disabled class='form-control' style='width: 100px;'>" +
                                    DropdownOptions + "</select></td>"; //12
                                html += "<td><input value='" + HIS_TransReferenceNo +
                                    "' disabled class='form-control' style='width: 100px;' type=\"Text\"></td>"; //13
                                html += "<td style='display:none;'>" + HIS_TransID + "</td>"; //14
                                if (BatchClinicID == UserClinicId)
                                    html += "<td>" + Status + "</td>"; //15
                                else
                                    html += "<td>" + Status + "</td>"; //16
                                html += "<td style='display:none;'>" + HIS_ClaimType + "</td>"; //17
                                html += "<td style='display:none;'>" + UserClinicId + "</td>"; //18
                                html += "<td style='display:none;'>" + BatchClinicID + "</td>"; //19
                                if (Status == "Not Settled") {
                                    html += "<td></td>";
                                } else {
                                    html +=
                                        "<td><input type='image' src='/images/print.png' style='width:32px;' title='print' onclick='ClaimBatchPrint(this)'></td>"; //19
                                }
                                html += "</tr>";
                                $("#btnClaimBillSave").hide();
                            }
                        }
                    }
                    $("#tblClaimBillDue tbody").append(html);
                    var priceCells = document.getElementsByClassName(
                        "DueCell"); //returns a list with all the elements that have class 'priceCell'
                    var Subtotal = 0;
                    //loop over the cells array and add to total price
                    for (var i = 0; i < priceCells.length; i++) {
                        var thisPrice = parseFloat(priceCells[i].innerHTML); //get inner text of this cell in number format
                        Subtotal = Subtotal + thisPrice;
                    }
                    Subtotal = Subtotal.toFixed(2);
                    $("#lblTotalClaimBillDue").text("Total Due Amount " + Subtotal);
                    //$("#txtClaimFromDate").val(combinedData[0].HIS_CreateDt);
                    var latestDate = moment(combinedData[0].HIS_CreateDt, "DD/MM/YYYY").toDate();
                    var formattedDate = moment(latestDate).format("DD/MM/YYYY");
                    $("#txtClaimFromDate").val(formattedDate);
                } else {
                    html += "<tr>";
                    html += "<td style='text-align:center;' colspan='12'>No Records Found</td>";
                    html += "</tr>";
                    $("#tblClaimBillDue tbody").append(html);
                }
            }
        });
    }
}

function CheckClaimbillListSelect(SelectedRow) {
    var row = SelectedRow.parentNode.parentNode;
    var myrow = SelectedRow.parentNode.parentNode;
    var rowIndex = row.rowIndex - 1;
    var Batch = row.cells[3].innerHTML;
    var ClinicId = row.cells[17].innerHTML;
    var BatchClinicID = row.cells[18].innerHTML;
    var HIS_TotalValue = row.cells[5].innerHTML;
    var HIS_CurrentPendingAmt = row.cells[6].innerHTML;
    if (HIS_TotalValue == HIS_CurrentPendingAmt) {
        row.cells[7].getElementsByTagName("input")[0].value = "";
        row.cells[8].getElementsByTagName("input")[0].value = "";
        row.cells[9].getElementsByTagName("input")[0].value = "";
        row.cells[10].innerHTML = HIS_TotalValue;
    }
    var className = myrow.cells[0].getElementsByTagName("input")[0].className;
    if (className === "shown") {
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('src', '../Images/details_open.png');
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('class', 'abc');
        $('#tblClaimBillDue > tbody > tr').eq(rowIndex).next().remove();
    }
    else {
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('src', '../Images/details_close.png');
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('class', 'shown');

        var arg = Batch;
        $.ajax({
            url: rootUrl + "/api/GroupApi/GetCompanyclaimInvoiceDueByID/?Batch=" + arg + "&ClinicId=" + ClinicId + "",
            type: 'Get',
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                var html = "";
                var bindhtml = "";
                var Sno = 0;
                bindhtml += "<option value='Cash'>Cash</option>";
                bindhtml += "<option value='Credit Card' >Credit Card</option>";
                bindhtml += "<option value='Debit Card' >Debit Card</option>";
                bindhtml += "<option value='Bank' >Bank</option>";
                bindhtml += "<option value='Cheque' >Cheque</option>";
                if (response.length > 0) {
                    var sno = 0;
                    var html = "";
                    html += "<table id='tblinnerview' class='table'>";
                    html += "<thead style='background-color:#96c1da;color:black;'><tr>";
                    html += "<td>SNo</td><td>Service NO</td><td>Patient ID</td><td>Service Date</td><td>Amount</td><td>Clinic</td><td>Due</td><td>Collected</td><td>TDS</td><td>Write</td><td>Balance</td><td>Collected Date</td><td>Transction</td><td>Referance</td><td>Status</td></tr ></thead > ";                  
                    for (var i = 0; i < response.length; i++) {
                        var ReceviedAmt = response[i].HIS_BillAMT - response[i].HIS_CurrentPendingAmt;
                        var Status = "";
                        if (response[i].HIS_BillAMT === response[i].HIS_CurrentPendingAmt)
                            Status = "Not Settled";
                        else if (response[i].HIS_CurrentPendingAmt === 0)
                            Status = "Settled";
                        else
                            Status = "Partially Settled";    
                            sno = i + 1;
                        html += "<tr>";
                        html += "<td style='text-align:left';>" + sno + "</td>";//0
                        html += "<td style='text-align:left;display:none;';>" + response[i].HIS_BillNO + "</td>";//1
                        html += "<td style='text-align:left';>" + response[i].PatOrderID + "</td>";//2
                        html += "<td style='text-align:left';>" + response[i].HIS_PatientID + "</td>";//3
                        html += "<td style='text-align:left';>" + response[i].HIS_CreateDt + "</td>";//4
                        html += "<td style='text-align:right';>" + response[i].HIS_BillAMT + "</td>";//5
                        html += "<td>" + response[i].ClinicName + "</td>"; //6
                        html += "<td>" + response[i].HIS_CurrentPendingAmt + "</td>";//7                     
                        if (response[i].HIS_CurrentPendingAmt === 0) {
                            html += "<td ><input class='CollectCell form-control'  value='" + response[i].HIS_ReceiveClaimAmt +
                                "' disabled  style='width: 100px;' type=\"Text\" onkeypress='return isNumberAndDecimal(this,event)' onchange='DueClaimbillAmountChecking(this);'></td>"; //8
                            html += "<td ><input value='" + response[i].HIS_ClaimDeduction +
                                "' disabled class='form-control' type=\"Text\"style='width: 100px;' onkeypress='return isNumberAndDecimal(this,event)' onchange='TDSClaimbillChanging(this);'></td>"; //9
                            html += "<td ><input value='" + response[i].HIS_ClaimWriteoff +
                                "' disabled class='form-control' type=\"Text\" style='width: 100px;'onkeypress='return isNumberAndDecimal(this,event)' onchange='WriteOffClaimbillChanges(this);'></td>"; //10
                            html += "<td >0</td>"; //11  HIS_ClaimPending
                            html +=
                                "<td><input type=\"date\" disabled class='form-control' style='width: 140px;' data-date-format='DD/MM/YYYY' disabled value='" +
                                response[i].HIS_ReceiveClaimDate + "' max='" + response[i].CurrentDate + "'></td>";//12
                            var DropdownOptions = SelectedTransValue(response[i].HIS_ClaimTransType);
                            html += "<td><select id='ddlRefDoctor' disabled class='form-control' style='width: 100px;'>" +
                                DropdownOptions + "</select></td>"; //13
                            html += "<td><input value='" + response[i].HIS_TransReferenceNo +
                                "' disabled class='form-control' style='width: 100px;' type=\"Text\"></td>"; //14                                         
                            html += "<td>" + Status + "</td>"; //15
                            html += "<td style='display:none;'>" + response[i].HIS_BatchID + "</td>"; //16
                            html += "<td style='display:none;'>" + response[i].HIS_ClaimType + "</td>"; //17
                            html += "<td style='display:none;'>" + response[i].HIS_TransID + "</td>"; //18
                        }
                        else {
                            if (BatchClinicID == ClinicId) {
                                html +=
                                    "<td><input class='CollectCell form-control'  value=''  style='width: 100px;' type=\"Text\" onkeypress='return isNumberAndDecimal(this,event)' onchange='DueClaimbillAmountChecking(this);'></td>"; //8
                                html +=
                                    "<td><input value='' class='form-control' type=\"Text\" style='width: 100px;' onkeypress='return isNumberAndDecimal(this,event)' onchange='TDSClaimbillChanging(this);'></td>"; //9
                                html +=
                                    "<td><input value='' class='form-control' style='width: 100px;' type=\"Text\" onkeypress='return isNumberAndDecimal(this,event)' onchange='WriteOffClaimbillChanges(this);'></td>"; //10
                                html += "<td></td>"; //11
                                html +=
                                    "<td><input type=\"date\"class='form-control' style='width: 140px;' data-date-format='DD/MM/YYYY' value='" +
                                    response[i].CurrentDate + "' max='" + response[i].CurrentDate + "'></td>"; //12 
                                html += "<td><select id='ddlRefDoctor' class='form-control' style='width: 100px;'>" + bindhtml +
                                    "</select></td>"; //13
                                html += "<td><input value=''class='form-control' style='width: 100px;' type=\"Text\"></td>"; //14                        
                                html += "<td>" + Status + "</td>"; //15                            
                                html += "<td style='display:none;'>" + response[i].HIS_BatchID + "</td>"; //16
                                html += "<td style='display:none;'>" + response[i].HIS_ClaimType + "</td>"; //17
                                html += "<td style='display:none;'>" + response[i].HIS_TransID + "</td>"; //18

                                html += "</tr>";
                                $("#btnClaimBillSave").hide();
                                $("#btnClaimBillDetSave").show();
                            }
                            else {
                                html += "<td ><input class='CollectCell form-control'  value='" + response[i].HIS_ReceiveClaimAmt +
                                    "' disabled  style='width: 100px;' type=\"Text\" onkeypress='return isNumberAndDecimal(this,event)' onchange='DueClaimbillAmountChecking(this);'></td>"; //8
                                html += "<td ><input value='" + response[i].HIS_ClaimDeduction +
                                    "' disabled class='form-control' type=\"Text\"style='width: 100px;' onkeypress='return isNumberAndDecimal(this,event)' onchange='TDSClaimbillChanging(this);'></td>"; //9
                                html += "<td ><input value='" + response[i].HIS_ClaimWriteoff +
                                    "' disabled class='form-control' type=\"Text\" style='width: 100px;'onkeypress='return isNumberAndDecimal(this,event)' onchange='WriteOffClaimbillChanges(this);'></td>"; //10
                                html += "<td ></td>"; //11  HIS_ClaimPending
                                html +=
                                    "<td><input type=\"date\" disabled class='form-control' style='width: 140px;' data-date-format='DD/MM/YYYY' disabled value='" +
                                    response[i].HIS_ReceiveClaimDate + "' max='" + response[i].CurrentDate + "'></td>";//12
                                var DropdownOptions = SelectedTransValue(response[i].HIS_ClaimTransType);
                                html += "<td><select id='ddlRefDoctor' disabled class='form-control' style='width: 100px;'>" +
                                    DropdownOptions + "</select></td>"; //13
                                html += "<td><input value='" + response[i].HIS_TransReferenceNo +
                                    "' disabled class='form-control' style='width: 100px;' type=\"Text\"></td>"; //14                                         
                                html += "<td>" + Status + "</td>"; //15
                                html += "<td style='display:none;'>" + response[i].HIS_BatchID + "</td>"; //16
                                html += "<td style='display:none;'>" + response[i].HIS_ClaimType + "</td>"; //17
                                html += "<td style='display:none;'>" + response[i].HIS_TransID + "</td>"; //18

                                html += "</tr>";
                                $("#btnClaimBillSave").hide();
                            }
                        }
                                                   
                        html += "</tr>";
                    }
                    html += "<table>";
                    var newRow = $('<tr><td></td><td colspan="15">' + html + '</td></tr>');
                    $('#tblClaimBillDue > tbody > tr').eq(rowIndex).after(newRow);
                }
                else {
                    var newRow = $('<tr><td></td><td colspan="10">No Data Found</td></tr>');
                    $('#tblClaimBillDue > tbody > tr').eq(rowIndex).after(newRow);
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    return false;
}

function ClaimBatchPrint(selectedrow) {
    try {
        var row = selectedrow.parentNode.parentNode;
        var BatchID = row.cells[3].innerHTML;

        $.ajax({
            url: rootUrl + "/api/GroupApi/GetClaimSettlementPrintDetailsByBatchNo",
            type: 'get',
            contentType: "application/json",
            data: {
                BatchNo: BatchID
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                var html = "";
                var MainHeader = "";
                var Sno = 0;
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
                    var Pin = response.Hospital[0].Pin;// suren
                    var HospitalLandlineNo = response.Hospital[0].HospitalLandlineNo; // suren 
                    var HospitalLandlineNo1 = response.Hospital[0].HospitalLandlineNo1; // suren 
                    html += "<table style='width:100%;'>";
                    html += "<tr>";
                    html += "<td style='width:76%'>";


                    MainHeader += "<table style='width:100%;'>";
                    MainHeader += "<tr>";
                    //MainHeader += "<td style = 'width:20%'>";
                    //MainHeader += "<table> ";
                    //MainHeader += "<tr>";
                    //MainHeader += "<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + HospitalLogoUrl + "' width='90%' style='margin-left: 25px;'></td>";
                    //MainHeader += "</tr>";
                    //MainHeader += "</table>";
                    //MainHeader += "</td>";
                    MainHeader += "<td style='width:100%'>";
                    MainHeader += "<table style='width:100%;'> ";
                    MainHeader += "<tr>";
                    MainHeader += "<td style='text-align:left;font-size:20px;width:100%;'>" + HospitalName + "</td>";
                    MainHeader += "</tr>";
                    MainHeader += "<tr>";
                    MainHeader += "<td style='text-align:left;font-size:15px;width:100%;'>" + HospitalAddress + "</td>";
                    MainHeader += "</tr>";

                    MainHeader += "<tr>";
                    MainHeader += "<td style='text-align:left;font-size:15px;width:100%;'>" + HospitalAddress1 + "," + HospitalAddress2 + "</td>";
                    MainHeader += "</tr>";
                    if (City != "" || Pin != "") {
                        MainHeader += "<tr>";
                        if (Pin != "" && City != "") {
                            MainHeader += "<td style='text-align:left;font-size:15px;width:100%;'>" + City + "-" + Pin + "</td> ";
                        }
                        MainHeader += "</tr>";
                    }

                    MainHeader += "<tr>";
                    MainHeader += "<td style='text-align:left;font-size:15px;width:100%;'>Tel: " + HospitalLandlineNo + "," + HospitalLandlineNo1  + "</td>";
                    MainHeader += "</tr>";

                    if (HospitalMobileNo != "")
                    {
                        MainHeader += "<tr>";
                        MainHeader += "<td style='text-align:left;font-size:15px;width:100%;'>Mobile: " + HospitalMobileNo + "</td>";
                        MainHeader += "</tr>";
                    }
                   

                    if (HospitalEmail != "") {
                        MainHeader += "<tr>";
                        MainHeader += "<td style='text-align:left;font-size:15px;width:100%;'>";
                        MainHeader += HospitalEmail;
                        MainHeader += "</td>";
                        MainHeader += "</tr>";
                    }
                    if (HospitalWebsite != "") {
                        MainHeader += "<tr>";
                        MainHeader += "<td style='text-align:left;font-size:15px;width:100%;'>";
                        MainHeader += HospitalWebsite;
                        MainHeader += "</td>";
                        MainHeader += "</tr>";
                    }

                    MainHeader += "</table>";
                    MainHeader += "</td>";
                    MainHeader += "</tr>";

                    MainHeader += "</table>";
                    html += MainHeader;

                    html += "</td>";
                    html += "<td style='width:50%'>";
                    if (response.GroupMaster.length > 0) {
                        var GroupId = response.GroupMaster[0].GroupId;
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
                        var GroupPincode = response.GroupMaster[0].GroupPincode;// suren 

                        html += "<table style='width:100%;'>";
                        html += "<tr>";
                        html += "<td style='text-align:left;font-size:20px;width:100%;'>" + GroupName + "</td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td style='text-align:left;font-size:15px;width:100%;'>" + GroupAddress1 + "</td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td style='text-align:left;font-size:15px;width:100%;'>" + GroupAddress2 + "</td>";
                        html += "</tr>";
                        html += "<tr>";
                        html += "<td style='text-align:left;font-size:15px;width:100%;'>" + GroupCity + "-" + GroupPincode + "</td>";
                        html += "</tr>";

                        if (GroupGST != "" && GroupGST != null) {
                            html += "<tr>";
                            html += "<td style='text-align:left;font-size:15px;width:100%;'>GST: " + GroupGST + "</td>";
                            html += "</tr>";
                        }
                        if (response.InvoiceHeader.length > 0) {
                            var BatchDate = response.InvoiceHeader[0].HIS_CreateDt;
                            html += "<tr>";
                            html += "<td style='text-align:left;font-size:15px;width:100%;'>Batch ID:" + BatchID  + "</td>"; // suren 


                            html += "</tr>";
                        }


                        if (response.InvoiceHeader.length > 0) {
                            var BatchDate = response.InvoiceHeader[0].HIS_CreateDt;
                            html += "<tr>";
                            html += "<td style='text-align:left;font-size:15px;width:100%;'>Batch Date:" + BatchDate + "</td>"; // suren 


                            html += "</tr>";
                        }




                        //     if (response.InvoiceHeader.length > 0) {
                        //    var BatchDate = response.InvoiceHeader[0].HIS_CreateDt;
                        //        html += "</tr>";
                        //        html += "<td style='text-align:left;font-size:15px;width:100%;'>Batch Date:" + BatchDate + "</td>";
                        //}


                        //if (GroupPhone != "" && GroupPhone != null) {
                        //    html += "<tr>";
                        //    html += "<td style='text-align:center;font-size:15px;width:100%;'>Phone: " + GroupPhone + "</td>";
                        //    html += "</tr>";
                        //}
                        //if (GroupEmailId != "" && GroupEmailId != null) {
                        //    html += "<tr>";
                        //    html += "<td style='text-align:center;font-size:15px;width:100%;'>Email: " + GroupEmailId + "</td>";
                        //    html += "</tr>";
                        //}// suren 


                        html += "</table>";
                    }
                    html += "</td>";
                    html += "</tr>";

                    //html += "<tr>";
                    //html += "<td style='font-size:14px;'>Batch ID:" + BatchID + "</td>";
                    //if (response.InvoiceHeader.length > 0) {
                    //    var BatchDate = response.InvoiceHeader[0].HIS_CreateDt;
                    //    html += "<td style='font-size:14px;'>Batch Date:" + BatchDate + "</td>";
                    //}
                    //else {
                    //    html += "<td></td>";
                    //}
                    //html += "</tr>";
                    html += "<tr>";
                    html += "<td colspan='5' style='font-weight: bold;border-top: solid 1px black;'></td>";
                    html += "</tr>";
                    html += "</table>";

                    if (response.InvoiceHeader.length > 0) {
                        var InvoiceHeader = response.InvoiceHeader;

                        html += "<table border='1' style='font-size:14px;font-weight:bold;border-collapse:collapse;width:100%;'>";
                        html += "<tr>";
                        html += "<td style='text-align:center;'>S.No</th>";
                        html += "<td style='text-align:center;'>Batch Value</th>";
                        html += "<td style='text-align:center;'>Collected Date</th>";
                        // html += "<td style='text-align:right;'>Collected Value</th>"; // suren 
                        html += "<td style='text-align:center;'>Collected Value</th>";
                        html += "<td style='text-align:center;'>TDS</th>";
                        html += "<td style='text-align:center;'>Write Off</th>";
                        html += "<td style='text-align:center;'>Balance</th>";
                        html += "<td style='text-align:center;'>Type</th>";
                        html += "<td style='text-align:center;'>Referance</th>";
                        html += "<td style='text-align:center;'>User</th>";
                        html += "</tr>";

                        for (PCHeader = 0; PCHeader < InvoiceHeader.length; PCHeader++) {
                            Sno = PCHeader + 1;
                            var HIS_BatchID = InvoiceHeader[PCHeader].HIS_BatchID;
                            var HIS_TotalValue = parseFloat(InvoiceHeader[PCHeader].HIS_TotalValue);
                            var HIS_CreateDt = InvoiceHeader[PCHeader].HIS_CreateDt;
                            var HIS_CurrentPendingAmt = parseFloat(InvoiceHeader[PCHeader].HIS_CurrentPendingAmt);
                            var CurrentDate = InvoiceHeader[PCHeader].CurrentDate;
                            var HIS_TransID = InvoiceHeader[PCHeader].HIS_TransID;
                            var Status = "";
                            if (HIS_TotalValue === HIS_CurrentPendingAmt)
                                Status = "Not Settled";
                            else if (HIS_CurrentPendingAmt === 0)
                                Status = "Settled";
                            else if (HIS_TotalValue !== HIS_CurrentPendingAmt)
                                Status = "Partially Settled";
                            var HIS_ClaimDeduction = InvoiceHeader[PCHeader].HIS_ClaimDeduction;
                            var HIS_ClaimWriteoff = InvoiceHeader[PCHeader].HIS_ClaimWriteoff;
                            var ReceviedAmt = HIS_TotalValue - HIS_CurrentPendingAmt;
                            var HIS_ReceiveClaimAmt = InvoiceHeader[PCHeader].HIS_ReceiveClaimAmt;
                            var HIS_ReceiveClaimDate = InvoiceHeader[PCHeader].HIS_ReceiveClaimDate;
                            var HIS_TransReferenceNo = InvoiceHeader[PCHeader].HIS_TransReferenceNo;
                            var HIS_ClaimTransType = InvoiceHeader[PCHeader].HIS_ClaimTransType;
                            var UserName = InvoiceHeader[PCHeader].UserName;

                            html += "<tr>";
                            html += "<td style='text-align:center;'>" + Sno + "</td>";
                            html += "<td style='text-align:center;'>" + HIS_TotalValue + "</td>";
                            html += "<td style='text-align:center;'>" + HIS_ReceiveClaimDate + "</td>";
                            //html += "<td style='text-align:right'>" + HIS_TotalValue + "</td>";
                            html += "<td style='text-align:center;'>" + HIS_ReceiveClaimAmt + "</td>";
                            html += "<td style='text-align:center;'>" + HIS_ClaimDeduction + "</td>";
                            html += "<td style='text-align:center;'>" + HIS_ClaimWriteoff + "</td>";
                            html += "<td style='text-align:center'>" + HIS_CurrentPendingAmt + "</td>";
                            html += "<td style='text-align:center;'>" + HIS_ClaimTransType + "</td>";
                            html += "<td style='text-align:center;'>" + HIS_TransReferenceNo + "</td>";
                            html += "<td style='text-align:center;'>" + UserName + "</td>";
                            html += "</tr>";
                        }
                        html += "</table>";

                        html += "<table style='width:100%;'>"; // suren 
                        html += "<tr>";
                        html += "<td style='text-align:left;font-size:15px;width:100%;'>" + "Batch Value is the total value of bills of the batch" + "</td>";
                        html += "</tr>";
                        html += "<td></td>";
                        html += "<td></td>";

                        html += "<tr>";
                        html += "<td style='text-align:left;font-size:15px;width:100%;'>" + "Collected Date: Date of collection" + "</td>";
                        html += "</tr>";
                        html += "<td></td>";
                        html += "<td></td>";


                        html += "<tr>";
                        html += "<td style='text-align:left;font-size:15px;width:100%;'>" + "Collected Value: Settlement on that date" + "</td>";
                        html += "</tr>";
                        html += "<td></td>";
                        html += "<td></td>";


                        html += "<tr>";
                        html += "<td style='text-align:left;font-size:15px;width:100%;'>" + "Write off: Amount written off for any reason" + "</td>";
                        html += "</tr>";
                        html += "<td></td>";
                        html += "<td></td>";


                        html += "<tr>";
                        html += "<td style='text-align:left;font-size:15px;width:100%;'>" + "Balance: Pending amount due for the batch" + "</td>";
                        html += "</tr>";
                        html += "<td></td>";
                        html += "<td></td>";


                        html += "<tr>";
                        html += "<td style='text-align:left;font-size:15px;width:100%;'>" + "Type: Transaction type (Cash / Card / Bank etc)" + "</td>";
                        html += "</tr>";
                        html += "<td></td>";
                        html += "<td></td>";


                        html += "<tr>";
                        html += "<td style='text-align:left;font-size:15px;width:100%;'>" + "Reference: Reference given during collection " + "</td>";
                        html += "</tr>";
                        html += "<td></td>";
                        html += "<td></td>";


                        html += "<tr>";
                        html += "<td style='text-align:left;font-size:15px;width:100%;'>" + "User: The name of the user who collected it" + "</td>";
                        html += "</tr>";


                        sessionStorage.setItem("PrintDetails", html);
                        openRequestedOrderPrintPopup();
                    }
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });

    } catch (e) {
        console.log(e);
    }
}
function openRequestedOrderPrintPopup() {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    var url = rootUrl + '/Home/Print';
    //var url = '@Url.Action("Print", "Home")';
    window.open(url, '_blank');
    sessionStorage.setItem("PrintDetails", "");
}
function DueAmountChecking(SelectedRow) {
    $("#btnClaimBillSave").show();
    $("#btnClaimBillDetSave").hide();
    var row = SelectedRow.parentNode.parentNode;
    var ReceviedAmt = row.cells[7].getElementsByTagName("input")[0].value;
    if (ReceviedAmt !== "") {
        var DueAmount = parseFloat(row.cells[6].innerHTML);
        ReceviedAmt = parseFloat(row.cells[7].getElementsByTagName("input")[0].value).toFixed(2);
        row.cells[7].getElementsByTagName("input")[0].value = ReceviedAmt;
        if (ReceviedAmt > DueAmount) {
            row.cells[7].getElementsByTagName("input")[0].value = "";
            row.cells[7].getElementsByTagName("input")[0].focus();
            alert('Collected Amount shall not be more than Due Amount! ');
        }
        else {
            var BalanceAmt = 0;
            var DueAmount = parseFloat(row.cells[6].innerHTML);
            ReceviedAmt = parseFloat(row.cells[7].getElementsByTagName("input")[0].value);
            BalanceAmt = DueAmount - ReceviedAmt;
            row.cells[10].innerHTML = parseFloat(BalanceAmt.toFixed(2));
        }
    }
    else {
        var BalanceAmt = 0;
        var DueAmount = parseFloat(row.cells[6].innerHTML);      
        BalanceAmt = DueAmount;
        row.cells[10].innerHTML = parseFloat(BalanceAmt.toFixed(2));       
    }
    var priceCells = document.getElementsByClassName("CollectCell"); //returns a list with all the elements that have class 'priceCell'

    var Subtotal = 0;
    if (priceCells.length > 0) {
        for (var i = 0; i < priceCells.length; i++) {
            if (priceCells[i].value != "") {
                var thisPrice = parseFloat(priceCells[i].value); //get inner text of this cell in number format
                Subtotal = Subtotal + thisPrice;
            }
        };
        Subtotal = Subtotal.toFixed(2);
        if (Subtotal.length > 0) {
            $("#lblTotalClaimBillCollect").text("Total Collected Amount " + Subtotal);
            ;
        }
        else {
            $("#lblTotalClaimBillCollect").text("Total Collected Amount " + "0.00");
        }
    }
}
function TDSChanging(SelectedRow) {
    $("#btnClaimBillDetSave").hide();
    var row = SelectedRow.parentNode.parentNode;
    var DueAmount = parseFloat(row.cells[6].innerHTML);
    var ReceviedAmt = row.cells[7].getElementsByTagName("input")[0].value;
    if (ReceviedAmt !== "")
        ReceviedAmt = parseFloat(row.cells[7].getElementsByTagName("input")[0].value);
    else
        ReceviedAmt = 0;
    var TDSAmount = row.cells[8].getElementsByTagName("input")[0].value;
    if (TDSAmount !== "")
        TDSAmount = parseFloat(row.cells[8].getElementsByTagName("input")[0].value) + ReceviedAmt;
    else
        TDSAmount = ReceviedAmt;
    TDSAmount = parseFloat(TDSAmount.toFixed(2));
    var WriteOff = row.cells[9].getElementsByTagName("input")[0].value;
    if (WriteOff !== "")
        WriteOff = parseFloat(row.cells[9].getElementsByTagName("input")[0].value) + TDSAmount;
    else
        WriteOff = TDSAmount
    WriteOff = parseFloat(WriteOff.toFixed(2));
    var BalanceAmt = 0;
    BalanceAmt = DueAmount - WriteOff;
    if (BalanceAmt >= 0) {
        row.cells[10].innerHTML = parseFloat(BalanceAmt.toFixed(2));
    }
    else {
        alert('TDS Amount shall not be more than Due Amount! ');
        var TDSAmount = row.cells[8].getElementsByTagName("input")[0].value = 0;
        var WriteOff = parseFloat(row.cells[9].getElementsByTagName("input")[0].value)
        if (isNaN(WriteOff)) {  
            BalanceAmt = DueAmount - ReceviedAmt - TDSAmount;
            row.cells[10].innerHTML = parseFloat(BalanceAmt.toFixed(2));
        } else {
            BalanceAmt = DueAmount - ReceviedAmt - TDSAmount - WriteOff;
            row.cells[10].innerHTML = parseFloat(BalanceAmt.toFixed(2)); 
        }       
    }

}
function WriteOffChanges(SelectedRow) {
    $("#btnClaimBillDetSave").hide();
    var row = SelectedRow.parentNode.parentNode;
    var DueAmount = parseFloat(row.cells[6].innerHTML);
    var ReceviedAmt = row.cells[7].getElementsByTagName("input")[0].value;
    if (ReceviedAmt !== "")
        ReceviedAmt = parseFloat(row.cells[7].getElementsByTagName("input")[0].value);
    else
        ReceviedAmt = 0;
    var TDSAmount = row.cells[8].getElementsByTagName("input")[0].value;
    if (TDSAmount !== "")
        TDSAmount = parseFloat(row.cells[8].getElementsByTagName("input")[0].value) + ReceviedAmt;
    else
        TDSAmount = ReceviedAmt;
    var WriteOff = row.cells[9].getElementsByTagName("input")[0].value;
    if (WriteOff !== "")
        WriteOff = parseFloat(row.cells[9].getElementsByTagName("input")[0].value) + TDSAmount;
    else
        WriteOff = TDSAmount;
    var BalanceAmt = 0;
    BalanceAmt = DueAmount - WriteOff;
    if (BalanceAmt >= 0) {
        row.cells[10].innerHTML = parseFloat(BalanceAmt.toFixed(2));
    }
    else {
        alert('WirteOff Amount shall not be more than Due Amount! ');
        row.cells[9].getElementsByTagName("input")[0].value = 0;
        BalanceAmt = DueAmount - TDSAmount;
        row.cells[10].innerHTML = parseFloat(BalanceAmt.toFixed(2));
    }
}
//function UpdateCompanyInvoice() {
//    var CompanyId = $('#txtClaimSearchCompanyId').val();
//    if (CompanyId != "") {
//        CompanyId = parseFloat(CompanyId);
       
//        var tbl12 = document.getElementById("tblClaimBillDue");
//        var PickArray = new Array();
//        var row12 = tbl12.rows.length;
//        for (k = 1; k < row12; k++) {
//            var sval12 = tbl12.rows[k];
//            var CollectedAmount = sval12.cells[7].getElementsByTagName("input")[0].value;
//            var FullAmount = sval12.cells[5].innerHTML;
//            var Status = sval12.cells[15].innerHTML;
//            if (Status !== "Settled" && CollectedAmount !== "") {
//                if (Status !== "Partially Settled" && CollectedAmount !== "" ) {
//                    if (Status == "Not Settled" && CollectedAmount !== "0") {
//                        var ReceviedAmt = sval12.cells[7].getElementsByTagName("input")[0].value;
//                        if (ReceviedAmt !== "")
//                            ReceviedAmt = parseFloat(sval12.cells[7].getElementsByTagName("input")[0].value);
//                        else
//                            ReceviedAmt = 0;

//                        var TDSAmount = sval12.cells[8].getElementsByTagName("input")[0].value;
//                        if (TDSAmount !== "")
//                            TDSAmount = parseFloat(sval12.cells[8].getElementsByTagName("input")[0].value);
//                        //TDSAmount = parseFloat(sval12.cells[7].getElementsByTagName("input")[0].value) + ReceviedAmt;
//                        else
//                            TDSAmount = 0;

//                        var WriteOff = sval12.cells[9].getElementsByTagName("input")[0].value;
//                        if (WriteOff !== "")
//                            WriteOff = parseFloat(sval12.cells[9].getElementsByTagName("input")[0].value);
//                        //WriteOff = parseFloat(sval12.cells[8].getElementsByTagName("input")[0].value) + TDSAmount;
//                        else
//                            WriteOff = 0;
//                        var BalanceAmt = sval12.cells[10].innerHTML;
//                        if (BalanceAmt !== "")
//                            BalanceAmt = parseFloat(sval12.cells[10].innerHTML);
//                        else
//                            BalanceAmt = 0;
//                        if (FullAmount == ReceviedAmt + TDSAmount + WriteOff) {
//                            var objDetails = new Object();
//                            objDetails.TransID = parseFloat(sval12.cells[14].innerHTML);
//                            objDetails.HIS_ClaimType = sval12.cells[16].innerHTML;
//                            objDetails.BatchID = sval12.cells[3].innerHTML;
//                            objDetails.CompanyId = CompanyId;
//                            objDetails.CollectedAmt = ReceviedAmt;
//                            objDetails.TDSAmt = TDSAmount;
//                            objDetails.WriteOff = WriteOff;
//                            objDetails.BalanceAmt = BalanceAmt;
//                            objDetails.TransDate = sval12.cells[11].getElementsByTagName("input")[0].value;
//                            objDetails.TransType = sval12.cells[12].getElementsByTagName("select")[0].value;
//                            objDetails.TransRef = sval12.cells[13].getElementsByTagName("input")[0].value;
//                            PickArray.push(objDetails);
//                        }
//                        else {
//                            alert('Use The Expand Button to Pay the Parital Amount! ');
//                            sval12.cells[7].getElementsByTagName("input")[0].value = "";
//                            sval12.cells[10].innerHTML = "";
//                        }
//                    }
//                    else {

//                    }
//                }
//                else {

//                }         
//            }                       
//        }
//        //if (FullAmount == ReceviedAmt + TDSAmount + WriteOff) {
//            $.ajax({
//                url: rootUrl + "/api/GroupApi/UpdateCompanyInvoice",
//                type: 'post',
//                contentType: "application/json; charset=utf-8",
//                data: JSON.stringify(PickArray),
//                dataType: "json",
//                beforeSend: function () { $("#loading").css("display", "block"); },
//                success: function (data) {
//                    GetCompanyInvoiceDueByID();
//                    alert(data);
//                },
//                complete: function () { $("#loading").css("display", "none"); }
//            });
//            return false;
       
//        //var response = postValues("/Emr/CreateNewPickList", PickArray);
      
//    }
//}

function UpdateCompanyInvoice() {
    var CompanyId = $('#txtClaimSearchCompanyId').val();
    if (CompanyId != "") {
        CompanyId = parseFloat(CompanyId);
        var alertShown = false; // Flag to track if the alert is shown

        var tbl12 = document.getElementById("tblClaimBillDue");
                var PickArray = new Array();
                var row12 = tbl12.rows.length;
        for (k = 1; k < row12; k++) {
            var sval12 = tbl12.rows[k];
            var CollectedAmount = sval12.cells[7].getElementsByTagName("input")[0].value;
            var FullAmount = sval12.cells[5].innerHTML;
            var Status = sval12.cells[15].innerHTML;
            if (Status !== "Settled" && CollectedAmount !== "") {
                if (Status !== "Partially Settled" && CollectedAmount !== "") {
                    if (Status == "Not Settled" && CollectedAmount !== "0") {
                        var ReceviedAmt = sval12.cells[7].getElementsByTagName("input")[0].value;
                        if (ReceviedAmt !== "")
                            ReceviedAmt = parseFloat(sval12.cells[7].getElementsByTagName("input")[0].value);
                        else
                            ReceviedAmt = 0;

                        var TDSAmount = sval12.cells[8].getElementsByTagName("input")[0].value;
                        if (TDSAmount !== "")
                            TDSAmount = parseFloat(sval12.cells[8].getElementsByTagName("input")[0].value);
                        else
                            TDSAmount = 0;

                        var WriteOff = sval12.cells[9].getElementsByTagName("input")[0].value;
                        if (WriteOff !== "")
                            WriteOff = parseFloat(sval12.cells[9].getElementsByTagName("input")[0].value);
                        else
                            WriteOff = 0;

                        var BalanceAmt = sval12.cells[10].innerHTML;
                        if (BalanceAmt !== "")
                            BalanceAmt = parseFloat(sval12.cells[10].innerHTML);
                        else
                            BalanceAmt = 0;

                        if (FullAmount == ReceviedAmt + TDSAmount + WriteOff) {
                            var objDetails = new Object();
                            objDetails.TransID = parseFloat(sval12.cells[14].innerHTML);
                            objDetails.HIS_ClaimType = sval12.cells[16].innerHTML;
                            objDetails.BatchID = sval12.cells[3].innerHTML;
                            objDetails.CompanyId = CompanyId;
                            objDetails.CollectedAmt = ReceviedAmt;
                            objDetails.TDSAmt = TDSAmount;
                            objDetails.WriteOff = WriteOff;
                            objDetails.BalanceAmt = BalanceAmt;
                            objDetails.TransDate = sval12.cells[11].getElementsByTagName("input")[0].value;
                            objDetails.TransType = sval12.cells[12].getElementsByTagName("select")[0].value;
                            objDetails.TransRef = sval12.cells[13].getElementsByTagName("input")[0].value;
                            PickArray.push(objDetails);
                        } else {
                            if (!alertShown) {
                                alert('Use The Expand Button to Pay the Partial Amount!');
                                alertShown = true; 
                            }
                            sval12.cells[7].getElementsByTagName("input")[0].value = "";
                            sval12.cells[10].innerHTML = "";
                        }
                    }
                }
            }
        }

        //if (FullAmount == ReceviedAmt + TDSAmount + WriteOff) {
        $.ajax({
            url: rootUrl + "/api/GroupApi/UpdateCompanyInvoice",
            type: 'post',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(PickArray),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (data) {
                GetCompanyInvoiceDueByID();
                alert(data);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
        return false;

        //var response = postValues("/Emr/CreateNewPickList", PickArray);

    }
}
function DueClaimbillAmountChecking(SelectedRow) { 
    $("#btnClaimBillDetSave").show();
    $("#btnClaimBillSave").hide();
    var row = SelectedRow.parentNode.parentNode;
    var ReceviedAmt = row.cells[8].getElementsByTagName("input")[0].value;
    if (ReceviedAmt !== "") {
        var DueAmount = parseFloat(row.cells[7].innerHTML);
        ReceviedAmt = parseFloat(row.cells[8].getElementsByTagName("input")[0].value).toFixed(2);
        row.cells[8].getElementsByTagName("input")[0].value = ReceviedAmt;
        if (ReceviedAmt > DueAmount) {
            row.cells[8].getElementsByTagName("input")[0].value = "";
            row.cells[8].getElementsByTagName("input")[0].focus();
            alert('Collected Amount shall not be more than Due Amount! ');
        }
        else {
            var BalanceAmt = 0;
            var DueAmount = parseFloat(row.cells[7].innerHTML);
            ReceviedAmt = parseFloat(row.cells[8].getElementsByTagName("input")[0].value);
            BalanceAmt = DueAmount - ReceviedAmt;
            row.cells[11].innerHTML = parseFloat(BalanceAmt).toFixed(2);          
        }
    }
    else {
        var BalanceAmt = 0;
        var DueAmount = parseFloat(row.cells[7].innerHTML);
        BalanceAmt = DueAmount;
        row.cells[11].innerHTML = parseFloat(BalanceAmt.toFixed(2)); 
    }
    var priceCells = document.getElementsByClassName("CollectCell"); //returns a list with all the elements that have class 'priceCell'

    var Subtotal = 0;
    if (priceCells.length > 0) {
        for (var i = 0; i < priceCells.length; i++) {
            if (priceCells[i].value != "") {
                var thisPrice = parseFloat(priceCells[i].value); //get inner text of this cell in number format
                Subtotal = Subtotal + thisPrice;
            }
        };
        Subtotal = Subtotal.toFixed(2);
        if (Subtotal.length > 0) {
            $("#lblTotalClaimBillCollect").text("Total Collected Amount " + Subtotal);
            ;
        }
        else {
            $("#lblTotalClaimBillCollect").text("Total Collected Amount " + "0.00");
        }
    }
}
function TDSClaimbillChanging(SelectedRow) {
    $("#btnClaimBillSave").hide();
    var row = SelectedRow.parentNode.parentNode;
    var DueAmount = parseFloat(row.cells[7].innerHTML);
    var ReceviedAmt = row.cells[8].getElementsByTagName("input")[0].value;
    if (ReceviedAmt !== "")
        ReceviedAmt = parseFloat(row.cells[8].getElementsByTagName("input")[0].value);
    else
        ReceviedAmt = 0;
    var TDSAmount = row.cells[9].getElementsByTagName("input")[0].value;
    if (TDSAmount !== "")
        TDSAmount = parseFloat(row.cells[9].getElementsByTagName("input")[0].value) + ReceviedAmt;
    else {
        TDSAmount = ReceviedAmt;
    }       
        TDSAmount = parseFloat(TDSAmount.toFixed(2));
    var WriteOff = row.cells[10].getElementsByTagName("input")[0].value;
    if (WriteOff !== "")
        WriteOff = parseFloat(row.cells[10].getElementsByTagName("input")[0].value) + TDSAmount;
    else
        WriteOff = TDSAmount
    var BalanceAmt = 0;
    BalanceAmt = DueAmount - WriteOff;
    if (BalanceAmt >= 0) { 
            row.cells[11].innerHTML = parseFloat(BalanceAmt.toFixed(2));       
    }
    else {
        alert('TDS Amount shall not be more than Due Amount! ');
        var TDSAmount = row.cells[9].getElementsByTagName("input")[0].value = 0;
        var WriteOff = parseFloat(row.cells[10].getElementsByTagName("input")[0].value)
        if (isNaN(WriteOff)) {
            BalanceAmt = DueAmount - ReceviedAmt - TDSAmount;
            row.cells[11].innerHTML = parseFloat(BalanceAmt.toFixed(2));
        } else {
            BalanceAmt = DueAmount - ReceviedAmt - TDSAmount - WriteOff;
            row.cells[11].innerHTML = parseFloat(BalanceAmt.toFixed(2));
        }    
    }
}
function WriteOffClaimbillChanges(SelectedRow) {
    $("#btnClaimBillSave").hide();
    var row = SelectedRow.parentNode.parentNode;
    var DueAmount = parseFloat(row.cells[7].innerHTML);
    var ReceviedAmt = row.cells[8].getElementsByTagName("input")[0].value;
    if (ReceviedAmt !== "")
        ReceviedAmt = parseFloat(row.cells[8].getElementsByTagName("input")[0].value);
    else
        ReceviedAmt = 0;
    var TDSAmount = row.cells[9].getElementsByTagName("input")[0].value;
    if (TDSAmount !== "")
        TDSAmount = parseFloat(row.cells[9].getElementsByTagName("input")[0].value) + ReceviedAmt;
    else
        TDSAmount = ReceviedAmt;
    var WriteOff = row.cells[10].getElementsByTagName("input")[0].value;
    if (WriteOff !== "")
        WriteOff = parseFloat(row.cells[10].getElementsByTagName("input")[0].value) + TDSAmount;
    else
        WriteOff = TDSAmount;
    var BalanceAmt = 0;
    BalanceAmt = DueAmount - WriteOff;
    if (BalanceAmt >= 0) {
        row.cells[11].innerHTML = parseFloat(BalanceAmt.toFixed(2)); 
    }
    else {
        alert('WirteOff Amount shall not be more than Due Amount! ');
        row.cells[10].getElementsByTagName("input")[0].value = 0;
        BalanceAmt = DueAmount - TDSAmount;
        row.cells[11].innerHTML = parseFloat(BalanceAmt.toFixed(2));
    }
}

function UpdateclaimbillCompanyInvoice() {
    var CompanyId = $('#txtClaimSearchCompanyId').val();
    if (CompanyId != "") {
        CompanyId = parseFloat(CompanyId);

        var tbl12 = document.getElementById("tblinnerview");
        var PickArray = new Array();
        var row12 = tbl12.rows.length;
        for (k = 1; k < row12; k++) {
            var sval12 = tbl12.rows[k];
            var CollectedAmount = sval12.cells[8].getElementsByTagName("input")[0].value;
            var FullAmount = sval12.cells[5].innerHTML;
            var Status = sval12.cells[15].innerHTML;
            if (Status !== "Settled" && CollectedAmount !== "") {

                var ReceviedAmt = sval12.cells[8].getElementsByTagName("input")[0].value;
                if (ReceviedAmt !== "")
                    ReceviedAmt = parseFloat(sval12.cells[8].getElementsByTagName("input")[0].value);
                else
                    ReceviedAmt = 0;

                var TDSAmount = sval12.cells[9].getElementsByTagName("input")[0].value;
                if (TDSAmount !== "")
                    TDSAmount = parseFloat(sval12.cells[9].getElementsByTagName("input")[0].value);
                //TDSAmount = parseFloat(sval12.cells[7].getElementsByTagName("input")[0].value) + ReceviedAmt;
                else
                    TDSAmount = 0;

                var WriteOff = sval12.cells[10].getElementsByTagName("input")[0].value;
                if (WriteOff !== "")
                    WriteOff = parseFloat(sval12.cells[10].getElementsByTagName("input")[0].value);
                
                else
                    WriteOff = 0;
                var BalanceAmt = sval12.cells[11].innerHTML;
                if (BalanceAmt !== "")
                    BalanceAmt = parseFloat(sval12.cells[11].innerHTML);
                else
                    BalanceAmt = 0;
                var objDetails = new Object();
                objDetails.TransID = sval12.cells[18].innerHTML;
                objDetails.HIS_ClaimType = sval12.cells[17].innerHTML;
                objDetails.BatchID = sval12.cells[16].innerHTML;
                objDetails.CompanyId = CompanyId;
                objDetails.CollectedAmt = ReceviedAmt;
                objDetails.TDSAmt = TDSAmount;
                objDetails.WriteOff = WriteOff;
                objDetails.BalanceAmt = BalanceAmt;
                objDetails.TransDate = sval12.cells[12].getElementsByTagName("input")[0].value;
                objDetails.TransType = sval12.cells[13].getElementsByTagName("select")[0].value;
                objDetails.TransRef = sval12.cells[14].getElementsByTagName("input")[0].value;
                PickArray.push(objDetails);
            }            
        } 
        $.ajax({
            url: rootUrl + "/api/GroupApi/UpdateClaimbillCompanyInvoice",
            type: 'post',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(PickArray),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (data) {
                GetCompanyInvoiceDueByID();
                alert(data);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
        return false; 
        //var response = postValues("/Emr/CreateNewPickList", PickArray);
    }
}
function SelectedTransValue(Type) {
    var bindhtml = "";
    if (Type === "Cash") {
        bindhtml += "<option value='Cash' selected>Cash</option>";
        bindhtml += "<option value='Credit Card' >Credit Card</option>";
        bindhtml += "<option value='Debit Card' >Debit Card</option>";
        bindhtml += "<option value='Bank' >Bank</option>";
        bindhtml += "<option value='Cheque' >Cheque</option>";
    }
    else if (Type === "Credit Card") {
        bindhtml += "<option value='Cash'>Cash</option>";
        bindhtml += "<option value='Credit Card' selected>Credit Card</option>";
        bindhtml += "<option value='Debit Card' >Debit Card</option>";
        bindhtml += "<option value='Bank' >Bank</option>";
        bindhtml += "<option value='Cheque' >Cheque</option>";
    }
    else if (Type === "Debit Card") {
        bindhtml += "<option value='Cash'>Cash</option>";
        bindhtml += "<option value='Credit Card' >Credit Card</option>";
        bindhtml += "<option value='Debit Card' selected>Debit Card</option>";
        bindhtml += "<option value='Bank' >Bank</option>";
        bindhtml += "<option value='Cheque' >Cheque</option>";
    }
    else if (Type === "Bank") {
        bindhtml += "<option value='Cash'>Cash</option>";
        bindhtml += "<option value='Credit Card' >Credit Card</option>";
        bindhtml += "<option value='Debit Card' >Debit Card</option>";
        bindhtml += "<option value='Bank' selected>Bank</option>";
        bindhtml += "<option value='Cheque' >Cheque</option>";
    }
    else if (Type === "Cheque") {
        bindhtml += "<option value='Cash'>Cash</option>";
        bindhtml += "<option value='Credit Card' >Credit Card</option>";
        bindhtml += "<option value='Debit Card' >Debit Card</option>";
        bindhtml += "<option value='Bank' >Bank</option>";
        bindhtml += "<option value='Cheque' selected>Cheque</option>";
    }
    else {
        bindhtml += "<option value='Cash'>Cash</option>";
        bindhtml += "<option value='Credit Card' >Credit Card</option>";
        bindhtml += "<option value='Debit Card' >Debit Card</option>";
        bindhtml += "<option value='Bank' >Bank</option>";
        bindhtml += "<option value='Cheque' >Cheque</option>";
    }
    return bindhtml;
}