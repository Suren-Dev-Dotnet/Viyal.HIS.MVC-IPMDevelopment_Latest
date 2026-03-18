var rootImgUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
$(document).ready(function () {
    var PackageSeqId = sessionStorage.getItem("PackageSeqId");
    GetSavedPackageByPackegeId(PackageSeqId);
    GetGroupTypeMaster();
    GetOutsidePack();
    GetClinicDetails();
});
function ShowReasonAdmission() {
    $('#modal-ReasonAdmission').modal({
        backdrop: 'static',
        keyboard: false
    })
}
function ShowPackageCode() {
    $('#modal-PackageCode').modal({
        backdrop: 'static',
        keyboard: false
    })
}
function ShowPackageName() {
    $('#modal-PackageName').modal({
        backdrop: 'static',
        keyboard: false
    })
}
function ShowProcedureName() {
    $('#modal-ProcedureName').modal({
        backdrop: 'static',
        keyboard: false
    })
}
function ShowProceduerCode() {
    $('#modal-ProceduerCode').modal({
        backdrop: 'static',
        keyboard: false
    })
}
function SaveReasonforAdmission() {
    var ReasonforAdmission = $("#txtAddReasonName").val();
    if (ReasonforAdmission.length > 0) {
        $.ajax({
            url: "/PackageSetup/AddDisease",
            type: "GET",
            data: {
                Diseases: ReasonforAdmission
            },
            dataType: "json",
            success: function (response) {
                $("#txtAddReasonName").val("");
                $('#modal-ReasonAdmission').modal('hide');
                alert(response);
            }
        });
    }
    else {
        alert("Please Enter Package Name");
    }
}
function SaveProcedureName() {
    var ProcedureName = $("#txtAddProcedureName").val();
    if (ProcedureName.length > 0) {
        $.ajax({
            url: "/IPPackageMaster/SaveProcedureName",
            type: "GET",
            data: {
                ProcedureName: ProcedureName
            },
            dataType: "json",
            success: function (response) {
                $("#txtAddProcedureName").val("");
                $('#modal-ProcedureName').modal('hide');
                alert(response);
            }
        });
    }
    else {
        alert("Please Enter Procedure Name");
    }
}
function SaveSpecility() {
    var SpeciltyName = $("#txtAddSpecility").val();
    if (SpeciltyName.length > 0) {
        $.ajax({
            url: "/IPPackageMaster/SaveSpecilityName",
            type: "GET",
            data: {
                SpeciltyName: SpeciltyName
            },
            dataType: "json",
            success: function (response) {
                $("#txtAddSpecility").val("");
                $('#modal-Specility').modal('hide');
                alert(response);
            }
        });
    }
    else {
        alert("Please Enter Specility");
    }
}
function GetGroupTypeMaster() {
    try {
        $.ajax({
            type: "GET",
            url: rootUrl + "/api/GroupApi/GetGroupTypeMaster",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            async: true,
            success: function (response) {
                if (response.length > 0) {
                    //$("#drpGroupTypeFilter").append($("<option></option>").val(0).html("All"));
                    $.each(response, function (key, value) {
                        $("#drpGroupTypeFilter").append($("<option></option>").val(value.GroupTypeId).html(value.GroupTypeName));
                    });
                }
            },
            failure: function (response) {
            },
            error: function (response) {
            }
        });
    }
    catch (e) { console.log(e); }
}
function SearchGroupMasterForMapping() {
    try {
        var SearchText = $("#txtSearchGroupMaster").val();
        var GroupTypeId = $("#drpGroupTypeFilter").val();
        GroupTypeId = parseInt(GroupTypeId);

        if (SearchText != "") {
            $("#txtSearchGroupMaster").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: rootUrl + "/api/GroupApi/GetAllGroupMasterBySearch",
                        type: "GET",
                        data: {
                            Search: request.term,
                            GroupTypeId: GroupTypeId
                        },
                        dataType: "json",
                        success: function (data) {
                            response($.map(data, function (el) {
                                return {
                                    label: el.GroupName,
                                    value: el.GroupId,
                                    type: el.GroupTypeId,
                                    typename: el.GroupTypeName
                                };
                            }));
                        }
                    });
                },
                focus: function (event, ui) {
                    event.preventDefault();
                },
                select: function (event, ui) {
                    $("#txtSearchGroupMaster").val(ui.item.label);
                    $("#hidMappingGroupId").val(ui.item.value);
                    return false;
                },
                minLength: 0
            });
        }
        else {
            $("#hidMappingGroupId").val(0);
        }

    }
    catch (e) { console.log(e); }
}
function GetSpecilityAutocomplete() {
    try {
        var SearchText = $("#txtSpecilty").val();
        if (SearchText != "") {
            $("#txtSpecilty").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: "/IPPackageMaster/GetSpecilityAutocomplete",
                        type: "GET",
                        data: {
                            Search: request.term
                        },
                        dataType: "json",
                        success: function (data) {
                            response($.map(data, function (el) {
                                return {
                                    label: el.Speciality_Name,
                                    value: el.SpecialityID,
                                    type: el.SpecialityID,
                                    typename: el.Speciality_Name
                                };
                            }));
                        }
                    });
                },
                focus: function (event, ui) {
                    event.preventDefault();
                },
                select: function (event, ui) {
                    $("#txtSpecilty").val(ui.item.label);
                    $("#txtSpeciltyID").val(ui.item.value);
                    return false;
                },
                minLength: 0
            });
        }
        else {
            $("#txtSpeciltyID").val(0);
        }

    }
    catch (e) { console.log(e); }
}
function GetProcedureAutocomplete() {
    try {
        var SearchText = $("#txtProcedureName").val();
        if (SearchText != "") {
            $("#txtProcedureName").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: "/IPPackageMaster/GetProcedureAutocomplete",
                        type: "GET",
                        data: {
                            Search: request.term
                        },
                        dataType: "json",
                        success: function (data) {
                            response($.map(data, function (el) {
                                return {
                                    label: el.ProcedureName,
                                    value: el.SeqId,
                                    type: el.SeqId,
                                    typename: el.ProcedureName
                                };
                            }));
                        }
                    });
                },
                focus: function (event, ui) {
                    event.preventDefault();
                },
                select: function (event, ui) {
                    $("#txtProcedureName").val(ui.item.label);
                    $("#txtProcedureID").val(ui.item.value);
                    return false;
                },
                minLength: 0
            });
        }
        else {
            $("#txtProcedureID").val(0);
        }

    }
    catch (e) { console.log(e); }
}
function GetPackageAutocomplete() {
    try {
        var SearchText = $("#txtPackageName").val();
        if (SearchText != "") {
            $("#txtPackageName").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: "/IPPackageMaster/GetPackageAutocomplete",
                        type: "GET",
                        data: {
                            Search: request.term
                        },
                        dataType: "json",
                        success: function (data) {
                            response($.map(data, function (el) {
                                return {
                                    label: el.PackageName,
                                    value: el.SeqId,
                                    type: el.SeqId,
                                    typename: el.PackageName
                                };
                            }));
                        }
                    });
                },
                focus: function (event, ui) {
                    event.preventDefault();
                },
                select: function (event, ui) {
                    $("#txtPackageName").val(ui.item.label);
                    $("#txtPackageID").val(ui.item.value);
                    var seqId = parseInt($("#txtPackageID").val());
                    GetSavedPackageByPackegeId(seqId);
                    return false;
                },
                minLength: 0
            });
        }
        else {
            $("#txtPackageID").val(0);
        }

    }
    catch (e) { console.log(e); }
}
function GetPackageCodeAutocomplete() {
    try {
        var SearchText = $("#txtPackageCode").val();
        if (SearchText != "") {
            $("#txtPackageCode").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: "/IPPackageMaster/GetPackageCodeAutocomplete",
                        type: "GET",
                        data: {
                            Search: request.term
                        },
                        dataType: "json",
                        success: function (data) {
                            response($.map(data, function (el) {
                                return {
                                    label: el.PackageCode,
                                    value: el.SeqId,
                                    type: el.SeqId,
                                    typename: el.PackageCode
                                };
                            }));
                        }
                    });
                },
                focus: function (event, ui) {
                    event.preventDefault();
                },
                select: function (event, ui) {
                    $("#txtPackageCode").val(ui.item.label);
                    $("#txtPackageCodeID").val(ui.item.value);
                    return false;
                },
                minLength: 0
            });
        }
        else {
            $("#txtPackageCodeID").val(0);
        }

    }
    catch (e) { console.log(e); }
}
function GetProcedureCodeAutocomplete() {
    try {
        var SearchText = $("#txtProcCode").val();
        if (SearchText != "") {
            $("#txtProcCode").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: "/IPPackageMaster/GetProcedureCodeAutocomplete",
                        type: "GET",
                        data: {
                            Search: request.term
                        },
                        dataType: "json",
                        success: function (data) {
                            response($.map(data, function (el) {
                                return {
                                    label: el.ProcedureCode,
                                    value: el.SeqId,
                                    type: el.SeqId,
                                    typename: el.ProcedureCode
                                };
                            }));
                        }
                    });
                },
                focus: function (event, ui) {
                    event.preventDefault();
                },
                select: function (event, ui) {
                    $("#txtProcCode").val(ui.item.label);
                    $("#txtProcCodeID").val(ui.item.value);
                    return false;
                },
                minLength: 0
            });
        }
        else {
            $("#txtProcCodeID").val(0);
        }

    }
    catch (e) { console.log(e); }
}

