var rootImgUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
$(document).ready(function () {
    GetGroupTypeMaster();
    GetSavedPackage();
    GetClinicDetails();
    $("#btnUpdate").hide();
    $("#btnAddNew").show();
    GetPatientCategory();
});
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
function ShowSpecility() {
    $('#modal-Specility').modal({
        backdrop: 'static',
        keyboard: false
    })
}
function SavePackageName() {
    var PackageName = $("#txtAddPackageName").val();
    if (PackageName.length > 0) {
        $.ajax({
            url: "/IPPackageMaster/SavePackageName",
            type: "GET",
            data: {
                PackageName: PackageName
            },
            dataType: "json",
            success: function (response) {
                $("#txtAddPackageName").val("");
                $('#modal-PackageName').modal('hide');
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
                                    typename: el.GroupCode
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
                    $("#hidMappingGroupCode").val(ui.item.typename);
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
                                    type: el.Code,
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
                    $("#txtSpeciltyCode").val(ui.item.type);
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
function SavePackageMaster() {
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
        var DrugPackageInclude = false;
        var DrugPackageValue = 0;
        var Discount = 0;
        var EffectiveDatetime = "";
        var CategoryText = $("#ddlCategory :selected").text();
        var CategoryID = parseInt($("#ddlCategory").val());
        var SepicaltyCode = $("#txtSpeciltyCode").val();
        var sendJsonData = {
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
            SepicaltyCode: SepicaltyCode,
            CategoryText: CategoryText,
            CategoryID: CategoryID
        };
        $.ajax({
            url: "/IPPackageMaster/CreateNewPackageMaster",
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
function ValdiationforSavePackage() {
    var txt = "Required to fill the following field(s)";
    var opt = 0;

    var Specialty = $("#txtSpecilty").val();
    if (Specialty === '') {
        txt += "\n - Please Enter Specialty";
        var opt = 1;
    }
    var PackageName = $("#txtPackageName").val();
    if (PackageName === '') {
        txt += "\n - Please Enter Package";
        var opt = 1;
    }
    var Procedure = $("#txtProcedureName").val();
    if (Procedure === '') {
        txt += "\n - Please Enter Procedure";
        var opt = 1;
    }
    var TypeText = $("#drpGroupTypeFilter :selected").text();
    var GroupName = $("#txtSearchGroupMaster").val();
    if (TypeText !== 'Self' && GroupName === '') {
        txt += "\n - Please Enter Insurance/Compnay";
        var opt = 1;
    }
    if (opt == "1") {
        alert(txt);
        $("#txtSpecilty").focus();
        return false;
    }
    return true;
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
                    var Speciality_Name = response[PCHeader].Speciality_Name;
                    var PackageCode = response[PCHeader].PackageCode;
                    var ProcedureCode = response[PCHeader].ProcedureCode;
                    var CategoryCode = response[PCHeader].CategoryCode;

                    html += "<tr>";
                    html += "<td style='display:none;'>" + SeqId + "</td>";//0
                    html += "<td>" + Speciality_Name + "</td>";//1
                    html += "<td>" + PackageName + "</td>";//2
                    html += "<td>" + PackageCode + "</td>";//3
                    html += "<td>" + ProcedureCode + "</td>";//4
                    html += "<td>" + CategoryCode + "</td>";//5
                    html += "<td >" + GroupTypeName + "</td>";//6
                    html += "<td >" + GroupName + "</td>";//7
                    html += "<td >" + Price + "</td>";//8
                    html += "<td >" + StayDays + "</td>";//9
                    html += "<td style='text-align: center;'>";
                    html += "<button onclick='return SelectedPackageMaster(this)' class='btn btn-primary' style='cursor:pointer;'>" + StatusText + "</button</td>";//10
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
function GetClinicDetails() {
    try {
        $.ajax({
            type: "GET",
            url:"/IPPackageMaster/GetClinicDetails",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            async: true,
            success: function (response) {
                if (response.length > 0) {
                    var ClinicName = response[0].ClinicName;
                    $("#lblPackageClinicName").text(ClinicName);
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
function openPackageSetupEntry() {
    window.location.href = "/Packagesetup/Packagesetup";
}
function SelectedPackageMaster(selectedrow) {
    var row = selectedrow.parentNode.parentNode;
    var SeqId = parseFloat(row.cells[0].innerHTML);
    sessionStorage.setItem("PackageSeqId", SeqId);
    openPackageSetupEntry();
}
function GetPatientCategory() {
    try {
        $.ajax({
            type: "GET",
            url: "/PackageSetup/GetPatientCategoryDrp",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            async: true,
            success: function (response) {
                if (response.length > 0) {
                    $.each(response, function (key, value) {
                        $("#ddlCategory").append($("<option></option>").val(value.SeqID).html(value.Code));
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