function GetSavedPackage() {
    $.ajax({
        url: "/IPPackageMaster/GetSavedPackage",
        type: "GET",
        dataType: "json",
        success: function (response) {
            var html = "";
            var Sno = 0;
            $("#tblIPPackageMaster tbody").empty();
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var SeqId = response[PCHeader].SeqId;
                    var PackageName = response[PCHeader].PackageName;
                    var PackageNameseqId = response[PCHeader].PackageNameseqId;
                    var PackageCode = response[PCHeader].PackageCode;
                    var PackageCodeSeqId = response[PCHeader].PackageCodeSeqId;
                    var ProcedureName = response[PCHeader].ProcedureName;
                    var ProcedureSeqId = response[PCHeader].ProcedureSeqId;
                    var ProcedureCode = response[PCHeader].ProcedureCode;
                    var ProcedureCodeSeqId = response[PCHeader].ProcedureCodeSeqId;
                    var SpecilityName = response[PCHeader].SpecilityName;
                    var SepicaltyId = response[PCHeader].SepicaltyId;
                    var GroupTypeName = response[PCHeader].GroupTypeName;
                    var GroupTypeId = response[PCHeader].GroupTypeId;
                    var GroupName = response[PCHeader].GroupName;
                    var GroupNameSeqId = response[PCHeader].GroupNameSeqId;

                    var StatusText = response[PCHeader].StatusText;
                    var StatusID = response[PCHeader].StatusID;
                    var Price = response[PCHeader].Price;
                    var StayDays = response[PCHeader].StayDays;


                    html += "<tr>";
                    html += "<td style='display:none;'>" + SeqId + "</td>";//0
                    html += "<td>" + PackageName + "</td>";//1
                    html += "<td>" + PackageCode + "</td>";//2
                    html += "<td>" + ProcedureName + "</td>";//3
                    html += "<td>" + ProcedureCode + "</td>";//4
                    html += "<td>" + SpecilityName + "</td>";//5
                    html += "<td >" + GroupTypeName + "</td>";//6
                    html += "<td >" + GroupName + "</td>";//7
                    html += "<td >" + StatusText + "</td>";//8
                    html += "<td >" + Price + "</td>";//9
                    html += "<td >" + StayDays + "</td>";//10
                    html += "<td style='text-align: center;'>";
                    html += "<img src='" + rootImgUrl + "/Images/Edit.jpg'  onclick='return SelectedPackageMaster(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";//11
                    html += "<td style='display:none;'>" + PackageNameseqId + "</td>";//12
                    html += "<td style='display:none;'>" + PackageCodeSeqId + "</td>";//13
                    html += "<td style='display:none;'>" + ProcedureSeqId + "</td>";//14
                    html += "<td style='display:none;'>" + ProcedureCodeSeqId + "</td>";//15
                    html += "<td style='display:none;'>" + SepicaltyId + "</td>";//16
                    html += "<td style='display:none;'>" + GroupTypeId + "</td>";//17
                    html += "<td style='display:none;'>" + GroupNameSeqId + "</td>";//18
                    html += "<td style='display:none;'>" + StatusID + "</td>";//19
                    html += "</tr>";
                }
                $("#tblIPPackageMaster tbody").append(html);
            }
        }
    });
}
function SelectedPackageMaster(selectedrow) {
    var row = selectedrow.parentNode.parentNode;
    var SeqId = parseFloat(row.cells[0].innerHTML);
    $("#txtSeqId").val(SeqId);
    $("#txtPackageName").val(row.cells[1].innerHTML);
    $("#txtPackageID").val(row.cells[12].innerHTML);
    $("#txtPackageCode").val(row.cells[2].innerHTML)
    $("#txtPackageCodeID").val(row.cells[13].innerHTML);
    $("#txtProcedureName").val(row.cells[3].innerHTML);
    $("#txtProcedureID").val(row.cells[14].innerHTML);
    $("#txtProcCode").val(row.cells[4].innerHTML);
    $("#txtProcCodeID").val(row.cells[15].innerHTML);
    $("#txtPrice").val(row.cells[9].innerHTML);
    $("#txtSpecilty").val(row.cells[5].innerHTML);
    $("#txtSpeciltyID").val(row.cells[16].innerHTML);
    $("#drpGroupTypeFilter").val(row.cells[17].innerHTML);
    $("#txtSearchGroupMaster").val(row.cells[7].innerHTML);
    var Property = $("#drpGroupTypeFilter" + " option").filter(function () {
        return this.value == row.cells[17].innerHTML
    }).val();
    $("#drpGroupTypeFilter").val(Property);
    $("#hidMappingGroupId").val(row.cells[18].innerHTML);
    $("#btnUpdate").show();
    $("#btnAddNew").hide();
}
function Cancel() {
    $("#txtSeqId").val("");
    $("#txtPackageName").val("");
    $("#txtPackageID").val("");
    $("#txtPackageCode").val("")
    $("#txtPackageCodeID").val("");
    $("#txtProcedureName").val("");
    $("#txtProcedureID").val("");
    $("#txtProcCode").val("");
    $("#txtProcCodeID").val("");
    $("#txtPrice").val("");
    $("#txtSpecilty").val("");
    $("#txtSpeciltyID").val("");
    $("#drpGroupTypeFilter").val("");
    $("#txtSearchGroupMaster").val("");
    $("#hidMappingGroupId").val("");
    $("#btnUpdate").hide();
    $("#btnAddNew").show();
}
function UpdateNewPackageMaster() {
    if (ValdiationforSavePackage()) {
        var SeqId = parseInt($("#txtSeqId").val());
        var PackageNameSeqId = parseInt($("#txtPackageID").val());
        var PackageCodeSeqId = $("#txtPackageCodeID").val();

        if (PackageCodeSeqId === '')
            PackageCodeSeqId = 0;
        else
            PackageCodeSeqId = parseInt($("#txtPackageCodeID").val());

        var ProcedureSeqId = $("#txtProcedureID").val();
        if (ProcedureSeqId === '')
            ProcedureSeqId = 0;
        else
            ProcedureSeqId = parseInt($("#txtProcedureID").val());

        var ProcedureCodeSeqId = $("#txtProcedureID").val();
        if (ProcedureCodeSeqId === '')
            ProcedureCodeSeqId = 0;
        else
            ProcedureCodeSeqId = parseInt($("#txtProcedureID").val());

        var Price = $("#txtPrice").val();
        if (Price === '')
            Price = 0;
        else
            Price = parseInt($("#txtPrice").val());

        var SepicaltyId = $("#txtSpeciltyID").val();
        if (SepicaltyId === '')
            SepicaltyId = 0;
        else
            SepicaltyId = parseInt($("#txtSpeciltyID").val());


        var GroupTypeId = parseInt($("#drpGroupTypeFilter").val());

        var GroupNameSeqId = $("#hidMappingGroupId").val();
        if (GroupNameSeqId === '')
            GroupNameSeqId = 0;
        else
            GroupNameSeqId = parseInt($("#hidMappingGroupId").val());
        var ReasonAdmissionID = 0;
        var StayDays = 0;
        var DrugPackageInclude = false;
        var DrugPackageValue = 0;
        var Discount = 0;
        var EffectiveDatetime = "";
        var ReasonAdmissionID = 0;
        if ($("#txtReasonAdmission").val() !== '')
            ReasonAdmissionID = parseInt($("#txtReasonAdmissionID"));
        if ($("#chkExclDrugPackage").is(':checked')) {
            DrugPackageInclude = true;
        }
        var sendJsonData = {
            SeqId: SeqId,
            PackageNameSeqId: PackageNameSeqId,
            PackageCodeSeqId: PackageCodeSeqId,
            ProcedureSeqId: ProcedureSeqId,
            ProcedureCodeSeqId: ProcedureCodeSeqId,
            Price: Price,
            SepicaltyId: SepicaltyId,
            GroupTypeId: GroupTypeId,
            GroupNameSeqId: GroupNameSeqId,
            ReasonAdmissionID: ReasonAdmissionID,
            StayDays: StayDays,
            DrugPackageInclude: DrugPackageInclude,
            DrugPackageValue: DrugPackageValue,
            Discount: Discount,
            EffectiveDatetime: EffectiveDatetime
        };
        $.ajax({
            url: "/IPPackageMaster/UpdateNewPackageMaster",
            type: 'post',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (data) {
                alert(data);
                Cancel();
                GetSavedPackage();
            },
            complete: function () { $("#loading").css("display", "none"); },
            error: function () {
                loading = false;
            }
        });

    }
}
function SearchPreferredName() {
    $("#txtServiceName").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/api/OrderApi/GetOrderTestBySearch",
                type: "GET",
                data: {
                    Search: request.term,
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el.TestName,
                            value: el.TestId
                        };
                    }));
                }
            });
        },
        focus: function (event, ui) {
            event.preventDefault();
            $("#txtServiceName").val(ui.item.label);
        },
        select: function (event, ui) {
            // $("#txtDrugSearch").prop('disabled', true);
            $("#txtServiceName").val(ui.item.label);
            $("#txtServiceId").val(ui.item.value);
            var Testid = ui.item.value;
            OnServiceChange(Testid);
            return false;
        },
        minLength: 0
    });
}
function OnchageGroupFilter() {
    var TypeText = $("#drpGroupTypeFilter :selected").text();
    if (TypeText === 'Self' || TypeText ==='--Select--') {
        $("#txtSearchGroupMaster").val("");
        $("#hidMappingGroupId").val(0);
    }
}
function OnServiceChange(TestId) {
    var Gender = "General";
    var GroupType = $('#drpGroupTypeFilter :selected').text();
    var IsCompany = false;
    var CompanyID = 0;
    var InsuranceID = 0;
    var IsInsurance = false;
    if (GroupType === "Company") {
        IsCompany = true;
        CompanyID = parseFloat($("#hidMappingGroupId").val());
    }
    else if (GroupType === "Insurance") {
        IsInsurance = true;
        InsuranceID = parseFloat($("#hidMappingGroupId").val());
    }
    if (TestId > 0) {
        var arg = TestId;
        $.ajax({
            url: "/PackageSetup/GetIPOrderTestByTestID",
            type: 'GET',
            data: {
                TestId: arg,
                Gender: Gender,
                IsInsurance: IsInsurance,
                Insurance_Id: InsuranceID,
                IsCompany: IsCompany,
                CompanyID: CompanyID
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: OnsuccessOrderTestChange,
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
}
function OnsuccessOrderTestChange(response) {
    if (response.Test.length > 0) {
        var html = "";
        for (PCHeader = 0; PCHeader < response.Test.length; PCHeader++) {
            var TestId = response.Test[PCHeader].TestId;
            var TestName = response.Test[PCHeader].TestName;
            var $tr = $('#tblIPPackageMaster tr[data-id="' + TestName + '"]');
            if ($tr.length === 0) {
                
                var TestRateCommon = response.Test[PCHeader].TestRateCommon;
                var IPRate = response.Test[PCHeader].TestRateCommon;
                var ServiceName = response.Test[PCHeader].ServiceName;
                var TypeImageUrl = response.Test[PCHeader].TypeImageUrl;
                var QTY_Enable = response.Test[PCHeader].QTY_Enable;
                var RATE_Enable = response.Test[PCHeader].RATE_Enable;
                var CurrentDate = response.Test[PCHeader].CurrentDate;
                var IsDoctorOnly = response.Test[PCHeader].IsDoctorOnly;
                var IsInsurance = response.Test[PCHeader].IsInsurance;
                var InsuranceID = response.Test[PCHeader].InsuranceID;
                var IsCompany = response.Test[PCHeader].IsCompany;
                var CompanyID = response.Test[PCHeader].CompanyID;
                var PackageID = response.Test[PCHeader].PackageID;
                var bindhtml = "";
                var DiscountValue = parseFloat($("#txtCatDiscount").val());
                if (IPRate <= 0) {
                    $('#modal-WarningNoIPRate').modal({
                        backdrop: 'static',
                        keyboard: false
                    });
                }
                else {
                    html += "<tr data-id=\"" + TestName + "\">";
                    if (PackageID === "" || PackageID===0) {
                        html += "<td style='display:none;'>" + TestId + "</td>";//0
                        html += "<td>" + TestName + "</td>";//1
                        html += "<td>" + IPRate + "</td>";//2
                        html += "<td><input value='1' style='height:28px;width:50px;margin-top: 5px;text-align:center' type=\"Text\" onchange='QtyChange(this);' onkeypress='return isNumberKey(event)'></td>";//3
                        html += "<td  style='padding-top:0px'></td>";//4 
                        html += "<td style='width:15%;'><Select style='height:24px;margin-left: 11px;height: 28px;margin-top: 5px;width: 55px;'  onchange='ValueChanged(this);'><option Value='PER'>PER</option><option Value='LS'>LS</option></Select>&nbsp;&nbsp;&nbsp";
                        html += "<input value='" + DiscountValue + "' style='height:24px;margin-left: 0px;height: 29px;margin-top: 5px;width: 55px;' type=\"Text\" onkeypress='return isNumberKeyDis(event)' onchange='ValueChanged(this);'></td>";//5
                        html += "<td  style='text-align:right;padding-top:19px;'></td>";//6
                        html += "<td> <label class='switch' style='margin-left: 4px; margin-top: 13px;'><input type=\"checkbox\" onchange='OnChangeQtyCheckBox(this);'><span class='slider'></span></label></td>";//7
                        html += "<td class='priceCell' style='text-align:right;padding-top:19px;'>" + IPRate + "</td>";//8
                        html += "<td>";
                        html += "<img src='../Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'>";
                        html += "</td>";//9
                        html += "<td class='DiscountCell' style='text-align:right;padding-top:19px;display:none;'>" + IPRate + "</td>";//10
                        html += "<td  style='text-align:right;padding-top:19px;display:none;'>" + false + "</td>";//11
                        html += "</tr>";
                        $tr = $('#tblIPPackageMaster tr[data-id="' + TestName + '"]');
                        $("#tblIPPackageMaster tbody").append(html);
                        html = "";
                    }
                    var tblOrder = document.getElementById("tblIPPackageMaster");
                    var rowtblOrder = tblOrder.rows.length;
                    if (rowtblOrder === 2) {
                        var Predefindhtml = "<tr><td>Total</td>";//0
                        Predefindhtml += "<td></td>";//1
                        Predefindhtml += "<td></td>";//2
                        Predefindhtml += "<td></td>";//3
                        Predefindhtml += "<td></td>";//4
                        Predefindhtml += "<td></td>";//5
                        Predefindhtml += "<td></td>";//5
                        Predefindhtml += "<td style='text-align:right;'><lable id='lblTotal'></label></td>";//6
                        Predefindhtml += "<td></td></tr>";//7

                        Predefindhtml += "<tr><td>Discount</td>";//0
                        Predefindhtml += "<td><Select style='display:none;' id='ddlDiscountType'  onchange='TotalDiscountCalculation(this);'><option Value='PER'>PER</option><option Value='LS'>LS</option></Select></td>";//1
                        Predefindhtml += "<td></td>";//2
                        Predefindhtml += "<td></td>";//3
                        Predefindhtml += "<td><input id='txtDiscountEnterd' name='Discount' type=\"Text\" style='width:54px;display:none;' onkeypress='return isNumberKey(event)' onchange='TotalDiscountCalculation(this);'></td>";//4
                        Predefindhtml += "<td></td>";//5
                        Predefindhtml += "<td></td>";//5
                        Predefindhtml += "<td style='text-align:right;'><lable id='lblDiscountTotal'></label></td>";//6
                        Predefindhtml += "<td></td></tr>";//7

                        Predefindhtml += "<tr><td>Package Value</td>";//0
                        Predefindhtml += "<td></td>";//1
                        Predefindhtml += "<td></td>";//2
                        Predefindhtml += "<td></td>";//3
                        Predefindhtml += "<td></td>";//4
                        Predefindhtml += "<td></td>";//5
                        Predefindhtml += "<td></td>";//5
                        Predefindhtml += "<td style='text-align:right;'><lable id='lblPAckageValue'></label></td>";//6
                        Predefindhtml += "<td></td></tr>";//7
                        $("#tblIPPackageMaster tfoot").append(Predefindhtml);
                    }
                    for (k = 1; k < rowtblOrder; k++) {
                        var rowOrder = tblOrder.rows[k];
                        if (isNumeric(rowOrder.cells[0].innerHTML)) {
                            var Rate = parseFloat(rowOrder.cells[2].innerHTML);
                            var Qty = parseFloat(rowOrder.cells[3].getElementsByTagName("input")[0].value);
                            var Discount = parseFloat(rowOrder.cells[5].getElementsByTagName("input")[0].value);
                            var DiscountType = rowOrder.cells[5].getElementsByTagName("select")[0].value;
                            if (isNumeric(Qty) && isNumeric(Rate)) {
                                var ToatalAmt = Qty * Rate;
                                rowOrder.cells[8].innerHTML = ToatalAmt.toFixed(2);
                                rowOrder.cells[10].innerHTML = ToatalAmt.toFixed(2);
                            }
                            Calculation(DiscountType, ToatalAmt, Discount, rowOrder);
                            var priceCells = document.getElementsByClassName("priceCell"); //returns a list with all the elements that have class 'priceCell'
                            var Subtotal = 0;
                            //loop over the cells array and add to total price
                            for (var i = 0; i < priceCells.length; i++) {
                                var thisPrice = parseFloat(priceCells[i].innerHTML); //get inner text of this cell in number format
                                Subtotal = Subtotal + thisPrice;
                            };
                            Subtotal = Subtotal.toFixed(2);
                            $("#lblTotal").text(Subtotal);

                            var DiscountCells = document.getElementsByClassName("DiscountCell"); //returns a list with all the elements that have class 'priceCell'
                            var DiscountSubtotal = 0;
                            //loop over the cells array and add to total price
                            for (var i = 0; i < DiscountCells.length; i++) {
                                var thisPrice = parseFloat(DiscountCells[i].innerHTML); //get inner text of this cell in number format
                                DiscountSubtotal = DiscountSubtotal + thisPrice;
                            };
                            DiscountSubtotal = DiscountSubtotal.toFixed(2);
                            var DiscountAmt = parseFloat(DiscountSubtotal) - parseFloat(Subtotal);
                            $("#lblDiscountTotal").text(DiscountAmt.toFixed(2));
                            $("#lblPAckageValue").text($("#lblTotal").text());
                        }
                    }
                    var priceCells = document.getElementsByClassName("priceCell"); //returns a list with all the elements that have class 'priceCell'
                    var Subtotal = 0;
                    //loop over the cells array and add to total price
                    for (var i = 0; i < priceCells.length; i++) {
                        var thisPrice = parseFloat(priceCells[i].innerHTML); //get inner text of this cell in number format
                        Subtotal = Subtotal + thisPrice;
                    };
                    Subtotal = Subtotal.toFixed(2);
                    $("#lblTotal").text(Subtotal);

                    var DiscountCells = document.getElementsByClassName("DiscountCell"); //returns a list with all the elements that have class 'priceCell'
                    var DiscountSubtotal = 0;
                    //loop over the cells array and add to total price
                    for (var i = 0; i < DiscountCells.length; i++) {
                        var thisPrice = parseFloat(DiscountCells[i].innerHTML); //get inner text of this cell in number format
                        DiscountSubtotal = DiscountSubtotal + thisPrice;
                    };
                    DiscountSubtotal = DiscountSubtotal.toFixed(2);
                    var DiscountAmt = parseFloat(DiscountSubtotal) - parseFloat(Subtotal);
                    $("#lblDiscountTotal").text(DiscountAmt.toFixed(2));
                    $("#lblPAckageValue").text($("#lblTotal").text());
                }
                var PrecentageValue = $("#txtDiscountEnterd").val();
                if (PrecentageValue !== "") {
                    var textbox = document.getElementsByClassName("Discount");
                    for (var i = 0; i < textbox.length; i++) {
                        textbox[i].disabled = true;
                    };
                    TotalDiscountCalculation();
                }
                $("#txtServiceName").val("");
                $("#txtServiceName").focus();
                $("#txtPrice").val($("#lblTotal").text());
                //var FixedPrice = parseFloat($("#txtFixedPrice").val());
                //if (FixedPrice <= 0)
                //    $("#txtPrice").val($("#lblTotal").text());
            }
        }
    }
    return false;
}
function isNumeric(n) {
    return !isNaN(parseFloat(n)) && isFinite(n);
}
function QtyChange(SelectedRow) {
    ValueChanged(SelectedRow);
}
function DiscountChange(SelectedRow) {
    $("#ddlDiscountType").hide();
    $("#txtDiscountEnterd").hide();
    ValueChanged(SelectedRow);
}
function Calculation(DiscountType, Amount, PrecentageValue, row) {
    var CurrentDue = 0;
    if (CurrentDue == "" || CurrentDue == '' || CurrentDue == null)
        CurrentDue = 0;
    else
        CurrentDue = parseFloat(CurrentDue);
    if (DiscountType === "PER") {
        if (Amount> 0 && PrecentageValue> 0) {
            if (isNumeric(Amount) && isNumeric(PrecentageValue)) {
                if (parseFloat(PrecentageValue) <= 100) {
                    var PrecResult = percentage(PrecentageValue, Amount);
                    var NetAmount = (Amount - PrecResult);
                    row.cells[8].innerHTML = NetAmount;
                    var WithoutDiscountAmt = parseFloat(row.cells[10].innerHTML);
                    row.cells[6].innerHTML = parseFloat(WithoutDiscountAmt).toFixed(2) - parseFloat(NetAmount).toFixed(2);

                }
                else {
                    alert('Discount % shall not be more than 100% Or the total value of the Service');
                }
            }
        }
    }
    else {
        if (Amount.length > 0 && PrecentageValue.length > 0) {
            if (isNumeric(Amount) && isNumeric(PrecentageValue)) {
                if (parseFloat(PrecentageValue) <= parseFloat(Amount)) {
                    var PrecResult = Amount - PrecentageValue;
                    var NetAmount = (Amount - PrecentageValue);
                    NetAmount = Math.round((NetAmount + Number.EPSILON) * 100) / 100;
                    row.cells[8].innerHTML = NetAmount;
                    var WithoutDiscountAmt = parseFloat(row.cells[10].innerHTML);
                    row.cells[6].innerHTML = parseFloat(WithoutDiscountAmt).toFixed(2) - parseFloat(NetAmount).toFixed(2);
                }
                else {
                    alert('Discount % shall not be more than 100% Or the total value of the Service');
                }
            }
        }
    }
}
function isNumberKey(evt) {
    var charCode = (evt.which) ? evt.which : event.keyCode
    if (charCode > 32 && (charCode < 48 || charCode > 57) || (charCode == 32))

        return false;

    return true;
}
function percentage(percent, total) {
    return ((percent / 100) * total).toFixed(2)
}
function ValueChanged(SelectedRow) {
    var row = SelectedRow.parentNode.parentNode;
    var Qty = row.cells[3].getElementsByTagName("input")[0].value.replace(/ +/g, "");
    var Rate = row.cells[2].innerHTML;
    if (isNumeric(Qty) && isNumeric(Rate)) {
        var ToatalAmt = Qty * Rate;
        row.cells[8].innerHTML = ToatalAmt.toFixed(2);
        row.cells[10].innerHTML = ToatalAmt.toFixed(2);
    }
    var CalculationType = row.cells[5].getElementsByTagName("select")[0].value;
    var Amount = row.cells[8].innerHTML.replace(/ +/g, "");
    var PrecentageValue = row.cells[5].getElementsByTagName("input")[0].value.replace(/ +/g, "");
    Calculation(CalculationType, Amount, PrecentageValue, row);
    var priceCells = document.getElementsByClassName("priceCell"); //returns a list with all the elements that have class 'priceCell'
    var Subtotal = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < priceCells.length; i++) {
        var thisPrice = parseFloat(priceCells[i].innerHTML); //get inner text of this cell in number format
        Subtotal = Subtotal + thisPrice;
    };
    Subtotal = Subtotal.toFixed(2);
    $("#lblTotal").text(Subtotal);

    var DiscountCells = document.getElementsByClassName("DiscountCell"); //returns a list with all the elements that have class 'priceCell'
    var DiscountSubtotal = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < DiscountCells.length; i++) {
        var thisPrice = parseFloat(DiscountCells[i].innerHTML); //get inner text of this cell in number format
        DiscountSubtotal = DiscountSubtotal + thisPrice;
    };
    DiscountSubtotal = DiscountSubtotal.toFixed(2);
    var DiscountAmt = parseFloat(DiscountSubtotal) - parseFloat(Subtotal);
    $("#lblDiscountTotal").text(DiscountAmt.toFixed(2));
    $("#lblPAckageValue").text($("#lblTotal").text());
    var BedQty = 0;
    var textbox = document.getElementsByClassName("BedQty");
    for (var i = 0; i < textbox.length; i++) {
        var thisPrice = parseFloat(textbox[i].value);
        BedQty = BedQty + thisPrice;
    };
    if (BedQty > 0)
        $("#txtStayDays").val(BedQty);

    var FixedPrice = parseFloat($("#txtFixedPrice").val());
    $("#txtPrice").val($("#lblTotal").text());
    //if (FixedPrice <= 0)
    //    $("#txtPrice").val($("#lblTotal").text());

}
function DeleteOrdersRow(SelectedRow) {
    var myrow = SelectedRow.parentNode.parentNode;
    var rowIndex = myrow.rowIndex;
    document.getElementById("tblIPPackageMaster").deleteRow(myrow.rowIndex);
    var rowCount = document.getElementById("tblIPPackageMaster").tBodies.length;
    ValueChanged(SelectedRow);
    return false;
}
function TotalDiscountCalculation() {
    var CalculationType = $("#ddlDiscountType").val();
    var Amount = $("#lblTotal").text();
    var PrecentageValue = $("#txtDiscountEnterd").val();
    if (CalculationType === "PER") {
        if (Amount.length > 0 && PrecentageValue.length > 0) {
            if (isNumeric(Amount) && isNumeric(PrecentageValue)) {
                if (parseFloat(PrecentageValue) <= 100) {
                    var PrecResult = percentage(PrecentageValue, Amount);
                    $("#lblDiscountTotal").text(PrecResult);
                    var NetAmount = (Amount - PrecResult);
                    $("#lblPAckageValue").text(NetAmount);
                }
                else {
                    alert('Discount % shall not be more than 100% Or the total value of the Service');
                }
            }
        }
    }
    else {
        if (Amount.length > 0 && PrecentageValue.length > 0) {
            if (isNumeric(Amount) && isNumeric(PrecentageValue)) {
                if (parseFloat(PrecentageValue) <= parseFloat(Amount)) {
                    var PrecResult = (Amount - PrecentageValue);
                    $("#lblDiscountTotal").text(PrecentageValue);
                    $("#lblPAckageValue").text(PrecResult.toFixed(2));
                }
                else {
                    alert('Discount % shall not be more than 100% Or the total value of the Service');
                }
            }
        }
    }
    var textbox = document.getElementsByClassName("Discount");
    for (var i = 0; i < textbox.length; i++) {
        textbox[i].disabled = true;
    };
}
function GetDiseasesAutocomplete() {
    try {
        var SearchText = $("#txtReasonAdmission").val();
        if (SearchText != "") {
            $("#txtReasonAdmission").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: "/PackageSetup/GetDiseasesAutocomplete",
                        type: "GET",
                        data: {
                            Search: request.term
                        },
                        dataType: "json",
                        success: function (data) {
                            response($.map(data, function (el) {
                                return {
                                    label: el.DiseasesName,
                                    value: el.SeqID
                                };
                            }));
                        }
                    });
                },
                focus: function (event, ui) {
                    event.preventDefault();
                },
                select: function (event, ui) {
                    $("#txtReasonAdmission").val(ui.item.label);
                    $("#txtReasonAdmissionID").val(ui.item.value);
                    return false;
                },
                minLength: 0
            });
        }
        else {
            $("#txtReasonAdmissionID").val(0);
        }

    }
    catch (e) { console.log(e); }
}
function SavePackageCode() {
    var PackageCode = $("#txtAddPackageCode").val();
    if (PackageCode.length > 0) {
        $.ajax({
            url: "/PackageSetup/SavePackageCode",
            type: "GET",
            data: {
                PackageCode: PackageCode
            },
            dataType: "json",
            success: function (response) {
                $("#txtAddPackageCode").val("");
                $('#modal-PackageCode').modal('hide');
                alert(response);
            }
        });
    }
    else {
        alert("Please Enter Package Name");
    }
}
function SaveProcedureCode() {
    var ProcedureCode = $("#txtAddProcedureCode").val();
    if (ProcedureCode.length > 0) {
        $.ajax({
            url: "/PackageSetup/SaveProcedureCode",
            type: "GET",
            data: {
                ProcedureCode: ProcedureCode
            },
            dataType: "json",
            success: function (response) {
                $("#txtAddProcedureCode").val("");
                $('#modal-ProceduerCode').modal('hide');
                alert(response);
            }
        });
    }
    else {
        alert("Please Enter Package Name");
    }
}
function GetSavedPackageByPackegeId(SeqID) {
    $.ajax({
        url: "/PackageSetup/GetSavedPackageByPackegeId",
        type: "GET",
        dataType: "json",
        data: {
            PackageNameSeqId: SeqID
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            var isDiscount = false;
            $("#tblIPPackageMaster tbody").empty();
            $("#tblIPPackageMaster tfoot").empty();
            if (response.Header.length > 0) {
                for (PCHeader = 0; PCHeader < response.Header.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var SeqId = response.Header[PCHeader].SeqId;
                    var PackageName = response.Header[PCHeader].PackageName;
                    var PackageNameseqId = response.Header[PCHeader].PackageNameseqId;
                    var PackageCode = response.Header[PCHeader].PackageCode;
                    var PackageCodeSeqId = response.Header[PCHeader].PackageCodeSeqId;
                    var ProcedureName = response.Header[PCHeader].ProcedureName;
                    var ProcedureSeqId = response.Header[PCHeader].ProcedureSeqId;
                    var ProcedureCode = response.Header[PCHeader].ProcedureCode;
                    var ProcedureCodeSeqId = response.Header[PCHeader].ProcedureCodeSeqId;
                    var SpecilityName = response.Header[PCHeader].SpecilityName;
                    var SepicaltyCode = response.Header[PCHeader].SepicaltyCode;
                    var SepicaltyId = response.Header[PCHeader].SepicaltyId;
                    var GroupTypeName = response.Header[PCHeader].GroupTypeName;
                    var GroupTypeId = response.Header[PCHeader].GroupTypeId;
                    var GroupName = response.Header[PCHeader].GroupName;
                    var GroupNameSeqId = response.Header[PCHeader].GroupNameSeqId;
                    var Diseases = response.Header[PCHeader].Diseases;
                    var ReasonAdmissionID = response.Header[PCHeader].ReasonAdmissionID;

                    var DrugPackageInclude = response.Header[PCHeader].DrugPackageInclude;
                    var DrugPackageValue = response.Header[PCHeader].DrugPackageValue;
                    var Discount = response.Header[PCHeader].Discount;
                    var StatusText = response.Header[PCHeader].StatusText;
                    var StatusID = response.Header[PCHeader].StatusID;
                    var Price = response.Header[PCHeader].Price;
                   // var StayDays = response.Header[PCHeader].StayDays;
                    var OutsidePackage = response.Header[PCHeader].OutsidePackage;
                    var DiscountAmt = response.Header[PCHeader].DiscountAmt;
                    var CategoryCode = response.Header[PCHeader].CategoryCode;
                    $("#txtSpeciltyID").val(SepicaltyId);
                    $("#txtSeqId").val(SeqId);
                    $("#lblSpecialty").text(SpecilityName);
                    $("#lblSpecialtyCode").text(SepicaltyCode);
                    $("#lblPackageName").text(PackageName);
                    $("#txtPackageName").val(PackageName);
                    $("#txtPackageID").val(PackageNameseqId);
                    $("#txtPackageCode").val(PackageCode);
                    $("#lblPackageCode").text(PackageCode);
                    $("#lblProcedure").text(ProcedureName);
                    $("#txtPackageCodeID").val(PackageCodeSeqId);
                    $("#txtProcedureName").val(ProcedureName);
                    $("#txtProcedureID").val(ProcedureSeqId);
                    $("#txtProcCode").val(ProcedureCode);
                    $("#lblProcedureCode").text(ProcedureCode);
                    $("#txtProcCodeID").val(ProcedureCodeSeqId);
                    $("#lblGroupType").text(GroupTypeName);
                    $("#lblGroupName").text(GroupName);
                    $("#txtCatDiscount").val(DiscountAmt);
                    $("#txtCategoryCode").val(CategoryCode);
                    if (Price !== '') {
                        Price = parseFloat(Price);
                        $("#txtPrice").val(Price);
                        $("#txtFixedPrice").val(Price);
                        document.getElementById('txtPrice').disabled = true;
                    }
                    else {
                        $("#txtPrice").val('');
                        document.getElementById('txtPrice').disabled = false;
                    }
                    $("#drpGroupTypeFilter").val(GroupTypeId);
                    $("#txtSearchGroupMaster").val(GroupName);
                    var Property = $("#drpGroupTypeFilter" + " option").filter(function () {
                        return this.value == GroupTypeId
                    }).val();
                    $("#drpGroupTypeFilter").val(Property);
                    $("#hidMappingGroupId").val(GroupNameSeqId);
                    var OutsidePackageProperty = $("#ddlOutsidePackage" + " option").filter(function () {
                        return this.value == OutsidePackage
                   }).val();
                    $("#ddlOutsidePackage").val(OutsidePackageProperty);
                    $("#txtReasonAdmission").val(Diseases);
                    $("#txtReasonAdmissionID").val(ReasonAdmissionID);
                    if (DrugPackageInclude == true)
                        $("#chkExclDrugPackage").prop("checked", true);
                    else
                        $("#chkExclDrugPackage").prop("checked", false);
                    if (parseFloat(DrugPackageValue)>0)
                        $("#txtDrugPackageValue").val(DrugPackageValue);
                    if (parseFloat(Discount)>0)
                       $("#txtDiscount").val(Discount);
                    if (StatusID === 3)
                        $("#chkExclInactivate").prop("checked", true);
                }
            }
            if (response.Details.length > 0) {
                for (PCHeader = 0; PCHeader < response.Details.length; PCHeader++) {
                    var TestName = response.Details[PCHeader].TestName;
                    var TestId = response.Details[PCHeader].ServiceSeqId;
                    var Rate = parseFloat(response.Details[PCHeader].Qty) * parseFloat(response.Details[PCHeader].Rate);
                    var DiscountType = response.Details[PCHeader].DiscountType;
                    var DiscountAmount = response.Details[PCHeader].DiscountAmount;
                    var DiscountRate = response.Details[PCHeader].DiscountRate;
                    var html = "";
                    var $tr = $('#tblIPPackageMaster tr[data-id="' + TestName + '"]');
                    if ($tr.length === 0) {
                        html += "<tr data-id=\"" + TestName + "\">";
                        html += "<td style='display:none;'>" + TestId + "</td>";//0
                        html += "<td>" + TestName + "</td>";//1
                        html += "<td>" + response.Details[PCHeader].Rate + "</td>";//2
                        if (response.Details[PCHeader].IsBedService==true)
                            html += "<td><input class='BedQty' value='" + response.Details[PCHeader].Qty + "' style='height:28px;width:50px;margin-top: 5px;text-align:center' type=\"Text\" onchange='QtyChange(this);' onkeypress='return isNumberKey(event)'></td>";//3
                        else
                            html += "<td><input  value='" + response.Details[PCHeader].Qty + "' style='height:28px;width:50px;margin-top: 5px;text-align:center' type=\"Text\" onchange='QtyChange(this);' onkeypress='return isNumberKey(event)'></td>";//3

                        html += "<td  style='padding-top:0px'>" + response.Details[PCHeader].UOM + "</td>";//4
                        if (response.Details[PCHeader].Discount > 0) {
                            isDiscount = true;
                            if (DiscountType == "PER") {
                                html += "<td style='width:15%;'><Select style='height:24px;margin-left: 11px;height: 28px;margin-top: 5px;width: 55px;'  onchange='ValueChanged(this);'><option Value='PER'>PER</option><option Value='LS'>LS</option></Select>&nbsp;&nbsp;&nbsp";
                                html += "<input value=" + response.Details[PCHeader].Discount + " style='height:24px;margin-left: 0px;height: 29px;margin-top: 5px;width: 55px;' type=\"Text\" onkeypress='return isNumberKeyDis(event)' onchange='DiscountCalculate(this);'></td>";
                            }
                            else {
                                html += "<td style='width:15%;'><Select style='height:24px;margin-left: 11px;height: 28px;margin-top: 5px;width: 55px;'  onchange='ValueChanged(this);'><option Value='LS'>LS</option><option Value='PER'>PER</option></Select>&nbsp;&nbsp;&nbsp";
                                html += "<input value=" + response.Details[PCHeader].Discount + " style='height:24px;margin-left: 0px;height: 29px;margin-top: 5px;width: 55px;' type=\"Text\" onkeypress='return isNumberKeyDis(event)' onchange='DiscountCalculate(this);'></td>";
                            }
                        }
                        else {
                            if (DiscountType == "PER") {
                                html += "<td style='width:15%;'><Select style='height:24px;margin-left: 11px;height: 28px;margin-top: 5px;width: 55px;'  onchange='ValueChanged(this);'><option Value='PER'>PER</option><option Value='LS'>LS</option></Select>&nbsp;&nbsp;&nbsp";
                                html += "<input value='' style='height:24px;margin-left: 0px;height: 29px;margin-top: 5px;width: 55px;' type=\"Text\" onkeypress='return isNumberKeyDis(event)' onchange='DiscountCalculate(this);'></td>";
                            }
                            else {
                                html += "<td style='width:15%;'><Select style='height:24px;margin-left: 11px;height: 28px;margin-top: 5px;width: 55px;'  onchange='ValueChanged(this);'><option Value='LS'>LS</option><option Value='PER'>PER</option></Select>&nbsp;&nbsp;&nbsp";
                                html += "<input value='' style='height:24px;margin-left: 0px;height: 29px;margin-top: 5px;width: 55px;' type=\"Text\" onkeypress='return isNumberKeyDis(event)' onchange='DiscountCalculate(this);'></td>";
                            }
                        }
                        html += "<td  style='text-align:right;padding-top:19px;'>" + DiscountRate + "</td>";//6
                        if (response.Details[PCHeader].IsChangeQty == true)
                            html += "<td> <label class='switch' style='margin-left: 4px; margin-top: 13px;'><input checked type=\"checkbox\" onchange='OnChangeQtyCheckBox(this);'><span class='slider'></span></label></td>";//7
                        else
                            html += "<td> <label class='switch' style='margin-left: 4px; margin-top: 13px;'><input type=\"checkbox\" onchange='OnChangeQtyCheckBox(this);'><span class='slider'></span></label></td>";//7

                        html += "<td class='priceCell' style='text-align:right;padding-top:19px;'>" + response.Details[PCHeader].PackageRate + "</td>";//8
                        html += "<td>";
                        html += "<img src='../Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'>";
                        html += "</td>";//7
                        html += "<td class='DiscountCell' style='text-align:right;padding-top:19px;display:none;'>" + Rate.toFixed(2) + "</td>";//10
                        if (response.Details[PCHeader].IsBedService == true)
                            html += "<td  style='text-align:right;padding-top:19px;display:none;'>" + true + "</td>";//11
                        else
                            html += "<td  style='text-align:right;padding-top:19px;display:none;'>" + false + "</td>";//11

                        html += "</tr>";
                        $tr = $('#tblIPPackageMaster tr[data-id="' + TestName + '"]');
                        $("#tblIPPackageMaster tbody").append(html);
                        html = "";
                    }
                }
                var tblOrder = document.getElementById("tblIPPackageMaster");
                var rowtblOrder = tblOrder.rows.length;
                var Predefindhtml = "<tr><td>Total</td>";//0
                Predefindhtml += "<td></td>";//1
                Predefindhtml += "<td></td>";//2
                Predefindhtml += "<td></td>";//3
                Predefindhtml += "<td></td>";//4
                Predefindhtml += "<td></td>";//5
                Predefindhtml += "<td></td>";//5
                Predefindhtml += "<td style='text-align:right;'><lable id='lblTotal'></label></td>";//6
                Predefindhtml += "<td></td></tr>";//7

                Predefindhtml += "<tr><td>Discount</td>";//0
                if (isDiscount == true)
                    Predefindhtml += "<td><Select style='display:none;' id='ddlDiscountType'  onchange='TotalDiscountCalculation(this);'><option Value='PER'>PER</option><option Value='LS'>LS</option></Select></td>";//1
                else
                    Predefindhtml += "<td><Select  id='ddlDiscountType'  onchange='TotalDiscountCalculation(this);'><option Value='PER'>PER</option><option Value='LS'>LS</option></Select></td>";//1
                Predefindhtml += "<td></td>";//2
                Predefindhtml += "<td></td>";//3
                if (isDiscount == true)
                    Predefindhtml += "<td><input  id='txtDiscountEnterd' name='Discount' type=\"Text\" style='width:54px;display:none;' onkeypress='return isNumberKey(event)' onchange='TotalDiscountCalculation(this);'></td>";//4
                else
                    Predefindhtml += "<td><input id='txtDiscountEnterd' name='Discount' type=\"Text\" style='width:54px;' onkeypress='return isNumberKey(event)' onchange='TotalDiscountCalculation(this);'></td>";//4
                Predefindhtml += "<td></td>";//5
                Predefindhtml += "<td></td>";//5
                Predefindhtml += "<td style='text-align:right;'><lable id='lblDiscountTotal'></label></td>";//6
                Predefindhtml += "<td></td></tr>";//7

                Predefindhtml += "<tr><td>Package Value</td>";//0
                Predefindhtml += "<td></td>";//1
                Predefindhtml += "<td></td>";//2
                Predefindhtml += "<td></td>";//3
                Predefindhtml += "<td></td>";//4
                Predefindhtml += "<td></td>";//5
                Predefindhtml += "<td></td>";//5
                Predefindhtml += "<td style='text-align:right;'><lable id='lblPAckageValue'></label></td>";//6
                Predefindhtml += "<td></td></tr>";//7
                $("#tblIPPackageMaster tfoot").append(Predefindhtml);

                var priceCells = document.getElementsByClassName("priceCell"); //returns a list with all the elements that have class 'priceCell'
                var Subtotal = 0;
                //loop over the cells array and add to total price
                for (var i = 0; i < priceCells.length; i++) {
                    var thisPrice = parseFloat(priceCells[i].innerHTML); //get inner text of this cell in number format
                    Subtotal = Subtotal + thisPrice;
                };
                Subtotal = Subtotal.toFixed(2);
                $("#lblTotal").text(Subtotal);

                var DiscountCells = document.getElementsByClassName("DiscountCell"); //returns a list with all the elements that have class 'priceCell'
                var DiscountSubtotal = 0;
                //loop over the cells array and add to total price
                for (var i = 0; i < DiscountCells.length; i++) {
                    var thisPrice = parseFloat(DiscountCells[i].innerHTML); //get inner text of this cell in number format
                    DiscountSubtotal = DiscountSubtotal + thisPrice;
                };
                DiscountSubtotal = DiscountSubtotal.toFixed(2);
                var DiscountAmt = parseFloat(DiscountSubtotal) - parseFloat(Subtotal);
                $("#lblDiscountTotal").text(DiscountAmt.toFixed(2));
                $("#lblPAckageValue").text($("#lblTotal").text());
                $("#txtBedCategory").val("");
                $("#txtBedCateId").val("");
                $("#txtBedCateRate").val("");


                var BedQty = 0;
                var textbox = document.getElementsByClassName("BedQty");
                for (var i = 0; i < textbox.length; i++) {
                    var thisPrice = parseFloat(textbox[i].value);
                    BedQty = BedQty + thisPrice;
                };
                if (BedQty > 0)
                    $("#txtStayDays").val(BedQty);
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
}
function GetBedCategoryAutocomplete() {
    try {
        var SearchText = $("#txtBedCategory").val();
        if (SearchText != "") {
            $("#txtBedCategory").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: "/PackageSetup/GetBedCategoryAutocomplete",
                        type: "GET",
                        data: {
                            Search: request.term
                        },
                        dataType: "json",
                        success: function (data) {
                            response($.map(data, function (el) {
                                return {
                                    label: el.HIS_M_BedCategoryName,
                                    value: el.HIS_M_BedCategoryID,
                                    type: el.HIS_M_Category_Rate
                                };
                            }));
                        }
                    });
                },
                focus: function (event, ui) {
                    event.preventDefault();
                },
                select: function (event, ui) {
                    $("#txtBedCategory").val(ui.item.label);
                    $("#txtBedCateId").val(ui.item.value);
                    $("#txtBedCateRate").val(ui.item.type);
                    var TestName = $("#txtBedCategory").val();
                    var TestRate = $("#txtBedCateRate").val();
                    var TestId = $("#txtBedCateId").val();
                    OnBedCategoryChange(TestName, TestRate, TestId);
                    return false;
                },
                minLength: 0
            });
        }
        else {
            $("#txtBedCateId").val(0);
        }

    }
    catch (e) { console.log(e); }
}
function OnBedCategoryChange(TestName, TestRate, TestId) {
    var html = "";
    var DiscountValue = parseFloat($("#txtCatDiscount").val());
    var $tr = $('#tblIPPackageMaster tr[data-id="' + TestName + '"]');
    if ($tr.length === 0) {
        var IPRate = TestRate;
        html += "<tr data-id=\"" + TestName + "\">";
        html += "<td style='display:none;'>" + TestId + "</td>";//0
        html += "<td>" + TestName + "</td>";//1
        html += "<td>" + IPRate + "</td>";//2
        html += "<td><input class='BedQty' value='1' style='height:28px;width:50px;margin-top: 5px;text-align:center' type=\"Text\" onchange='QtyChange(this);' onkeypress='return isNumberKey(event)'></td>";//3
        html += "<td  style='padding-top:0px'></td>";//4 
        html += "<td style='width:15%;'><Select style='height:24px;margin-left: 11px;height: 28px;margin-top: 5px;width: 55px;'  onchange='ValueChanged(this);'><option Value='PER'>PER</option><option Value='LS'>LS</option></Select>&nbsp;&nbsp;&nbsp";
        html += "<input value='" + DiscountValue + "' style='height:24px;margin-left: 0px;height: 29px;margin-top: 5px;width: 55px;' type=\"Text\" onkeypress='return isNumberKeyDis(event)' onchange='ValueChanged(this);'></td>";//5
        html += "<td  style='text-align:right;padding-top:19px;'></td>";//6
        html += "<td> <label class='switch' style='margin-left: 4px; margin-top: 13px;'><input type=\"checkbox\" onchange='OnChangeQtyCheckBox(this);'><span class='slider'></span></label></td>";//7
        html += "<td class='priceCell' style='text-align:right;padding-top:19px;'>" + IPRate + "</td>";//8
        html += "<td>";
        html += "<img src='../Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'>";
        html += "</td>";//9
        html += "<td class='DiscountCell' style='text-align:right;padding-top:19px;display:none;'>" + IPRate + "</td>";//10
        html += "<td  style='text-align:right;padding-top:19px;display:none;'>" + true + "</td>";//11
        html += "</tr>";
        $tr = $('#tblIPPackageMaster tr[data-id="' + TestName + '"]');
        $("#tblIPPackageMaster tbody").append(html);
        html = "";

        var tblOrder = document.getElementById("tblIPPackageMaster");
        var rowtblOrder = tblOrder.rows.length;
        if (rowtblOrder === 2) {
            var Predefindhtml = "<tr><td>Total</td>";//0
            Predefindhtml += "<td></td>";//1
            Predefindhtml += "<td></td>";//2
            Predefindhtml += "<td></td>";//3
            Predefindhtml += "<td></td>";//4
            Predefindhtml += "<td></td>";//5
            Predefindhtml += "<td></td>";//5
            Predefindhtml += "<td style='text-align:right;'><lable id='lblTotal'></label></td>";//6
            Predefindhtml += "<td></td></tr>";//7

            Predefindhtml += "<tr><td>Discount</td>";//0
            Predefindhtml += "<td><Select style='display:none;' id='ddlDiscountType'  onchange='TotalDiscountCalculation(this);'><option Value='PER'>PER</option><option Value='LS'>LS</option></Select></td>";//1
            Predefindhtml += "<td></td>";//2
            Predefindhtml += "<td></td>";//3
            Predefindhtml += "<td><input id='txtDiscountEnterd' name='Discount' type=\"Text\" style='width:54px;display:none;' onkeypress='return isNumberKey(event)' onchange='TotalDiscountCalculation(this);'></td>";//4
            Predefindhtml += "<td></td>";//5
            Predefindhtml += "<td></td>";//5
            Predefindhtml += "<td style='text-align:right;'><lable id='lblDiscountTotal'></label></td>";//6
            Predefindhtml += "<td></td></tr>";//7

            Predefindhtml += "<tr><td>Package Value</td>";//0
            Predefindhtml += "<td></td>";//1
            Predefindhtml += "<td></td>";//2
            Predefindhtml += "<td></td>";//3
            Predefindhtml += "<td></td>";//4
            Predefindhtml += "<td></td>";//5
            Predefindhtml += "<td></td>";//5
            Predefindhtml += "<td style='text-align:right;'><lable id='lblPAckageValue'></label></td>";//6
            Predefindhtml += "<td></td></tr>";//7
            $("#tblIPPackageMaster tfoot").append(Predefindhtml);
        }
        for (k = 1; k < rowtblOrder; k++) {
            var rowOrder = tblOrder.rows[k];
            if (isNumeric(rowOrder.cells[0].innerHTML)) {
                var Rate = parseFloat(rowOrder.cells[2].innerHTML);
                var Qty = parseFloat(rowOrder.cells[3].getElementsByTagName("input")[0].value);
                var Discount = parseFloat(rowOrder.cells[5].getElementsByTagName("input")[0].value);
                var DiscountType = rowOrder.cells[5].getElementsByTagName("select")[0].value;
                if (isNumeric(Qty) && isNumeric(Rate)) {
                    var ToatalAmt = Qty * Rate;
                    rowOrder.cells[8].innerHTML = ToatalAmt.toFixed(2);
                    rowOrder.cells[10].innerHTML = ToatalAmt.toFixed(2);
                }
                Calculation(DiscountType, ToatalAmt, Discount, rowOrder);
                var priceCells = document.getElementsByClassName("priceCell"); //returns a list with all the elements that have class 'priceCell'
                var Subtotal = 0;
                //loop over the cells array and add to total price
                for (var i = 0; i < priceCells.length; i++) {
                    var thisPrice = parseFloat(priceCells[i].innerHTML); //get inner text of this cell in number format
                    Subtotal = Subtotal + thisPrice;
                };
                Subtotal = Subtotal.toFixed(2);
                $("#lblTotal").text(Subtotal);

                var DiscountCells = document.getElementsByClassName("DiscountCell"); //returns a list with all the elements that have class 'priceCell'
                var DiscountSubtotal = 0;
                //loop over the cells array and add to total price
                for (var i = 0; i < DiscountCells.length; i++) {
                    var thisPrice = parseFloat(DiscountCells[i].innerHTML); //get inner text of this cell in number format
                    DiscountSubtotal = DiscountSubtotal + thisPrice;
                };
                DiscountSubtotal = DiscountSubtotal.toFixed(2);
                var DiscountAmt = parseFloat(DiscountSubtotal) - parseFloat(Subtotal);
                $("#lblDiscountTotal").text(DiscountAmt.toFixed(2));
                $("#lblPAckageValue").text($("#lblTotal").text());
            }
        }
        var priceCells = document.getElementsByClassName("priceCell"); //returns a list with all the elements that have class 'priceCell'
        var Subtotal = 0;
        //loop over the cells array and add to total price
        for (var i = 0; i < priceCells.length; i++) {
            var thisPrice = parseFloat(priceCells[i].innerHTML); //get inner text of this cell in number format
            Subtotal = Subtotal + thisPrice;
        };
        Subtotal = Subtotal.toFixed(2);
        $("#lblTotal").text(Subtotal);

        var DiscountCells = document.getElementsByClassName("DiscountCell"); //returns a list with all the elements that have class 'priceCell'
        var DiscountSubtotal = 0;
        //loop over the cells array and add to total price
        for (var i = 0; i < DiscountCells.length; i++) {
            var thisPrice = parseFloat(DiscountCells[i].innerHTML); //get inner text of this cell in number format
            DiscountSubtotal = DiscountSubtotal + thisPrice;
        };
        DiscountSubtotal = DiscountSubtotal.toFixed(2);
        var DiscountAmt = parseFloat(DiscountSubtotal) - parseFloat(Subtotal);
        $("#lblDiscountTotal").text(DiscountAmt.toFixed(2));
        $("#lblPAckageValue").text($("#lblTotal").text());
        $("#txtBedCategory").val("");
        $("#txtBedCateId").val("");
        $("#txtBedCateRate").val("");

       
        var BedQty = 0;
        var textbox = document.getElementsByClassName("BedQty");
        for (var i = 0; i < textbox.length; i++) {
            var thisPrice = parseFloat(textbox[i].value);
            BedQty = BedQty + thisPrice;
        };
        if (BedQty > 0)
            $("#txtStayDays").val(BedQty);

        var FixedPrice = parseFloat($("#txtFixedPrice").val());
        $("#txtPrice").val($("#lblTotal").text());
        //if (FixedPrice <= 0)
        //    $("#txtPrice").val($("#lblTotal").text());
    }
}
function SavePackageMaster(IsStatus) {
    if (ValdiationforSavePackage()) {
        var PackageNameSeqId = parseInt($("#txtPackageID").val());
        var PackageCodeSeqId = $("#txtPackageCodeID").val();

        if (PackageCodeSeqId === '')
            PackageCodeSeqId = 0;
        else
            PackageCodeSeqId = parseInt($("#txtPackageCodeID").val());

        var ProcedureSeqId = $("#txtProcedureID").val();
        if (ProcedureSeqId === '')
            ProcedureSeqId = 0;
        else
            ProcedureSeqId = parseInt($("#txtProcedureID").val());

        var ProcedureCodeSeqId = $("#txtProcedureID").val();
        if (ProcedureCodeSeqId === '')
            ProcedureCodeSeqId = 0;
        else
            ProcedureCodeSeqId = parseInt($("#txtProcedureID").val());

        var Price = $("#txtPrice").val();
        if (Price === '')
            Price = 0;
        else
            Price = parseInt($("#txtPrice").val());

        var SepicaltyId = $("#txtSpeciltyID").val();
        if (SepicaltyId === '')
            SepicaltyId = 0;
        else
            SepicaltyId = parseInt($("#txtSpeciltyID").val());


        var GroupTypeId = parseInt($("#drpGroupTypeFilter").val());

        var GroupNameSeqId = $("#hidMappingGroupId").val();
        if (GroupNameSeqId === '')
            GroupNameSeqId = 0;
        else
            GroupNameSeqId = parseInt($("#hidMappingGroupId").val());
        var ReasonAdmissionID = 0;

        var StayDays = 0;
        if ($("#txtStayDays").val() != "")
            StayDays = parseInt($("#txtStayDays").val());
        var DrugPackageInclude = false;
        
        if ($("#chkExclDrugPackage").is(':checked')) {
            DrugPackageInclude = true;
        }
        var DrugPackageValue = $("#txtDrugPackageValue").val();
        if (DrugPackageValue === '')
            DrugPackageValue = 0;
        else
            DrugPackageValue = parseFloat(DrugPackageValue);

        var Discount = 0;
        var Discount = $("#txtDiscount").val();
        if (Discount === '')
            Discount = 0;
        else
            Discount = parseFloat(Discount);
        var OutsidePackage = parseInt($("#ddlOutsidePackage").val());
        var EffectiveDatetime = "";
       
        if ($("#txtReasonAdmission").val() !== '')
            ReasonAdmissionID = parseInt($("#txtReasonAdmissionID").val());
        var StatusID = 2;
        if (IsStatus) {
            StatusID = 1;
            if ($("#chkExclInactivate").is(':checked')) {
                StatusID = 3;
            }
        }
        var CategoryCode = $("#txtCategoryCode").val();
        var OrderDeatils = new Array();
        var tblOrder = document.getElementById("tblIPPackageMaster");
        var rowtblOrder = tblOrder.rows.length;
        var CheckPreAndRefDoc = 0;
        for (k = 1; k < rowtblOrder; k++) {
            var rowOrder = tblOrder.rows[k];
            var objDetails = new Object();
            if (isNumeric(rowOrder.cells[0].innerHTML)) {
                objDetails.PackageSeqId = 0;
                objDetails.ServiceSeqId = parseFloat(rowOrder.cells[0].innerHTML);
                objDetails.Rate = parseFloat(rowOrder.cells[2].innerHTML);
                objDetails.Qty = parseFloat(rowOrder.cells[3].getElementsByTagName("input")[0].value);
                objDetails.UOM = rowOrder.cells[4].innerHTML;
                objDetails.Discount = parseFloat(rowOrder.cells[5].getElementsByTagName("input")[0].value);
                objDetails.IsChangeQty = false;
                var checkbox = rowOrder.cells[7].getElementsByTagName("input")[0];
                if ($(checkbox).is(':checked'))
                    objDetails.IsChangeQty = true;
                objDetails.PackageRate = parseFloat(rowOrder.cells[8].innerHTML);
                objDetails.IsActive = true;
                objDetails.IsBedService = false;
                if (rowOrder.cells[11].innerHTML == 'true')
                    objDetails.IsBedService = true;
                objDetails.DiscountType = rowOrder.cells[5].getElementsByTagName("select")[0].value;
                var DiscountAmt = rowOrder.cells[6].innerHTML;
                if (DiscountAmt !== "")
                    objDetails.DiscountAmount = parseFloat(DiscountAmt);
                else
                    objDetails.DiscountAmount = 0;
                OrderDeatils.push(objDetails);
            }
        }

        var sendJsonData = {
            SeqId: parseInt(sessionStorage.getItem("PackageSeqId")),
            PackageNameSeqId: PackageNameSeqId,
            PackageCodeSeqId: PackageCodeSeqId,
            ProcedureSeqId: ProcedureSeqId,
            ProcedureCodeSeqId: ProcedureCodeSeqId,
            Price: Price,
            SepicaltyId: SepicaltyId,
            GroupTypeId: GroupTypeId,
            GroupNameSeqId: GroupNameSeqId,
            ReasonAdmissionID: ReasonAdmissionID,
            StayDays: StayDays,
            DrugPackageInclude: DrugPackageInclude,
            DrugPackageValue: DrugPackageValue,
            Discount: Discount,
            EffectiveDatetime: EffectiveDatetime,
            StatusText: "",
            OutsidePackage: OutsidePackage,
            StatusID: StatusID,
            CategoryCode:CategoryCode,
            packageServiceDetails: OrderDeatils
        };
        $.ajax({
            url: "/PackageSetup/CreateNewPackageMaster",
            type: 'post',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (data) {
                alert(data);
                Cancel();
                var url = rootUrl + '/IPPackageMaster/IPPackageMaster';
                window.open(url, '_self');
            },
            complete: function () { $("#loading").css("display", "none"); },
            error: function () {
            }
        });
    }
}
function ValdiationforSavePackage() {
    var txt = "Required to fill the following field(s)";
    var opt = 0;
    var PackageName = $("#txtPackageName").val();
    if (PackageName === '') {
        txt += "\n - Please Enter Package";
        var opt = 1;
    }
    var PackageCode = $("#txtPackageCodeID").val();
    if (PackageCode === '') {
        txt += "\n - Please Enter Package Code";
        var opt = 1;
    }
    var Procedure = $("#txtProcedureID").val();
    if (Procedure === '') {
        txt += "\n - Please Enter Procedure";
        var opt = 1;
    }
    var ProcedureCode = $("#txtProcCodeID").val();
    if (ProcedureCode === '') {
        txt += "\n - Please Enter ProcedureCode";
        var opt = 1;
    }
    var Price = $("#txtPrice").val();
    if (Price === '') {
        txt += "\n - Please Enter Price";
        var opt = 1;
    }
    var StayDays = $("#txtStayDays").val();
    if (StayDays === '') {
        txt += "\n - Please Enter StayDays";
        var opt = 1;
    }
    var OutsidePackage = $("#ddlOutsidePackage :selected").text();
    if (OutsidePackage === '--Select--') {
        txt += "\n - Please Select Outside Package";
        var opt = 1;
    }
    var TypeText = $("#drpGroupTypeFilter :selected").text();
    var GroupName = $("#txtSearchGroupMaster").val();
    if (TypeText !== 'Self' && GroupName === '') {
        txt += "\n - Please Enter GroupName";
        var opt = 1;
    }
    if ($("#chkExclDrugPackage").is(':checked')) {
        
    }
    else {
        var DrugPackageValue = $("#txtDrugPackageValue").val();
        if (DrugPackageValue === '') {
            txt += "\n - Please Enter Drug Package Value";
            var opt = 1;
        }
    }
    var PackageTotalAmount = $("#lblPAckageValue").text();
    if (PackageTotalAmount !== '' && Price !== '') {
        Price = parseFloat($("#txtPrice").val());
        PackageTotalAmount = parseFloat($("#lblPAckageValue").text());
        if (PackageTotalAmount > Price) {
            txt += "\n - Package value shall not be more than Price value";
            var opt = 1;
        }
    }
    if (opt == "1") {
        alert(txt);
        $("#txtPackageName").focus();
        return false;
    }
    return true;
}
function GetOutsidePack() {
    try {
        $.ajax({
            type: "GET",
            url: "/PackageSetup/GetOutsidePack",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            async: true,
            success: function (response) {
                if (response.length > 0) {
                    //$("#drpGroupTypeFilter").append($("<option></option>").val(0).html("All"));
                    $.each(response, function (key, value) {
                        $("#ddlOutsidePackage").append($("<option></option>").val(value.SeqId).html(value.OutSidePack));
                    });
                }
            },
            failure: function (response) {
            },
            error: function (response) {
            }
        });
    }
    catch (e) { console.log(e); }
}
function Cancel() {
    $("#txtPackageName").val("");
    $("#txtPackageID").val("");
    $("#txtPackageCode").val("")
    $("#txtPackageCodeID").val("");
    $("#txtProcedureName").val("");
    $("#txtProcedureID").val("");
    $("#txtProcCode").val("");
    $("#txtProcCodeID").val("");
    $("#txtPrice").val("");
    $("#drpGroupTypeFilter").val("");
    $("#txtSearchGroupMaster").val("");
    $("#hidMappingGroupId").val("");
    $("#chkExclInactivate").prop("checked", false);
    $("#chkExclDrugPackage").prop("checked", false);
    $("#ddlOutsidePackage").val(0);
    $("#txtReasonAdmission").val('');
    $("#txtReasonAdmissionID").val('');
    $("#tblIPPackageMaster tbody").empty();
    $("#txtStayDays").val('');
    $("#tblIPPackageMaster tfoot").empty('');
}
function GetClinicDetails() {
    try {
        $.ajax({
            type: "GET",
            url: "/IPPackageMaster/GetClinicDetails",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            async: true,
            success: function (response) {
                if (response.length > 0) {
                    var ClinicName = response[0].ClinicName;
                    $("#lblPackageSetupClinicName").text(ClinicName);
                }
            },
            failure: function (response) {
            },
            error: function (response) {
            }
        });
    }
    catch (e) { console.log(e); }
}
function isNumberKeyDis(evt) {
    var charCode = (evt.which) ? evt.which : event.keyCode
    if (charCode > 32 && (charCode < 46 || charCode > 57) || (charCode == 32) || (charcode == 47))
        return false;

    return true;
}

