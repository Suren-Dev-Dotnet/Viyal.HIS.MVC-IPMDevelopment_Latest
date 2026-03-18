var rootImgUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
function SaveServiceCategory() {
    var ServiceCategoryName = $("#txtServiceCategoryName").val();
    if (ServiceCategoryName.length > 0) {
        var sendJsonData = {
            Category_Name: $("#txtServiceCategoryName").val(),
            IsActive: true,
            HospitalID: 0
        };
        $.ajax({
            url: "/api/LabSetupApi/SaveServiceCategory",
            type: 'POST',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response === 'Service Category Name Already Exists')
                    $('#modal-AddServiceName').modal('show');
                else {
                    $('#modal-AddServiceName').modal('hide');
                    $("#txtServiceCategoryName").val('');
                    GetServiceCategoryName();
                }
                alert(response);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
}
function SaveTestProperty() {
    var PropertyName = $("#txtAddProperty").val();
    if (PropertyName.length > 0) {
        var sendJsonData = {
            LISPropertyName: $("#txtAddProperty").val(),
            LisPropIsActive: true,
            HospitalID: 0
        };
        $.ajax({
            url: "/api/LabSetupApi/CreateNewProperty",
            type: 'POST',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response === 'Property Name Already Exists')
                    $('#modal-AddProperty').modal('show');
                else {
                    $('#modal-AddProperty').modal('hide');
                    $("#txtAddProperty").val('');
                    GetAllTestPropertyByHospital();
                }
                alert(response);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
}
function SaveLabTestUnits() {
    var Units = $("#txtAddUom").val();
    if (Units.length > 0) {
        var sendJsonData = {
            LIS_UNITS: $("#txtAddUom").val(),
            LIS_CREATEDBY: 0,
            LIS_MODIFIEDBY: 0,
            LIS_IsActive: true,
            HospitalID: 0
        };
        $.ajax({
            url: "/api/LabSetupApi/CreateLabUnits",
            type: 'POST',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response === 'UOM Already Exists')
                    $('#modal-AddUOM').modal('show');
                else {
                    $('#modal-AddUOM').modal('hide');
                    $("#txtAddUom").val('');
                    GetLabUnitTypes();
                }
                alert(response);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
}
function SaveLabServiceUom() {
    var Units = $("#txtAddServiceUom").val();
    if (Units.length > 0) {
        var sendJsonData = {
            LIS_UNITS: $("#txtAddServiceUom").val(),
            LIS_CREATEDBY: 0,
            LIS_MODIFIEDBY: 0,
            LIS_IsActive: true,
            HospitalID: 0
        };
        $.ajax({
            url: "/api/LabSetupApi/CreateServiceUom",
            type: 'POST',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response === 'UOM Already Exists')
                    $('#modal-AddServiceUOM').modal('show');
                else {
                    $('#modal-AddServiceUOM').modal('hide');
                    $("#txtAddServiceUom").val('');
                    GetAllServiceUom();
                }
                alert(response);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
}
function SaveSpecimenName() {
    var SpecimenName = $("#txtAddSpecimen").val();
    if (SpecimenName.length > 0) {
        var sendJsonData = {
            Lis_Samplename: $("#txtAddSpecimen").val(),
            Lis_Active: true,
            Lis_HospitalID: 0
        };
        $.ajax({
            url: "/api/LabSetupApi/CreateNewSpecimen",
            type: 'POST',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response === 'Specimen Name Already Exists')
                    $('#modal-AddSpecimen').modal('show');
                else {
                    $('#modal-AddSpecimen').modal('hide');
                    $("#txtAddSpecimen").val('');
                    GetSpecimen();
                }
                alert(response);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
}
function SaveContainerName() {
    var Container = $("#txtAddContainer").val();
    if (Container.length > 0) {
        var sendJsonData = {
            Lis_Tubename: $("#txtAddContainer").val(),
            Lis_Active: true,
            Lis_HospitalID: 0
        };
        $.ajax({
            url: "/api/LabSetupApi/CreateNewTubeContainer",
            type: 'POST',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response === 'Container Name Already Exists')
                    $('#modal-AddContainer').modal('show');
                else {
                    $('#modal-AddContainer').modal('hide');
                    $("#txtAddContainer").val('');
                    GetContainer();
                }
                alert(response);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
}
function SaveServiceMaster(IsClean) {
    if (ValdiationforTestMaster()) {
        var IsCalculated = false;
        if ($("#chkCalculate").is(':checked')) {
            IsCalculated = true;
        }
        var TestActive = false;
        if ($("#chkTestActive").is(':checked')) {
            TestActive = true;
        }
        var RATE_Enable = false;
        if ($("#chkEnableRate").is(':checked')) {
            RATE_Enable = true;
        }
        var QTY_Enable = false;
        if ($("#chkEnableQty").is(':checked')) {
            QTY_Enable = true;
        }
        var IsInterface = false;
        if ($("#chkInterface").is(':checked')) {
            IsInterface = true;
        }
        var OPRate = $("#txtOpRate").val();
        if (OPRate.length > 0) {
            OPRate = parseFloat($("#txtOpRate").val());
        }
        else {
            OPRate = 0;
        }
        var IPRate = $("#txtIpRate").val();
        if (IPRate.length > 0) {
            IPRate = parseFloat($("#txtIpRate").val());
        }
        else {
            IPRate = 0;
        }
        var serviceCategory = $('#drpServiceCategory :selected').text();
        var RequiredVolume = $("#txtTestQty").val();
        if (RequiredVolume.length > 0) {
            RequiredVolume = parseInt($("#txtTestQty").val());
        }
        else {
            RequiredVolume = 0;
        }
        var Property = $("#drpProperty").val();
        if (Property == "0")
            Property = "";
        else
            Property = $("#drpProperty :selected").text();

        var Gender = $("#drpTestGender").val();
        if (Gender == "0")
            Gender = "";
        else
            Gender = $("#drpTestGender :selected").text();

        var TestUom = $("#drpUom").val();
        if (TestUom == "0")
            TestUom = "";
        else
            TestUom = $("#drpUom :selected").text();

        var LabTestUom = $("#drpTestUom").val();
        if (LabTestUom == "0")
            LabTestUom = "";
        else
            LabTestUom = $("#drpTestUom :selected").text();

        var SampleRunAt = $("#drpSampleRunAt").val();
        if (SampleRunAt == "0")
            SampleRunAt = "";
        else
            SampleRunAt = $("#drpSampleRunAt :selected").text();

        var IsNABL = false;
        if ($("#chkNabl").is(':checked')) {
            IsNABL = true;
        }
        else {
            IsNABL = false;
        }
        var Method = $("#drpMethod").val();
        if (Method == "0")
            Method = "";
        else
            Method = $("#drpMethod :selected").text();

        var ProfileID = $("#txtProfileID").val();
        var PackageID = $("#txtPackageID").val();

        if (ProfileID == "") {
            ProfileID = 0;
        }

        if (PackageID == "") {
            PackageID = 0;
        }
           
        var PreDocRate = false;
        if ($("#chkTestPreDocRate").is(':checked')) {
            PreDocRate = true;
        }
        else {
            PreDocRate = false;
        }
        var RefDocRate = false;
        if ($("#chkTestRefDocRate").is(':checked')) {
            RefDocRate = true;
        }
        else {
            RefDocRate = false;
        }
        var RefRate = $("#txtRefDocAmt").val();
        if (RefRate !== "")
            RefRate = parseFloat($("#txtRefDocAmt").val());
        else
            RefRate = 0;

        var PreRate = $("#txtPreDocAmt").val();
        if (PreRate !== "")
            PreRate = parseFloat($("#txtPreDocAmt").val());
        else
            PreRate = 0;

        var HospitalRate = $("#txtHospitalAmt").val();
        if (HospitalRate !== "")
            HospitalRate = parseFloat($("#txtHospitalAmt").val());
        else
            HospitalRate = 0;

        var IsDoctorOnly = false;
        if ($("#chkIsDoctorOnly").is(':checked')) {
            IsDoctorOnly = true;
        }
        else {
            IsDoctorOnly = false;
        }
        var ServiceUom = $("#drpServiceUom").val();
        if (ServiceUom != "")
            ServiceUom = parseInt(ServiceUom);
        else
            ServiceUom = 0;

        var ComboArray = new Array();
        ComboArray.length = 0;
        var tblDrugSales = document.getElementById("tblComboValue");
        var rowtblDrugSales = tblDrugSales.rows.length;
        for (M = 1; M < rowtblDrugSales; M++) {
            var rowDrug = tblDrugSales.rows[M];
            var ObjectDetails = new Object();
            ObjectDetails.ComboName = rowDrug.cells[0].innerHTML;
            var checkbox = rowDrug.cells[1].getElementsByTagName("input");
            if ($(checkbox).is(':checked')) {
                ObjectDetails.IsDefault = true;
            }
            else {
                ObjectDetails.IsDefault = false;
            }
            ComboArray.push(ObjectDetails);
        }
        var sendJsonData = {
            TestName: $("#txtPreferredName").val(),
            TestAliasNames: $("#txtDisplayName").val(),
            TestShortCode: $("#txtShortName").val(),
            DeptType: parseInt($("#drpDepartment").val()),
            Sampletype: parseInt($("#drpSpecimen").val()),
            ContainerType: parseInt($("#drpContainer").val()),
            TestType: parseInt($("#drpLabType").val()),
            Gender: Gender,
            TestUom: TestUom,
            RequiredVolume: RequiredVolume,
            RequiredVolumeUom: LabTestUom,
            ContainerColor: $("#txtColor").val(),
            IsCalculated: IsCalculated,
            TestActive: TestActive,
            QTY_Enable: QTY_Enable,
            RATE_Enable: RATE_Enable,
            Outsourcelab_id: 0,
            Processingdays: $("#txtProcDay").val(),
            Period: $("#txtProcHour").val(),
            EffectiveDate: $("#txtTestEffectiveDate").val(),
            EffesctiveTime: $("#txtTestEffectiveTime").val(),
            SampleRunAt: SampleRunAt,
            ServiceId: parseFloat($("#drpServiceCategory").val()),
            OPRate: OPRate,
            IPRate: IPRate,
            TestTypeString: $("#drpLabType :selected").text(),
            TestProperty: Property,
            TestId: 0,
            ProcedureName: 0,
            TemplateID: 0,
            Radio_Modality: "",
            LabID: parseInt($('#drpTestLabName').val()),
            ComboArray: ComboArray,
            IsNABL: IsNABL,
            Method: Method,
            ProfileID: parseInt(ProfileID),
            PackageID: parseInt(PackageID),
            PreDocRate: PreDocRate,
            RefDocRate: RefDocRate,
            RefDoctorAmt: RefRate,
            PreDoctorAmt: PreRate,
            HospitalRate: HospitalRate,
            IsDoctorOnly: IsDoctorOnly,
            ServiceUom: ServiceUom,
            IsInterface: IsInterface
        };
        $.ajax({
            url: "/api/LabSetupApi/CreateNewTestMaster",
            type: 'post',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (data) {
                if (data !== "Preferred Name Already Exists") {
                    if (IsClean == true)
                        TestCancelAll();
                    GetAllServiceMasterByHospitalID();
                    GetProfileInSetup();
                    GetTestListInSetup();
                    GetPackageInSetup();
                    GetPackTestListInSetup();
                    GetPackageList();
                    GetProfileList();
                    alert(data);
                }
                else {
                    alert(data);
                }

            },
            complete: function () { $("#loading").css("display", "none"); },
            error: function () {
                loading = false;
            }
        });
    }
}
function TestCancelAll() {
    $("#txtPreferredName").val('');
    $("#txtDisplayName").val('');
    $("#txtShortName").val('');
    $("#drpDepartment").val(0);
    $("#drpSpecimen").val(0);
    $("#drpContainer").val(0);
    $("#drpProperty").val(0);
    $("#drpTestGender").val(0);
    $("#drpUom").val(0);
    $("#txtTestQty").val('');
    $("#drpTestUom").val(0);
    $("#drpServiceUom").val(0);
    $("#txtColor").val('');
    $("#txtProcDay").val('');
    $("#txtProcHour").val('');
    $("#txtTestEffectiveDate").val('');
    $("#txtTestEffectiveTime").val('');
    $("#drpSampleRunAt").val(0);
    $("#drpServiceCategory").val(0);
    $("#drpLabType").val(1);
    $("#txtOpRate").val('');
    $("#txtIpRate").val('');
    $("#txtProfileID").val('');
    $("#divOpIpRate").show();
    $("#drpProperty").prop("disabled", false);
    $("#drpUom").prop("disabled", false);
    $("#drpSpecimen").prop("disabled", false);
    $("#txtTestQty").prop("disabled", false);
    $("#drpTestUom").prop("disabled", false);
    $("#drpContainer").prop("disabled", false);
    $("#txtColor").prop("disabled", false);
    $("#drpTestGender").prop("disabled", false);
    $("#drpSampleRunAt").prop("disabled", false);
    $("#drpTestLabName").prop("disabled", false);
    $("#txtProcDay").prop("disabled", false);
    $("#txtProcHour").prop("disabled", false);
    $("#drpDepartment").prop("disabled", false);
    $("#chkCalculate").prop("disabled", false);
    document.getElementById("chkEnableRate").disabled = false;
    document.getElementById("chkEnableQty").disabled = false;
    $("#btnTestUpdate").hide();
    $("#divCalculate").show();
    $("#divEnableRate").show();
    $("#divEnableQty").show();
    $("#btnTestUpdate").hide();
    $("#btnTestAddNew").show();
    $("#btnTestSave").show();
    $('#drpRadCenterName').empty();
    $('#drpRadCenterName')
        .append($("<option></option>").val("0").text("--Select--"));
    //$('#drpTestLabName').empty();
    //$('#drpTestLabName')
    //    .append($("<option></option>").val("0").text("--Select--"));
    $("#TEffD").hide();
    $("#TEffT").hide();
    $("#tblComboValue tbody").empty();
    $("#divShowCombo").hide();
    $("#chkTestActive").prop("checked", false);
    $("#chkCalculate").prop("checked", false);
    $("#chkEnableRate").prop("checked", false);
    $("#chkEnableQty").prop("checked", false);
    $("#chkNabl").prop("checked", false);
    $("#drpMethod").val(0);
    $('#drpTestLabName').val("0");
    $("#hidTestID").val('');
    $("#chkTestRefDocRate").prop("checked", false);
    $("#chkTestPreDocRate").prop("checked", false);
    $("#chkIsDoctorOnly").prop("checked", false);
    $("#txtRefDocAmt").val('');
    $("#txtPreDocAmt").val('');
    $("#txtHospitalAmt").val('');
    $("#divRefDocAmt").hide();
    $("#divPerDocAmt").hide();
    $("#divRadRefDocAmt").hide();
    $("#divRadPerDocAmt").hide();
    $("#divHospitalAmt").hide();
    $("#divRadHospitalAmt").hide();
    $("#chkInterface").prop("checked", false);
    OnChangeIsActive();
    $('#tblReferanceValue tbody').empty();
    $('#tblTest tbody').empty();
    CancelReferenceValues();
}
function SearchPreferredName() {
    var ServiceName = $("#drpServiceCategory :selected").text();
    $("#txtPreferredName").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/api/LabSetupApi/ServiceFreeSearch",
                type: "GET",
                data: {
                    SearchTearm: request.term,
                    ServiceName: ServiceName
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el,
                            value: el
                        };
                    }));
                }
            });
        },
        focus: function (event, ui) {
            event.preventDefault();
            $("#txtPreferredName").val(ui.item.label);
        },
        select: function (event, ui) {
            // $("#txtDrugSearch").prop('disabled', true);
            $("#txtPreferredName").val(ui.item.label);
            return false;
        },
        minLength: 0
    });
}
function TestAliasNamesFreeSearch() {
    var ServiceName = $("#drpServiceCategory :selected").text();
    $("#txtDisplayName").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/api/LabSetupApi/TestAliasNamesFreeSearch",
                type: "GET",
                data: {
                    SearchTearm: request.term,
                    ServiceName: ServiceName
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el,
                            value: el
                        };
                    }));
                }
            });
        },
        focus: function (event, ui) {
            event.preventDefault();
            $("#txtDisplayName").val(ui.item.label);
        },
        select: function (event, ui) {
            // $("#txtDrugSearch").prop('disabled', true);
            $("#txtDisplayName").val(ui.item.label);
            GetTestDetailsByDisplayName();
            

            return false;
        },
        minLength: 0
    });
}
function TestShortCodeFreeSearch() {
    var ServiceName = $("#drpServiceCategory :selected").text();
    $("#txtShortName").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/api/LabSetupApi/TestShortCodeFreeSearch",
                type: "GET",
                data: {
                    SearchTearm: request.term,
                    ServiceName: ServiceName
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el,
                            value: el
                        };
                    }));
                }
            });
        },
        focus: function (event, ui) {
            event.preventDefault();
            $("#txtShortName").val(ui.item.label);
        },
        select: function (event, ui) {
            // $("#txtDrugSearch").prop('disabled', true);
            $("#txtShortName").val(ui.item.label);
            return false;
        },
        minLength: 0
    });
}
function CreateNewLisTestUOM() {
    var Units = $("#txtAddTestUom").val();
    if (Units.length > 0) {
        var sendJsonData = {
            TestUomID: 0,
            TestUomName: $("#txtAddTestUom").val(),
            HospitalID: 0
        };
        $.ajax({
            url: "/api/LabSetupApi/CreateNewLisTestUOM",
            type: 'POST',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response === 'UOM Already Exists')
                    $('#modal-AddTestUOM').modal('show');
                else {
                    $('#modal-AddTestUOM').modal('hide');
                    $("#txtAddTestUom").val('');
                    GetTestUomByHospital();
                }
                alert(response);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
}
function GetAllServiceMasterByHospitalID() {
    var ServiceName = $("#drpServiceCategory :selected").text();
    $.ajax({
        url: rootUrl + "/api/LabSetupApi/GetAllServiceMasterByHospitalID",
        type: "GET",
        data: {
            ServiceName: ServiceName
        },
        dataType: "json",
        success: function (response) {
            var html = "";
            var Sno = 0;
            $("#tblAllServiceMaster tbody").empty();
            $("#tblActiveAllServiceMaster tbody").empty();
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var TestId = response[PCHeader].TestId;
                    var TestName = response[PCHeader].TestName;
                    var TestAliasNames = response[PCHeader].TestAliasNames;
                    var TestShortCode = response[PCHeader].TestShortCode;
                    var TestTypeString = response[PCHeader].TestTypeString;
                    var OPRate = response[PCHeader].OPRate;
                    var IPRate = response[PCHeader].IPRate;
                    var Samnple = response[PCHeader].Samnple;
                    var TubeName = response[PCHeader].TubeName;
                    var Gender = response[PCHeader].Gender;
                    var SampleRunAt = response[PCHeader].SampleRunAt;
                    var TestActive = response[PCHeader].TestActive;
                    if (TestActive == true)
                        TestActive = "Active";
                    else
                        TestActive = "InActive";
                    html += "<tr><td>" + Sno + "</td>";
                    html += "<td style='display:none;'>" + TestId + "</td>";
                    html += "<td>" + TestName + "</td>";
                    html += "<td>" + TestAliasNames + "</td>";
                    html += "<td style='display:none;'>" + TestShortCode + "</td>";
                    html += "<td>" + TestTypeString + "</td>";
                    html += "<td>" + OPRate + "</td>";
                    html += "<td >" + IPRate + "</td>";
                    html += "<td >" + Samnple + "</td>";
                    html += "<td >" + TubeName + "</td>";
                    html += "<td >" + Gender + "</td>";
                    html += "<td >" + SampleRunAt + "</td>";
                    html += "<td >" + TestActive + "</td>";
                    html += "<td style='text-align: center;'>";
                    html += "<img src='" + rootImgUrl + "/Images/Edit.jpg'  onclick='return SelectedTestMaster(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";
                    html += "</tr>";
                }
                $("#tblAllServiceMaster tbody").append(html);
                $("#tblActiveAllServiceMaster tbody").append(html);
            }
        }
    });
}
function GetServicesDeatilsByTestId(TestId) {
    $.ajax({
        url: rootUrl + "/api/LabSetupApi/GetTestDeatilsByTestId",
        type: "GET",
        data: {
            TestId: TestId
        },
        dataType: "json",
        success: function (response) {
            var html = "";
            var Sno = 0;
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var TestId = response[PCHeader].TestId;
                    var TestName = response[PCHeader].TestName;
                    var TestAliasNames = response[PCHeader].TestAliasNames;
                    var TestShortCode = response[PCHeader].TestShortCode;
                    var DeptType = response[PCHeader].DeptType;
                    var Sampletype = response[PCHeader].Sampletype;
                    var ContainerType = response[PCHeader].ContainerType;
                    var OPRate = response[PCHeader].OPRate;
                    sessionStorage.setItem("OPRate", OPRate);
                    var IPRate = response[PCHeader].IPRate;
                    var Gender = response[PCHeader].Gender;
                    var SampleRunAt = response[PCHeader].SampleRunAt;
                    var EffectiveDate = response[PCHeader].EffectiveDate;
                    var EffesctiveTime = response[PCHeader].EffesctiveTime;
                    var TestType = response[PCHeader].TestType;
                    var TestProperty = response[PCHeader].TestProperty;
                    var TestUom = response[PCHeader].TestUom;
                    var RequiredVolumeUom = response[PCHeader].RequiredVolumeUom;
                    var RequiredVolume = response[PCHeader].RequiredVolume;
                    var ContainerColor = response[PCHeader].ContainerColor;
                    var Period = response[PCHeader].Period;
                    var Processingdays = response[PCHeader].Processingdays;
                    var ServiceId = response[PCHeader].ServiceId;
                    var TestActive = response[PCHeader].TestActive;
                    var LabID = response[PCHeader].LabID;
                    var IsNABL = response[PCHeader].IsNABL;
                    var Method = response[PCHeader].Method;
                    var PreDocRate = response[PCHeader].PreDocRate;
                    var RefDocRate = response[PCHeader].RefDocRate;
                    var Method = response[PCHeader].Method;
                    var RefDoctorAmt = response[PCHeader].RefDoctorAmt;
                    var PreDoctorAmt = response[PCHeader].PreDoctorAmt;
                    var HospitalRate = response[PCHeader].HospitalRate;
                    var IsDoctorOnly = response[PCHeader].IsDoctorOnly;
                    var ServiceUom = response[PCHeader].ServiceUom;
                    var IsInterface = response[PCHeader].IsInterface;
                    if (TestActive == true) {
                        $("#chkTestActive").prop("checked", true);
                        $("#TEffD").show();
                        $("#TEffT").show();
                    }
                    else {
                        $("#chkTestActive").prop("checked", false);
                        $("#TEffD").hide();
                        $("#TEffT").hide();
                    }
                    var QTY_Enable = response[PCHeader].QTY_Enable;
                    if (QTY_Enable == true)
                        $("#chkEnableQty").prop("checked", true);
                    else
                        $("#chkEnableQty").prop("checked", false);

                    var RATE_Enable = response[PCHeader].RATE_Enable;
                    if (RATE_Enable == true)
                        $("#chkEnableRate").prop("checked", true);
                    else
                        $("#chkEnableRate").prop("checked", false);
                    var IsCalculated = response[PCHeader].IsCalculated;
                    if (IsCalculated == true)
                        $("#chkCalculate").prop("checked", true);
                    else
                        $("#chkCalculate").prop("checked", false);

                    if (IsNABL == true)
                        $("#chkNabl").prop("checked", true);
                    else
                        $("#chkNabl").prop("checked", false);

                    if (IsInterface == true)
                        $("#chkInterface").prop("checked", true);
                    else
                        $("#chkInterface").prop("checked", false);

                    if (RefDocRate == true) {
                        $("#chkTestRefDocRate").prop("checked", true);
                        $("#divRefDocAmt").show();
                        $("#divHospitalAmt").show();
                    }
                    else {
                        $("#chkTestRefDocRate").prop("checked", false);
                        $("#divRefDocAmt").hide();
                        $("#divHospitalAmt").hide();
                    }
                    if (PreDocRate == true) {
                        $("#chkTestPreDocRate").prop("checked", true);
                        $("#divPerDocAmt").show();
                        $("#divHospitalAmt").show();
                    }
                    else {
                        $("#chkTestPreDocRate").prop("checked", false);
                        $("#divPerDocAmt").hide();
                        $("#divHospitalAmt").hide();
                    }
                    if (IsDoctorOnly == true)
                        $("#chkIsDoctorOnly").prop("checked", true);
                    else
                        $("#chkIsDoctorOnly").prop("checked", false);

                    $("#drpServiceUom").val(ServiceUom);
                    $("#txtPreferredName").val(TestName);
                    $("#txtDisplayName").val(TestAliasNames);
                    $("#txtShortName").val(TestShortCode);
                    $("#drpDepartment").val(DeptType);
                    $("#drpSpecimen").val(Sampletype);
                    $("#drpContainer").val(ContainerType);
                    $("#txtOpRate").val(OPRate);
                    $("#txtIpRate").val(IPRate);
                    $("#txtTestQty").val(RequiredVolume);
                    $("#txtColor").val(ContainerColor);
                    $("#txtProcDay").val(Processingdays);
                    $("#txtProcHour").val(Period);
                    $("#txtTestEffectiveDate").val(EffectiveDate);
                    $("#txtTestEffectiveTime").val(EffesctiveTime);
                    $("#drpServiceCategory").val(ServiceId);
                    $("#drpLabType").val(TestType);
                    $('#drpTestLabName').val(LabID);
                    $("#txtRefDocAmt").val(RefDoctorAmt);
                    $("#txtPreDocAmt").val(PreDoctorAmt);
                    $("#txtHospitalAmt").val(HospitalRate);

                    if (TestProperty == "Combo")
                        $("#divShowCombo").show();
                    else
                        $("#divShowCombo").hide();
                    var Property = $("#drpProperty" + " option").filter(function () {
                        return this.text == TestProperty
                    }).val();
                    $("#drpProperty").val(Property);

                    var TUom = $("#drpUom" + " option").filter(function () {
                        return this.text == TestUom
                    }).val();
                    $("#drpUom").val(TUom);

                    var TGender = $("#drpTestGender" + " option").filter(function () {
                        return this.text == Gender
                    }).val();
                    $("#drpTestGender").val(TGender);

                    var RUom = $("#drpTestUom" + " option").filter(function () {
                        return this.text == RequiredVolumeUom
                    }).val();
                    $("#drpTestUom").val(RUom);

                    var TSampleRunAt = $("#drpSampleRunAt" + " option").filter(function () {
                        return this.text == SampleRunAt
                    }).val();
                    $("#drpSampleRunAt").val(TSampleRunAt);

                    var TMethod = $("#drpMethod" + " option").filter(function () {
                        return this.text == Method
                    }).val();
                    $("#drpMethod").val(TMethod);
                    OnTypeChange();
                    OnChangeIsActive();
                }
            }
        }
    });
}
function SelectedTestMaster(selectedrow) {
   
    $("#btnTestUpdate").show();
    $("#btnTestAddNew").hide();
    $("#btnTestSave").hide();
    var row = selectedrow.parentNode.parentNode;
    var TestID = parseFloat(row.cells[1].innerHTML);
    $("#hidTestID").val(TestID);
    GetServicesDeatilsByTestId(TestID);
     $('#ReferenceValue').prop("hidden", true);
     $('#txtReferenceValue').val("true");
    GetRefNewDetailsByWithoutMacID();
}
function ValdiationforTestMaster() {
    var txt = "Required to fill the following field(s)";
    var opt = 0;
    var TypeText = $("#drpLabType :selected").text();
    if ($("#chkTestActive").is(':checked')) {
        if (TypeText !== '--Select--') {
            if (TypeText === 'Profile') {
                var PreferredName = $("#txtPreferredName").val();
                if (PreferredName === '') {
                    txt += "\n - Please Enter Preferred Name";
                    var opt = 1;
                }
                var DisplayName = $("#txtDisplayName").val();
                if (DisplayName === '') {
                    txt += "\n - Please Enter Display Name";
                    var opt = 1;
                }
                //var ShortName = $("#txtShortName").val();
                //if (ShortName === '') {
                //    txt += "\n - Please Enter Acceptable Name";
                //    var opt = 1;
                //}
                var Department = $("#drpDepartment").val();
                if (Department == "0") {
                    txt += "\n - Please Select Department";
                    var opt = 1;
                }
                var Gender = $("#drpTestGender").val();
                if (Gender == "0") {
                    txt += "\n - Please Select Gender";
                    var opt = 1;
                }
                if ($("#chkTestActive").is(':checked')) {
                    var EffectiveDate = $("#txtTestEffectiveDate").val();
                    if (EffectiveDate === '') {
                        txt += "\n - Please Enter Effective Date";
                        var opt = 1;
                    }
                    var EffectiveTime = $("#txtTestEffectiveTime").val();
                    if (EffectiveTime === '') {
                        txt += "\n - Please Enter Effective Time";
                        var opt = 1;
                    }
                }
           
            }
            else if (TypeText === 'Package') {
                var PreferredName = $("#txtPreferredName").val();
                if (PreferredName === '') {
                    txt += "\n - Please Enter Preferred Name";
                    var opt = 1;
                }
                var DisplayName = $("#txtDisplayName").val();
                if (DisplayName === '') {
                    txt += "\n - Please Enter Display Name";
                    var opt = 1;
                }
                //var ShortName = $("#txtShortName").val();
                //if (ShortName === '') {
                //    txt += "\n - Please Enter Acceptable Name";
                //    var opt = 1;
                //}
                var Gender = $("#drpTestGender").val();
                if (Gender == "0") {
                    txt += "\n - Please Select Gender";
                    var opt = 1;
                }
                if ($("#chkTestActive").is(':checked')) {
                    var EffectiveDate = $("#txtTestEffectiveDate").val();
                    if (EffectiveDate === '') {
                        txt += "\n - Please Enter Effective Date";
                        var opt = 1;
                    }
                    var EffectiveTime = $("#txtTestEffectiveTime").val();
                    if (EffectiveTime === '') {
                        txt += "\n - Please Enter Effective Time";
                        var opt = 1;
                    }
                }
            }
            else {
                var PreferredName = $("#txtPreferredName").val();
                if (PreferredName === '') {
                    txt += "\n - Please Enter Preferred Name";
                    var opt = 1;
                }
                var DisplayName = $("#txtDisplayName").val();
                if (DisplayName === '') {
                    txt += "\n - Please Enter Display Name";
                    var opt = 1;
                }
                //var ShortName = $("#txtShortName").val();
                //if (ShortName === '') {
                //    txt += "\n - Please Enter Acceptable Name";
                //    var opt = 1;
                //}
                var Property = $("#drpProperty").val();
                var e = document.getElementById("drpProperty");
                var PropertyText = e.options[e.selectedIndex].text;
                if (Property == "0") {
                    txt += "\n - Please Select Property";
                    var opt = 1;
                }
                if (PropertyText == 'Numeric' || PropertyText == 'Decimal') {
                    var Uom = $("#drpUom").val();
                    if (Uom == "0") {
                        txt += "\n - Please Select UOM";
                        var opt = 1;
                    }
                }
                var Department = $("#drpDepartment").val();
                if (Department == "0") {
                    txt += "\n - Please Select Department";
                    var opt = 1;
                }
                var Specimen = $("#drpSpecimen").val();
                if (Specimen == "0") {
                    txt += "\n - Please Select Specimen";
                    var opt = 1;
                }
                var Container = $("#drpContainer").val();
                if (Container == "0") {
                    txt += "\n - Please Select Container";
                    var opt = 1;
                }
                var Gender = $("#drpTestGender").val();
                if (Gender == "0") {
                    txt += "\n - Please Select Gender";
                    var opt = 1;
                }
                var SampleRunAt = $("#drpSampleRunAt").val();
                if (SampleRunAt == "0") {
                    txt += "\n - Please Select SampleRunAt";
                    var opt = 1;
                }
                if ($("#chkTestActive").is(':checked')) {
                    var EffectiveDate = $("#txtTestEffectiveDate").val();
                    if (EffectiveDate === '') {
                        txt += "\n - Please Enter Effective Date";
                        var opt = 1;
                    }
                    var EffectiveTime = $("#txtTestEffectiveTime").val();
                    if (EffectiveTime === '') {
                        txt += "\n - Please Enter Effective Time";
                        var opt = 1;
                    }
                }
               var Lab = $('#drpSampleRunAt :selected').text();
                if (Lab == "In-House") {
                    var CenterName = $("#drpTestLabName").val();
                    if (CenterName == "0") {
                        txt += "\n - Please Select CENTRE";
                        var opt = 1;
                    }
                }
                var Method = $("#drpMethod").val();
                if (Method == "0") {
                    txt += "\n - Please Select Method";
                    var opt = 1;
                }
            }
        }
        else {
            txt += "\n - Please Select Type";
            var opt = 1;
        }
    }
    else {
        if (TypeText !== '--Select--') {
            var PreferredName = $("#txtPreferredName").val();
            if (PreferredName === '') {
                txt += "\n - Please Enter Preferred Name";
                var opt = 1;
            }
            var DisplayName = $("#txtDisplayName").val();
            if (DisplayName === '') {
                txt += "\n - Please Enter Display Name";
                var opt = 1;
            }
            //var ShortName = $("#txtShortName").val();
            //if (ShortName === '') {
            //    txt += "\n - Please Enter Acceptable Name";
            //    var opt = 1;
            //}
            if ($("#chkTestActive").is(':checked')) {
                var EffectiveDate = $("#txtTestEffectiveDate").val();
                if (EffectiveDate === '') {
                    txt += "\n - Please Enter Effective Date";
                    var opt = 1;
                }
                var EffectiveTime = $("#txtTestEffectiveTime").val();
                if (EffectiveTime === '') {
                    txt += "\n - Please Enter Effective Time";
                    var opt = 1;
                }
            }
        }
        else {
            txt += "\n - Please Select Type";
            var opt = 1;
        }
    }
    if (opt == "1") {
        alert(txt);
        $("#txtPreferredName").focus();
        return false;
    }
    return true;
}
function UpdateTestMasetr() {
    if (ValdiationforTestMaster()) {
        var IsCalculated = false;
        if ($("#chkCalculate").is(':checked')) {
            IsCalculated = true;
        }
        var TestActive = false;
        if ($("#chkTestActive").is(':checked')) {
            TestActive = true;
        }
        var RATE_Enable = false;
        if ($("#chkEnableRate").is(':checked')) {
            RATE_Enable = true;
        }
        var QTY_Enable = false;
        if ($("#chkEnableQty").is(':checked')) {
            QTY_Enable = true;
        }
        var IsInterface = false;
        if ($("#chkInterface").is(':checked')) {
            IsInterface = true;
        }
        var OPRate = $("#txtOpRate").val();
        if (OPRate.length > 0) {
            OPRate = parseFloat($("#txtOpRate").val());
        }
        else {
            OPRate = 0;
        }
        var IPRate = $("#txtIpRate").val();
        if (IPRate.length > 0) {
            IPRate = parseFloat($("#txtIpRate").val());
        }
        else {
            IPRate = 0;
        }
        var serviceCategory = $('#drpServiceCategory :selected').text();
        var RequiredVolume = $("#txtTestQty").val();
        if (RequiredVolume.length > 0) {
            RequiredVolume = parseInt($("#txtTestQty").val());
        }
        else {
            RequiredVolume = 0;
        }
        var Property = $("#drpProperty").val();
        if (Property == "0")
            Property = "";
        else
            Property = $("#drpProperty :selected").text();

        var Gender = $("#drpTestGender").val();
        if (Gender == "0")
            Gender = "";
        else
            Gender = $("#drpTestGender :selected").text();

        var TestUom = $("#drpUom").val();
        if (TestUom == "0")
            TestUom = "";
        else
            TestUom = $("#drpUom :selected").text();

        var LabTestUom = $("#drpTestUom").val();
        if (LabTestUom == "0")
            LabTestUom = "";
        else
            LabTestUom = $("#drpTestUom :selected").text();

        var SampleRunAt = $("#drpSampleRunAt").val();
        if (SampleRunAt == "0")
            SampleRunAt = "";
        else
            SampleRunAt = $("#drpSampleRunAt :selected").text();
        var testID = $("#hidTestID").val();
        if (testID.length > 0) {
            testID = parseFloat($("#hidTestID").val());
        }
        else {
            testID = 0;
        }
        var IsNABL = false;
        if ($("#chkNabl").is(':checked')) {
            IsNABL = true;
        }
        else {
            IsNABL = false;
        }

        var Method = $("#drpMethod").val();
        if (Method == "0")
            Method = "";
        else
            Method = $("#drpMethod :selected").text();

        var PreDocRate = false;
        if ($("#chkTestPreDocRate").is(':checked')) {
            PreDocRate = true;
        }
        else {
            PreDocRate = false;
        }
        var RefDocRate = false;
        if ($("#chkTestRefDocRate").is(':checked')) {
            RefDocRate = true;
        }
        else {
            RefDocRate = false;
        }
        var RefRate = $("#txtRefDocAmt").val();
        if (RefRate !== "")
            RefRate = parseFloat($("#txtRefDocAmt").val());
        else
            RefRate = 0;

        var PreRate = $("#txtPreDocAmt").val();
        if (PreRate !== "")
            PreRate = parseFloat($("#txtPreDocAmt").val());
        else
            PreRate = 0;

        var HospitalRate = $("#txtHospitalAmt").val();
        if (HospitalRate !== "")
            HospitalRate = parseFloat($("#txtHospitalAmt").val());
        else
            HospitalRate = 0;
        var IsDoctorOnly = false;
        if ($("#chkIsDoctorOnly").is(':checked')) {
            IsDoctorOnly = true;
        }
        else {
            IsDoctorOnly = false;
        }

        var ServiceUom = $("#drpServiceUom").val();
        if (ServiceUom != "")
            ServiceUom = parseInt(ServiceUom);
        else
            ServiceUom = 0;

        var ComboArray = new Array();
        ComboArray.length = 0;
        var tblDrugSales = document.getElementById("tblComboValue");
        var rowtblDrugSales = tblDrugSales.rows.length;
        for (M = 1; M < rowtblDrugSales; M++) {
            var rowDrug = tblDrugSales.rows[M];
            var ObjectDetails = new Object();
            ObjectDetails.ComboName = rowDrug.cells[0].innerHTML;
            var checkbox = rowDrug.cells[1].getElementsByTagName("input");
            if ($(checkbox).is(':checked')) {
                ObjectDetails.IsDefault = true;
            }
            else {
                ObjectDetails.IsDefault = false;
            }
            ComboArray.push(ObjectDetails);
        }
        var sendJsonData = {
            TestName: $("#txtPreferredName").val(),
            TestAliasNames: $("#txtDisplayName").val(),
            TestShortCode: $("#txtShortName").val(),
            DeptType: parseInt($("#drpDepartment").val()),
            Sampletype: parseInt($("#drpSpecimen").val()),
            ContainerType: parseInt($("#drpContainer").val()),
            TestType: parseInt($("#drpLabType").val()),
            Gender: Gender,
            TestUom: $("#drpUom :selected").text(),
            RequiredVolume: RequiredVolume,
            RequiredVolumeUom: LabTestUom,
            ContainerColor: $("#txtColor").val(),
            IsCalculated: IsCalculated,
            TestActive: TestActive,
            QTY_Enable: QTY_Enable,
            RATE_Enable: RATE_Enable,
            Outsourcelab_id: parseInt($("#drpTestLabName").val()),
            Processingdays: $("#txtProcDay").val(),
            Period: $("#txtProcHour").val(),
            EffectiveDate: $("#txtTestEffectiveDate").val(),
            EffesctiveTime: $("#txtTestEffectiveTime").val(),
            SampleRunAt: SampleRunAt,
            ServiceId: parseFloat($("#drpServiceCategory").val()),
            OPRate: OPRate,
            IPRate: IPRate,
            TestTypeString: $("#drpLabType :selected").text(),
            TestProperty: Property,
            TestId: testID,
            ProcedureName: 0,
            TemplateID: 0,
            Radio_Modality: "",
            LabID: parseInt($('#drpTestLabName').val()),
            ComboArray: ComboArray,
            IsNABL: IsNABL,
            Method: Method,
            PreDocRate: PreDocRate,
            RefDocRate: RefDocRate,
            RefDoctorAmt: RefRate,
            PreDoctorAmt: PreRate,
            HospitalRate: HospitalRate,
            IsDoctorOnly: IsDoctorOnly,
            ServiceUom: ServiceUom,
            IsInterface: IsInterface
        };
        $.ajax({
            url: "/api/LabSetupApi/UpdateTestMaster",
            type: 'post',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (data) {
                TestCancelAll();
                GetAllServiceMasterByHospitalID();
                alert(data);
            },
            complete: function () { $("#loading").css("display", "none"); },
            error: function () {
                loading = false;
            }
        });
    }
}
function GetAllServiceMasterBySearch() {
    var SearchTearm = $("#txtTestSearch").val();
    var ServiceName = $("#drpServiceCategory :selected").text();
    $.ajax({
        url: rootUrl + "/api/LabSetupApi/GetAllServiceMasterBySearch",
        type: "GET",
        data: {
            Search: SearchTearm,
            Service: ServiceName
        },
        dataType: "json",
        success: function (response) {
            var html = "";
            var Sno = 0;
            $("#tblAllServiceMaster tbody").empty();
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var TestId = response[PCHeader].TestId;
                    var TestName = response[PCHeader].TestName;
                    var TestAliasNames = response[PCHeader].TestAliasNames;
                    var TestShortCode = response[PCHeader].TestShortCode;
                    var TestTypeString = response[PCHeader].TestTypeString;
                    var OPRate = response[PCHeader].OPRate;
                    var IPRate = response[PCHeader].IPRate;
                    var Samnple = response[PCHeader].Samnple;
                    var TubeName = response[PCHeader].TubeName;
                    var Gender = response[PCHeader].Gender;
                    var SampleRunAt = response[PCHeader].SampleRunAt;
                    var TestActive = response[PCHeader].TestActive;
                    if (TestActive == true)
                        TestActive = "Active";
                    else
                        TestActive = "InActive";
                    html += "<tr><td>" + Sno + "</td>";
                    html += "<td style='display:none;'>" + TestId + "</td>";
                    html += "<td>" + TestName + "</td>";
                    html += "<td>" + TestAliasNames + "</td>";
                    html += "<td style='display:none;'>" + TestShortCode + "</td>";
                    html += "<td>" + TestTypeString + "</td>";
                    html += "<td>" + OPRate + "</td>";
                    html += "<td >" + IPRate + "</td>";
                    html += "<td >" + Samnple + "</td>";
                    html += "<td >" + TubeName + "</td>";
                    html += "<td >" + Gender + "</td>";
                    html += "<td >" + SampleRunAt + "</td>";
                    html += "<td >" + TestActive + "</td>";
                    html += "<td style='text-align: center;'>";
                    html += "<img src='" + rootImgUrl + "/Images/Edit.jpg'  onclick='return SelectedTestMaster(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";
                    html += "</tr>";
                }
                $("#tblAllServiceMaster tbody").append(html);
            }
        }
    });
}
function GetActiveAllServiceMasterBySearch() {
    var SearchTearm = $("#txtActiveTestSearch").val();
    var ServiceName = $("#drpServiceCategory :selected").text();
    $.ajax({
        url: rootUrl + "/api/LabSetupApi/GetAllServiceMasterBySearch",
        type: "GET",
        data: {
            Search: SearchTearm,
            Service: ServiceName
        },
        dataType: "json",
        success: function (response) {
            var html = "";
            var Sno = 0;
            $("#tblActiveAllServiceMaster tbody").empty();
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var TestId = response[PCHeader].TestId;
                    var TestName = response[PCHeader].TestName;
                    var TestAliasNames = response[PCHeader].TestAliasNames;
                    var TestShortCode = response[PCHeader].TestShortCode;
                    var TestTypeString = response[PCHeader].TestTypeString;
                    var OPRate = response[PCHeader].OPRate;
                    var IPRate = response[PCHeader].IPRate;
                    var Samnple = response[PCHeader].Samnple;
                    var TubeName = response[PCHeader].TubeName;
                    var Gender = response[PCHeader].Gender;
                    var SampleRunAt = response[PCHeader].SampleRunAt;
                    var TestActive = response[PCHeader].TestActive;
                    if (TestActive == true)
                        TestActive = "Active";
                    else
                        TestActive = "InActive";
                    html += "<tr><td>" + Sno + "</td>";
                    html += "<td style='display:none;'>" + TestId + "</td>";
                    html += "<td>" + TestName + "</td>";
                    html += "<td>" + TestAliasNames + "</td>";
                    html += "<td style='display:none;'>" + TestShortCode + "</td>";
                    html += "<td>" + TestTypeString + "</td>";
                    html += "<td>" + OPRate + "</td>";
                    html += "<td >" + IPRate + "</td>";
                    html += "<td >" + Samnple + "</td>";
                    html += "<td >" + TubeName + "</td>";
                    html += "<td >" + Gender + "</td>";
                    html += "<td >" + SampleRunAt + "</td>";
                    html += "<td >" + TestActive + "</td>";
                    html += "<td style='text-align: center;'>";
                    html += "<img src='" + rootImgUrl + "/Images/Edit.jpg'  onclick='return SelectedTestMaster(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";
                    html += "</tr>";
                }
                $("#tblActiveAllServiceMaster tbody").append(html);
            }
        }
    });
}
function GetTestDetailsByDisplayName() {
    var TypeText = $("#drpLabType :selected").text();
    if (TypeText === 'Parameter' || TypeText === 'Test' || TypeText === 'Profile' ) {
        var DisplayName = $("#txtDisplayName").val();
        if (DisplayName.length > 0) {
            $.ajax({
                url: rootUrl + "/api/LabSetupApi/GetTestDeatilsByDisplayName",
                type: "GET",
                data: {
                    DisplayName: DisplayName
                },
                dataType: "json",
                success: function (response) {
                    var html = "";
                    var Sno = 0;
                    if (response.length > 0) {
                        for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                            Sno = PCHeader + 1;

                            var TestAliasNames = response[PCHeader].TestAliasNames;
                            var TestShortCode = response[PCHeader].TestShortCode;
                            var DeptType = response[PCHeader].DeptType;
                            var Sampletype = response[PCHeader].Sampletype;
                            var ContainerType = response[PCHeader].ContainerType;
                            var Gender = response[PCHeader].Gender;
                            var SampleRunAt = response[PCHeader].SampleRunAt;
                            var TestProperty = response[PCHeader].TestProperty;
                            var TestUom = response[PCHeader].TestUom;
                            var RequiredVolumeUom = response[PCHeader].RequiredVolumeUom;
                            var RequiredVolume = response[PCHeader].RequiredVolume;
                            var ContainerColor = response[PCHeader].ContainerColor;
                            var ProfileID = response[PCHeader].ProfileID;
                            var PackageID = response[PCHeader].PackageID;
                            var TestType = response[PCHeader].TestType;

                            if (TestShortCode !== "") {
                                $("#txtShortName").attr('disabled', 'disabled');
                            }
                            else {
                                $("#txtShortName").removeAttr('disabled');
                            }
                            $("#txtDisplayName").val(TestAliasNames);
                            $("#txtShortName").val(TestShortCode);
                            $("#drpDepartment").val(DeptType);
                            $("#drpSpecimen").val(Sampletype);
                            $("#drpContainer").val(ContainerType);
                            $("#txtTestQty").val(RequiredVolume);
                            $("#txtProfileID").val(ProfileID);
                            $("#txtPackageID").val(PackageID);
                            $("#drpLabType").val(TestType);

                            var Property = $("#drpProperty" + " option").filter(function () {
                                return this.text == TestProperty
                            }).val();
                            $("#drpProperty").val(Property);

                            var TUom = $("#drpUom" + " option").filter(function () {
                                return this.text == TestUom
                            }).val();
                            $("#drpUom").val(TUom);

                            var TGender = $("#drpTestGender" + " option").filter(function () {
                                return this.text == Gender
                            }).val();
                            $("#drpTestGender").val(TGender);

                            var RUom = $("#drpTestUom" + " option").filter(function () {
                                return this.text == RequiredVolumeUom
                            }).val();
                            $("#drpTestUom").val(RUom);

                            var TSampleRunAt = $("#drpSampleRunAt" + " option").filter(function () {
                                return this.text == SampleRunAt
                            }).val();
                            $("#drpSampleRunAt").val(TSampleRunAt);
                        }
                        OnTypeChange();
                    }
                    else {
                        $("#txtShortName").removeAttr('disabled');
                    }
                }
            });
        }
    }

    //if (TypeText == "Profile") {
    //     var profileName = document.getElementById('txtDisplayName').value;
    //    document.getElementById('drpProfProfileName').ej2_instances[0].value = profileName;
    //    GetProfileDetails();
    //}

}
function SaveRadiologyProc() {
    var Procedure = $("#txtAddProcedure").val();
    var ServiceName = $("#drpServiceCategory :selected").text();
    if (Procedure.length > 0) {
        var sendJsonData = {
            SeqID: 0,
            ProcedureName: $("#txtAddProcedure").val(),
            Iscommon: false,
            HospitalID: 0,
            ServiceName: ServiceName,
            IsOtherServiceCommon: false
        };
        $.ajax({
            url: "/api/LabSetupApi/CreateNewRadiologyProc",
            type: 'POST',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response === 'Procedure Already Exists')
                    $('#modal-AddProcedure').modal('show');
                else {
                    $('#modal-AddProcedure').modal('hide');
                    $("#txtAddProcedure").val('');
                    GetRadiologyProcByHospital();
                }
                alert(response);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
}
function ServiceFreeSearch() {
    var ServiceName = $("#drpServiceCategory :selected").text();
    $("#txtRadTestName").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/api/LabSetupApi/ServiceFreeSearch",
                type: "GET",
                data: {
                    SearchTearm: request.term,
                    ServiceName: ServiceName
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el,
                            value: el
                        };
                    }));
                }
            });
        },
        focus: function (event, ui) {
            event.preventDefault();
            $("#txtRadTestName").val(ui.item.label);
        },
        select: function (event, ui) {
            // $("#txtDrugSearch").prop('disabled', true);
            $("#txtRadTestName").val(ui.item.label);
            return false;
        },
        minLength: 0
    });
}
function RadiologyAliasNamesFreeSearch() {
    var ServiceName = $("#drpServiceCategory :selected").text();
    $("#txtRadDisplayName").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/api/LabSetupApi/TestAliasNamesFreeSearch",
                type: "GET",
                data: {
                    SearchTearm: request.term,
                    ServiceName: ServiceName
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el,
                            value: el
                        };
                    }));
                }
            });
        },
        focus: function (event, ui) {
            event.preventDefault();
            $("#txtRadDisplayName").val(ui.item.label);
        },
        select: function (event, ui) {
            // $("#txtDrugSearch").prop('disabled', true);
            $("#txtRadDisplayName").val(ui.item.label);
            return false;
        },
        minLength: 0
    });
}
function RadiologyShortCodeFreeSearch() {
    var ServiceName = $("#drpServiceCategory :selected").text();
    $("#txtRadShortName").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/api/LabSetupApi/TestShortCodeFreeSearch",
                type: "GET",
                data: {
                    SearchTearm: request.term,
                    ServiceName: ServiceName
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el,
                            value: el
                        };
                    }));
                }
            });
        },
        focus: function (event, ui) {
            event.preventDefault();
            $("#txtRadShortName").val(ui.item.label);
        },
        select: function (event, ui) {
            // $("#txtDrugSearch").prop('disabled', true);
            $("#txtRadShortName").val(ui.item.label);
            return false;
        },
        minLength: 0
    });
}
function SaveRadiologyServices(IsClean) {
    if (ValidationRadiologyMaster()) {
        var IsCalculated = false;
        var RATE_Enable = false;
        if ($("#chkRadEnableRate").is(':checked')) {
            RATE_Enable = true;
        }
        var QTY_Enable = false;
        if ($("#chkRadEnableQty").is(':checked')) {
            QTY_Enable = true;
        }
        var TestActive = false;
        if ($("#chkRadActive").is(':checked')) {
            TestActive = true;
        }
        var OPRate = $("#txtRadOpRate").val();
        if (OPRate.length > 0) {
            OPRate = parseFloat($("#txtRadOpRate").val());
        }
        else {
            OPRate = 0;
        }
        var IPRate = $("#txtRadIpRate").val();
        if (IPRate.length > 0) {
            IPRate = parseFloat($("#txtRadIpRate").val());
        }
        else {
            IPRate = 0;
        }
        var serviceCategory = $('#drpServiceCategory :selected').text();
        var RequiredVolume = $("#txtTestQty").val();
        if (RequiredVolume.length > 0) {
            RequiredVolume = parseInt($("#txtTestQty").val());
        }
        else {
            RequiredVolume = 0;
        }
        var Property = $("#drpProperty").val();
        if (Property == "0")
            Property = "";
        else
            Property = $("#drpProperty :selected").text();

        var Gender = $("#drpRadGender").val();
        if (Gender == "0")
            Gender = "";
        else
            Gender = $("#drpRadGender :selected").text();

        var TestUom = $("#drpUom").val();
        if (TestUom == "0")
            TestUom = "";
        else
            TestUom = $("#drpUom :selected").text();

        var LabTestUom = $("#drpTestUom").val();
        if (LabTestUom == "0")
            LabTestUom = "";
        else
            LabTestUom = $("#drpTestUom :selected").text();

        var SampleRunAt = $("#drpRadTestAt").val();
        if (SampleRunAt == "0")
            SampleRunAt = "";
        else
            SampleRunAt = $("#drpRadTestAt :selected").text();

        var PreDocRate = false;
        if ($("#chkRadPreDocRate").is(':checked')) {
            PreDocRate = true;
        }
        else {
            PreDocRate = false;
        }
        var RefDocRate = false;
        if ($("#chkRadRefDocRate").is(':checked')) {
            RefDocRate = true;
        }
        else {
            RefDocRate = false;
        }
        var RefRate = $("#txtRadRefDocAmt").val();
        if (RefRate !== "")
            RefRate = parseFloat($("#txtRadRefDocAmt").val());
        else
            RefRate = 0;

        var PreRate = $("#txtRadPreDocAmt").val();
        if (PreRate !== "")
            PreRate = parseFloat($("#txtRadPreDocAmt").val());
        else
            PreRate = 0;

        var HospitalRate = $("#txtRadHospitalAmt").val();
        if (HospitalRate !== "")
            HospitalRate = parseFloat($("#txtRadHospitalAmt").val());
        else
            HospitalRate = 0;
        var IsDoctorOnly = false;
        if ($("#chkIsRadDoctorOnly").is(':checked')) {
            IsDoctorOnly = true;
        }
        else {
            IsDoctorOnly = false;
        }
        var ServiceUom = $("#drpRServiceUom").val();
        if (ServiceUom != "")
            ServiceUom = parseInt(ServiceUom);
        else
            ServiceUom = 0;
        var sendJsonData = {
            TestName: $("#txtRadTestName").val(),
            TestAliasNames: $("#txtRadDisplayName").val(),
            TestShortCode: $("#txtRadShortName").val(),
            DeptType: parseInt($("#drpRadDepartment").val()),
            Sampletype: parseInt($("#drpSpecimen").val()),
            ContainerType: parseInt($("#drpContainer").val()),
            TestType: parseInt(1),
            Gender: Gender,
            TestUom: TestUom,
            RequiredVolume: RequiredVolume,
            RequiredVolumeUom: LabTestUom,
            ContainerColor: $("#txtColor").val(),
            IsCalculated: IsCalculated,
            TestActive: TestActive,
            QTY_Enable: QTY_Enable,
            RATE_Enable: RATE_Enable,
            Outsourcelab_id: parseInt($("#drpTestLabName").val()),
            Processingdays: $("#txtProcDay").val(),
            Period: $("#txtProcHour").val(),
            EffectiveDate: $("#txtRadEffectiveDate").val(),
            EffesctiveTime: $("#txtRadEffectiveTime").val(),
            SampleRunAt: SampleRunAt,
            ServiceId: parseFloat($("#drpServiceCategory").val()),
            OPRate: OPRate,
            IPRate: IPRate,
            TestTypeString: "Test",
            TestProperty: Property,
            TestId: 0,
            ProcedureName: parseInt($("#drpRadProcedure").val()),
            TemplateID: 0,
            Radio_Modality: $("#drpRadiologyModality :selected").text(),
            LabID: parseInt($('#drpRadCenterName').val()),
            PreDocRate: PreDocRate,
            RefDocRate: RefDocRate,
            RefDoctorAmt: RefRate,
            PreDoctorAmt: PreRate,
            HospitalRate: HospitalRate,
            IsDoctorOnly:IsDoctorOnly,
            ServiceUom: ServiceUom
        };
        $.ajax({
            url: "/api/LabSetupApi/CreateNewTestMaster",
            type: 'post',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (data) {
                if (data !== "Preferred Name Already Exists") {
                    if (IsClean == true)
                        CancelRadiologyServices();
                    GetRadiologyServiceByHospitalID();
                    alert(data);
                }
                else {
                    alert(data);
                }

            },
            complete: function () { $("#loading").css("display", "none"); },
            error: function () {
                loading = false;
            }
        });
    }
}
function ValidationRadiologyMaster() {
    var txt = "Required to fill the following field(s)";
    var opt = 0;
    var ModolityName = $("#drpRadiologyModality").val();
    if (ModolityName == "0") {
        txt += "\n - Please Select Modality";
        var opt = 1;
    }
    var PreferredName = $("#txtRadTestName").val();
    if (PreferredName === '') {
        txt += "\n - Please Enter Preferred Name";
        var opt = 1;
    }
    var DisplayName = $("#txtRadDisplayName").val();
    if (DisplayName === '') {
        txt += "\n - Please Enter Display Name";
        var opt = 1;
    }
    //var ShortName = $("#txtRadShortName").val();
    //if (ShortName === '') {
    //    txt += "\n - Please Enter Acceptable Name";
    //    var opt = 1;
    //}
    var Department = $("#drpRadDepartment").val();
    if (Department == "0") {
        txt += "\n - Please Select Department";
        var opt = 1;
    }
    var Procedure = $("#drpRadProcedure").val();
    if (Procedure == "0") {
        txt += "\n - Please Select Procedure";
        var opt = 1;
    }
    var Gender = $("#drpRadGender").val();
    if (Gender == "0") {
        txt += "\n - Please Select Gender";
        var opt = 1;
    }

    if ($("#chkRadActive").is(':checked')) {
        var EffectiveDate = $("#txtRadEffectiveDate").val();
        if (EffectiveDate === '') {
            txt += "\n - Please Enter Effective Date";
            var opt = 1;
        }
        var EffectiveTime = $("#txtRadEffectiveTime").val();
        if (EffectiveTime === '') {
            txt += "\n - Please Enter Effective Time";
            var opt = 1;
        }
    }
    if (opt == "1") {
        alert(txt);
        $("#txtRadTestName").focus();
        return false;
    }
    return true;
}
function CancelRadiologyServices() {
    $("#txtRadTestName").val('');
    $("#txtRadDisplayName").val('');
    $("#txtRadShortName").val('');
    $("#drpRadDepartment").val(0);
    $("#drpRServiceUom").val(0);
    $("#drpRadGender").val(0);
    $("#txtRadEffectiveDate").val('');
    $("#txtRadEffectiveTime").val('');
    $("#drpRadTestAt").val(0);
    $("#drpRadCenterName").val(0);
    $("#drpRadiologyModality").val(0);
    $("#txtRadOpRate").val('');
    $("#txtRadIpRate").val('');
    $("#btnRadioUpdate").hide();
    $("#btnRadioAddnew").show();
    $("#btnRadioSave").show();
    $('#drpRadCenterName').empty();
    $('#drpRadCenterName')
        .append($("<option></option>").val("0").text("--Select--"));
    $('#drpTestLabName').empty();
    $('#drpTestLabName')
        .append($("<option></option>").val("0").text("--Select--"));
    GetAllClinic();
    $("#REFD").hide();
    $("#REFT").hide();
    $("#chkRadEnableRate").prop("checked", false);
    $("#chkRadEnableQty").prop("checked", false);
    $("#chkRadActive").prop("checked", false);
    $("#chkRadRefDocRate").prop("checked", false);
    $("#chkRadPreDocRate").prop("checked", false);
    $("#txtRadRefDocAmt").val('');
    $("#txtRadPreDocAmt").val('');
    $("#txtRadHospitalAmt").val('');
    $("#divRefDocAmt").hide();
    $("#divPerDocAmt").hide();
    $("#divRadRefDocAmt").hide();
    $("#divRadPerDocAmt").hide();
    $("#divHospitalAmt").hide();
    $("#divRadHospitalAmt").hide();
    $("#chkIsRadDoctorOnly").prop("checked", false);
}
function GetRadiologyServiceByHospitalID() {
    var ServiceName = $("#drpServiceCategory :selected").text();
    $.ajax({
        url: rootUrl + "/api/LabSetupApi/GetAllServiceMasterByHospitalID",
        type: "GET",
        data: {
            ServiceName: ServiceName
        },
        dataType: "json",
        success: function (response) {
            var html = "";
            var Sno = 0;
            $("#tblRadiologyServices tbody").empty();
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var TestId = response[PCHeader].TestId;
                    var TestName = response[PCHeader].TestName;
                    var TestAliasNames = response[PCHeader].TestAliasNames;
                    var OPRate = response[PCHeader].OPRate;
                    var IPRate = response[PCHeader].IPRate;
                    var Samnple = response[PCHeader].Samnple;
                    var TubeName = response[PCHeader].TubeName;
                    var Gender = response[PCHeader].Gender;
                    var SampleRunAt = response[PCHeader].SampleRunAt;
                    var TestActive = response[PCHeader].TestActive;
                    var TestShortCode = response[PCHeader].TestShortCode;
                    if (TestActive == true)
                        TestActive = "Active";
                    else
                        TestActive = "InActive";
                    var ProcedureType = response[PCHeader].ProcedureType;
                    var Radio_Modality = response[PCHeader].Radio_Modality;

                    html += "<tr><td>" + Sno + "</td>";
                    html += "<td style='display:none;'>" + TestId + "</td>";
                    html += "<td>" + TestName + "</td>";
                    html += "<td>" + TestAliasNames + "</td>";
                    html += "<td>" + TestShortCode + "</td>";
                    html += "<td>" + OPRate + "</td>";
                    html += "<td >" + IPRate + "</td>";
                    html += "<td >" + Radio_Modality + "</td>";
                    html += "<td >" + ProcedureType + "</td>";
                    html += "<td >" + SampleRunAt + "</td>";
                    html += "<td >" + TestActive + "</td>";
                    html += "<td style='text-align: center;'>";
                    html += "<img src='" + rootImgUrl + "/Images/Edit.jpg'  onclick='return SelectedRadiologyService(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";
                    html += "</tr>";
                }
                $("#tblRadiologyServices tbody").append(html);
            }
        }
    });
}
function GetRadiologySerivceByTestId(TestId) {
    $.ajax({
        url: rootUrl + "/api/LabSetupApi/GetTestDeatilsByTestId",
        type: "GET",
        data: {
            TestId: TestId
        },
        dataType: "json",
        success: function (response) {
            var html = "";
            var Sno = 0;
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var TestId = response[PCHeader].TestId;
                    var TestName = response[PCHeader].TestName;
                    var TestAliasNames = response[PCHeader].TestAliasNames;
                    var TestShortCode = response[PCHeader].TestShortCode;
                    var DeptType = response[PCHeader].DeptType;
                    var OPRate = response[PCHeader].OPRate;
                    sessionStorage.setItem("RadOPRate", OPRate);
                    var IPRate = response[PCHeader].IPRate;
                    var Gender = response[PCHeader].Gender;
                    var SampleRunAt = response[PCHeader].SampleRunAt;
                    var EffectiveDate = response[PCHeader].EffectiveDate;
                    var EffesctiveTime = response[PCHeader].EffesctiveTime;
                    var ProcedureName = response[PCHeader].ProcedureName;
                    var ServiceId = response[PCHeader].ServiceId;
                    var TestActive = response[PCHeader].TestActive;
                    var Radio_Modality = response[PCHeader].Radio_Modality;
                    var LabID = response[PCHeader].LabID;
                    var PreDocRate = response[PCHeader].PreDocRate;
                    var RefDocRate = response[PCHeader].RefDocRate;
                    var RefDoctorAmt = response[PCHeader].RefDoctorAmt;
                    var PreDoctorAmt = response[PCHeader].PreDoctorAmt;
                    var HospitalRate = response[PCHeader].HospitalRate;
                    var IsDoctorOnly = response[PCHeader].IsDoctorOnly;
                    var ServiceUom = response[PCHeader].ServiceUom;
                    if (TestActive == true) {
                        $("#chkRadActive").prop("checked", true);
                        $("#REFD").show();
                        $("#REFT").show();
                    }
                    else {
                        $("#chkRadActive").prop("checked", false);
                        $("#REFD").hide();
                        $("#REFT").hide();
                    }
                    var QTY_Enable = response[PCHeader].QTY_Enable;
                    if (QTY_Enable == true)
                        $("#chkRadEnableQty").prop("checked", true);
                    else
                        $("#chkRadEnableQty").prop("checked", false);

                    var RATE_Enable = response[PCHeader].RATE_Enable;
                    if (RATE_Enable == true)
                        $("#chkRadEnableRate").prop("checked", true);
                    else
                        $("#chkRadEnableRate").prop("checked", false);
                    
                    if (RefDocRate == true) {
                        $("#chkRadRefDocRate").prop("checked", true);
                        $("#divRadRefDocAmt").show();
                        $("#divRadHospitalAmt").show();
                    }
                    else {
                        $("#chkRadRefDocRate").prop("checked", false);
                        $("#divRadRefDocAmt").hide();
                        $("#divRadHospitalAmt").hide();
                    }
                    if (PreDocRate == true) {
                        $("#chkRadPreDocRate").prop("checked", true);
                        $("#divRadPerDocAmt").show();
                        $("#divRadHospitalAmt").show();
                    }
                    else {
                        $("#chkRadPreDocRate").prop("checked", false);
                        $("#divRadPerDocAmt").hide();
                        $("#divRadHospitalAmt").hide();
                    }
                    if (IsDoctorOnly == true)
                        $("#chkIsRadDoctorOnly").prop("checked", true);
                    else
                        $("#chkIsRadDoctorOnly").prop("checked", false);
                    $("#drpRadDepartment").val(DeptType);
                    $("#txtRadTestName").val(TestName);
                    $("#txtRadDisplayName").val(TestAliasNames);
                    $("#txtRadShortName").val(TestShortCode);
                    $("#drpDepartment").val(DeptType);
                    $("#drpRadProcedure").val(ProcedureName);
                    $("#drpRadCenterName").val(LabID);
                    $("#txtRadOpRate").val(OPRate);
                    $("#txtRadIpRate").val(IPRate);

                    $("#txtRadEffectiveDate").val(EffectiveDate);
                    $("#txtRadEffectiveTime").val(EffesctiveTime);
                    $("#drpServiceCategory").val(ServiceId);
                    $("#txtRadRefDocAmt").val(RefDoctorAmt);
                    $("#txtRadPreDocAmt").val(PreDoctorAmt);
                    $("#txtRadHospitalAmt").val(HospitalRate);
                    $("#drpRServiceUom").val(ServiceUom);


                    var Modality = $("#drpRadiologyModality" + " option").filter(function () {
                        return this.text == Radio_Modality
                    }).val();
                    $("#drpRadiologyModality").val(Modality);

                    var TSampleRunAt = $("#drpRadTestAt" + " option").filter(function () {
                        return this.text == SampleRunAt
                    }).val();
                    $("#drpRadTestAt").val(TSampleRunAt);

                    var RGender = $("#drpRadGender" + " option").filter(function () {
                        return this.text == Gender
                    }).val();
                    $("#drpRadGender").val(RGender);
                }
            }
        }
    });
}
function SelectedRadiologyService(selectedrow) {
    $("#btnRadioUpdate").show();
    $("#btnRadioAddnew").hide();
    $("#btnRadioSave").hide();
    var row = selectedrow.parentNode.parentNode;
    var TestID = parseFloat(row.cells[1].innerHTML);
    $("#hidTestID").val(TestID);
    GetRadiologySerivceByTestId(TestID);
}
function UpdateRadiologySerivce() {
    if (ValidationRadiologyMaster()) {
        var IsCalculated = false;
        var RATE_Enable = false;
        if ($("#chkRadEnableRate").is(':checked')) {
            RATE_Enable = true;
        }
        var QTY_Enable = false;
        if ($("#chkRadEnableQty").is(':checked')) {
            QTY_Enable = true;
        }
        var TestActive = false;
        if ($("#chkRadActive").is(':checked')) {
            TestActive = true;
        }
        var OPRate = $("#txtRadOpRate").val();
        if (OPRate.length > 0) {
            OPRate = parseFloat($("#txtRadOpRate").val());
        }
        else {
            OPRate = 0;
        }
        var IPRate = $("#txtRadIpRate").val();
        if (IPRate.length > 0) {
            IPRate = parseFloat($("#txtRadIpRate").val());
        }
        else {
            IPRate = 0;
        }
        var serviceCategory = $('#drpServiceCategory :selected').text();
        var RequiredVolume = $("#txtTestQty").val();
        if (RequiredVolume.length > 0) {
            RequiredVolume = parseInt($("#txtTestQty").val());
        }
        else {
            RequiredVolume = 0;
        }
        var Property = $("#drpProperty").val();
        if (Property == "0")
            Property = "";
        else
            Property = $("#drpProperty :selected").text();

        var Gender = $("#drpRadGender").val();
        if (Gender == "0")
            Gender = "";
        else
            Gender = $("#drpRadGender :selected").text();

        var TestUom = $("#drpUom").val();
        if (TestUom == "0")
            TestUom = "";
        else
            TestUom = $("#drpUom :selected").text();

        var LabTestUom = $("#drpTestUom").val();
        if (LabTestUom == "0")
            LabTestUom = "";
        else
            LabTestUom = $("#drpTestUom :selected").text();

        var SampleRunAt = $("#drpRadTestAt").val();
        if (SampleRunAt == "0")
            SampleRunAt = "";
        else
            SampleRunAt = $("#drpRadTestAt :selected").text();

        var testID = $("#hidTestID").val();
        if (testID.length > 0) {
            testID = parseFloat($("#hidTestID").val());
        }
        else {
            testID = 0;
        }
        var PreDocRate = false;
        if ($("#chkRadPreDocRate").is(':checked')) {
            PreDocRate = true;
        }
        else {
            PreDocRate = false;
        }
        var RefDocRate = false;
        if ($("#chkRadRefDocRate").is(':checked')) {
            RefDocRate = true;
        }
        else {
            RefDocRate = false;
        }
        var RefRate = $("#txtRadRefDocAmt").val();
        if (RefRate !== "")
            RefRate = parseFloat($("#txtRadRefDocAmt").val());
        else
            RefRate = 0;

        var PreRate = $("#txtRadPreDocAmt").val();
        if (PreRate !== "")
            PreRate = parseFloat($("#txtRadPreDocAmt").val());
        else
            PreRate = 0;

        var HospitalRate = $("#txtRadHospitalAmt").val();
        if (HospitalRate !== "")
            HospitalRate = parseFloat($("#txtRadHospitalAmt").val());
        else
            HospitalRate = 0;
        var IsDoctorOnly = false;
        if ($("#chkIsRadDoctorOnly").is(':checked')) {
            IsDoctorOnly = true;
        }
        else {
            IsDoctorOnly = false;
        }
        var ServiceUom = $("#drpRServiceUom").val();
        if (ServiceUom != "")
            ServiceUom = parseInt(ServiceUom);
        else
            ServiceUom = 0;
        var sendJsonData = {
            TestName: $("#txtRadTestName").val(),
            TestAliasNames: $("#txtRadDisplayName").val(),
            TestShortCode: $("#txtRadShortName").val(),
            DeptType: parseInt($("#drpRadDepartment").val()),
            Sampletype: parseInt($("#drpSpecimen").val()),
            ContainerType: parseInt($("#drpContainer").val()),
            TestType: parseInt($("#drpLabType").val()),
            Gender: Gender,
            TestUom: TestUom,
            RequiredVolume: RequiredVolume,
            RequiredVolumeUom: LabTestUom,
            ContainerColor: $("#txtColor").val(),
            IsCalculated: IsCalculated,
            TestActive: TestActive,
            QTY_Enable: QTY_Enable,
            RATE_Enable: RATE_Enable,
            Outsourcelab_id: parseInt($("#drpTestLabName").val()),
            Processingdays: $("#txtProcDay").val(),
            Period: $("#txtProcHour").val(),
            EffectiveDate: $("#txtRadEffectiveDate").val(),
            EffesctiveTime: $("#txtRadEffectiveTime").val(),
            SampleRunAt: SampleRunAt,
            ServiceId: parseFloat($("#drpServiceCategory").val()),
            OPRate: OPRate,
            IPRate: IPRate,
            TestTypeString: $("#drpLabType :selected").text(),
            TestProperty: Property,
            TestId: testID,
            ProcedureName: parseInt($("#drpRadProcedure").val()),
            TemplateID: 0,
            Radio_Modality: $("#drpRadiologyModality :selected").text(),
            LabID: parseInt($('#drpRadCenterName').val()),
            PreDocRate: PreDocRate,
            RefDocRate: RefDocRate,
            RefDoctorAmt: RefRate,
            PreDoctorAmt: PreRate,
            HospitalRate: HospitalRate,
            IsDoctorOnly:IsDoctorOnly,
            ServiceUom: ServiceUom
        };
        $.ajax({
            url: "/api/LabSetupApi/UpdateTestMaster",
            type: 'post',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (data) {
                CancelRadiologyServices();
                GetRadiologyServiceByHospitalID();
                alert(data);
            },
            complete: function () { $("#loading").css("display", "none"); },
            error: function () {
                loading = false;
            }
        });
    }
}
function SaveHospitalServices(IsClean) {
    if (ValidationHospitalServices()) {
        var IsCalculated = false;
        var RATE_Enable = false;
        if ($("#chkHosEnableRate").is(':checked')) {
            RATE_Enable = true;
        }
        var QTY_Enable = false;
        if ($("#chkHosEnableQty").is(':checked')) {
            QTY_Enable = true;
        }
        var TestActive = false;
        if ($("#chkHosActive").is(':checked')) {
            TestActive = true;
        }
        var OPRate = $("#txtHosOpRate").val();
        if (OPRate.length > 0) {
            OPRate = parseFloat($("#txtHosOpRate").val());
        }
        else {
            OPRate = 0;
        }
        var IPRate = $("#txtHosIpRate").val();
        if (IPRate.length > 0) {
            IPRate = parseFloat($("#txtHosIpRate").val());
        }
        else {
            IPRate = 0;
        }
        var serviceCategory = $('#drpServiceCategory :selected').text();
        var RequiredVolume = $("#txtTestQty").val();
        if (RequiredVolume.length > 0) {
            RequiredVolume = parseInt($("#txtTestQty").val());
        }
        else {
            RequiredVolume = 0;
        }
        var Property = $("#drpProperty").val();
        if (Property == "0")
            Property = "";
        else
            Property = $("#drpProperty :selected").text();

        var Gender = $("#drpRadGender").val();
        if (Gender == "0")
            Gender = "";
        else
            Gender = $("#drpRadGender :selected").text();

        var TestUom = $("#drpUom").val();
        if (TestUom == "0")
            TestUom = "";
        else
            TestUom = $("#drpUom :selected").text();

        var LabTestUom = $("#drpTestUom").val();
        if (LabTestUom == "0")
            LabTestUom = "";
        else
            LabTestUom = $("#drpTestUom :selected").text();

        var SampleRunAt = $("#drpRadTestAt").val();
        if (SampleRunAt == "0")
            SampleRunAt = "";
        else
            SampleRunAt = $("#drpRadTestAt :selected").text();

        var PreDocRate = false;
        if ($("#chkHosPreDocRate").is(':checked')) {
            PreDocRate = true;
        }
        else {
            PreDocRate = false;
        }
        var RefDocRate = false;
        if ($("#chkHosRefDocRate").is(':checked')) {
            RefDocRate = true;
        }
        else {
            RefDocRate = false;
        }
        var RefRate = $("#txtHosRefDocAmt").val();
        if (RefRate !== "")
            RefRate = parseFloat($("#txtHosRefDocAmt").val());
        else
            RefRate = 0;

        var PreRate = $("#txtHosPreDocAmt").val();
        if (PreRate !== "")
            PreRate = parseFloat($("#txtHosPreDocAmt").val());
        else
            PreRate = 0;

        var HospitalRate = $("#txtHosHospitalAmt").val();
        if (HospitalRate !== "")
            HospitalRate = parseFloat($("#txtHosHospitalAmt").val());
        else
            HospitalRate = 0;
        var IsDoctorOnly = false;
        if ($("#chkIsHosDoctorOnly").is(':checked')) {
            IsDoctorOnly = true;
        }
        else {
            IsDoctorOnly = false;
        }
        var ServiceUom = $("#drpHServiceUom").val();
        if (ServiceUom != "")
            ServiceUom = parseInt(ServiceUom);
        else
            ServiceUom = 0;
        var sendJsonData = {
            TestName: $("#txtHosPreferredName").val(),
            TestAliasNames: $("#txtHosDisplayName").val(),
            TestShortCode: $("#txtHosShortName").val(),
            DeptType: parseInt($("#drpHosDepartment").val()),
            Sampletype: parseInt($("#drpSpecimen").val()),
            ContainerType: parseInt($("#drpContainer").val()),
            TestType: parseInt(1),
            Gender: "General",
            TestUom: TestUom,
            RequiredVolume: RequiredVolume,
            RequiredVolumeUom: LabTestUom,
            ContainerColor: $("#txtColor").val(),
            IsCalculated: IsCalculated,
            TestActive: TestActive,
            QTY_Enable: QTY_Enable,
            RATE_Enable: RATE_Enable,
            Outsourcelab_id: parseInt($("#drpTestLabName").val()),
            Processingdays: $("#txtProcDay").val(),
            Period: $("#txtProcHour").val(),
            EffectiveDate: $("#txtHosTestEffectiveDate").val(),
            EffesctiveTime: $("#txtHosTestEffectiveTime").val(),
            SampleRunAt: SampleRunAt,
            ServiceId: parseFloat($("#drpServiceCategory").val()),
            OPRate: OPRate,
            IPRate: IPRate,
            TestTypeString: "Test",
            TestProperty: Property,
            TestId: 0,
            ProcedureName: 0,
            TemplateID: 0,
            Radio_Modality: "",
            LabID: 0,
            PreDocRate: PreDocRate,
            RefDocRate: RefDocRate,
            RefDoctorAmt: RefRate,
            PreDoctorAmt: PreRate,
            HospitalRate: HospitalRate,
            IsDoctorOnly: IsDoctorOnly,
            ServiceUom: ServiceUom
        };
        $.ajax({
            url: "/api/LabSetupApi/CreateNewTestMaster",
            type: 'post',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (data) {
                if (data !== "Preferred Name Already Exists") {
                    if (IsClean == true)
                        CancelHospitalServices();
                    GetHospitalServiceByHospitalID();
                    alert(data);
                }
                else {
                    alert(data);
                }
            },
            complete: function () { $("#loading").css("display", "none"); },
            error: function () {
                loading = false;
            }
        });

    }
}
function ValidationHospitalServices() {
    var txt = "Required to fill the following field(s)";
    var opt = 0;

    var PreferredName = $("#txtHosPreferredName").val();
    if (PreferredName === '') {
        txt += "\n - Please Enter Preferred Name";
        var opt = 1;
    }
    var DisplayName = $("#txtHosDisplayName").val();
    if (DisplayName === '') {
        txt += "\n - Please Enter Display Name";
        var opt = 1;
    }
    //var ShortName = $("#txtHosShortName").val();
    //if (ShortName === '') {
    //    txt += "\n - Please Enter Acceptable Name";
    //    var opt = 1;
    //}
    var Department = $("#drpHosDepartment").val();
    if (Department == "0") {
        txt += "\n - Please Select Department";
        var opt = 1;
    }
    if ($("#chkHosActive").is(':checked')) {
        var EffectiveDate = $("#txtHosTestEffectiveDate").val();
        if (EffectiveDate === '') {
            txt += "\n - Please Enter Effective Date";
            var opt = 1;
        }
        var EffectiveTime = $("#txtHosTestEffectiveTime").val();
        if (EffectiveTime === '') {
            txt += "\n - Please Enter Effective Time";
            var opt = 1;
        }
    }

    if (opt == "1") {
        alert(txt);
        $("#txtHosPreferredName").focus();
        return false;
    }
    return true;
}
function CancelHospitalServices() {
    $("#txtHosPreferredName").val('');
    $("#txtHosDisplayName").val('');
    $("#txtHosShortName").val('');
    $("#txtHosOpRate").val('');
    $("#txtHosIpRate").val('');
    $("#txtHosTestEffectiveDate").val('');
    $("#txtRadEffectiveTime").val('');
    $("#drpHosDepartment").val(0);
    $("#drpHServiceUom").val(0);
    $("#btnHosTestUpdate").hide();
    $("#btnHosTestAddNew").show();
    $("#btnHosTestSave").show();
    $("#HEFD").hide();
    $("#HEFT").hide();
    $("#chkHosEnableRate").prop("checked", false);
    $("#chkHosEnableQty").prop("checked", false);
    $("#chkHosActive").prop("checked", false);
    $("#chkHosRefDocRate").prop("checked", false);
    $("#chkHosPreDocRate").prop("checked", false);
    $("#txtHosRefDocAmt").val('');
    $("#txtHosPreDocAmt").val('');
    $("#txtHosHospitalAmt").val('');
    $("#divRefDocAmt").hide();
    $("#divPerDocAmt").hide();
    $("#divRadRefDocAmt").hide();
    $("#divRadPerDocAmt").hide();
    $("#divHosRefDocAmt").hide();
    $("#divHosPerDocAmt").hide();
    $("#divHospitalAmt").hide();
    $("#divRadHospitalAmt").hide();
    $("#divHosHospitalAmt").hide();
    $("#chkIsRadDoctorOnly").prop("checked", false);
    $("#chkIsHosDoctorOnly").prop("checked", false);
    $("#chkIsDoctorOnly").prop("checked", false);
}
function GetHospitalServiceByHospitalID() {
    var ServiceName = $("#drpServiceCategory :selected").text();
    $.ajax({
        url: rootUrl + "/api/LabSetupApi/GetAllServiceMasterByHospitalID",
        type: "GET",
        data: {
            ServiceName: ServiceName
        },
        dataType: "json",
        success: function (response) {
            var html = "";
            var Sno = 0;
            $("#tblHospitalAllServiceMaster tbody").empty();
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var TestId = response[PCHeader].TestId;
                    var TestName = response[PCHeader].TestName;
                    var TestAliasNames = response[PCHeader].TestAliasNames;
                    var OPRate = response[PCHeader].OPRate;
                   
                    var IPRate = response[PCHeader].IPRate;
                    var Samnple = response[PCHeader].Samnple;
                    var TubeName = response[PCHeader].TubeName;
                    var Gender = response[PCHeader].Gender;
                    var SampleRunAt = response[PCHeader].SampleRunAt;
                    var TestActive = response[PCHeader].TestActive;

                    if (TestActive == true)
                        TestActive = "Active";
                    else
                        TestActive = "InActive";
                    var ProcedureType = response[PCHeader].ProcedureType;
                    var Radio_Modality = response[PCHeader].Radio_Modality;
                    var TestShortCode = response[PCHeader].TestShortCode;
                    html += "<tr><td>" + Sno + "</td>";
                    html += "<td style='display:none;'>" + TestId + "</td>";
                    html += "<td>" + TestName + "</td>";
                    html += "<td>" + TestAliasNames + "</td>";
                    html += "<td>" + TestShortCode + "</td>";
                    html += "<td>" + OPRate + "</td>";
                    html += "<td >" + IPRate + "</td>";
                    html += "<td >" + TestActive + "</td>";
                    html += "<td style='text-align: center;'>";
                    html += "<img src='" + rootImgUrl + "/Images/Edit.jpg'  onclick='return SelectedHospitalService(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";
                    html += "</tr>";
                }
                $("#tblHospitalAllServiceMaster tbody").append(html);
            }
        }
    });
}
function SelectedHospitalService(selectedrow) {
    $("#btnHosTestUpdate").show();
    $("#btnHosTestAddNew").hide();
    $("#btnHosTestSave").hide();
    var row = selectedrow.parentNode.parentNode;
    var TestID = parseFloat(row.cells[1].innerHTML);
    $("#hidTestID").val(TestID);
    GetHospitalSerivceByTestId(TestID);
}
function GetHospitalSerivceByTestId(TestId) {
    $.ajax({
        url: rootUrl + "/api/LabSetupApi/GetTestDeatilsByTestId",
        type: "GET",
        data: {
            TestId: TestId
        },
        dataType: "json",
        success: function (response) {
            var html = "";
            var Sno = 0;
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var TestId = response[PCHeader].TestId;
                    var TestName = response[PCHeader].TestName;
                    var TestAliasNames = response[PCHeader].TestAliasNames;
                    var TestShortCode = response[PCHeader].TestShortCode;
                    var DeptType = response[PCHeader].DeptType;
                    var OPRate = response[PCHeader].OPRate;
                    sessionStorage.setItem("HosOPRate", OPRate);
                    var IPRate = response[PCHeader].IPRate;
                    var Gender = response[PCHeader].Gender;
                    var SampleRunAt = response[PCHeader].SampleRunAt;
                    var EffectiveDate = response[PCHeader].EffectiveDate;
                    var EffesctiveTime = response[PCHeader].EffesctiveTime;
                    var ProcedureName = response[PCHeader].ProcedureName;
                    var ServiceId = response[PCHeader].ServiceId;
                    var TestActive = response[PCHeader].TestActive;
                    var Radio_Modality = response[PCHeader].Radio_Modality;
                    var PreDocRate = response[PCHeader].PreDocRate;
                    var RefDocRate = response[PCHeader].RefDocRate;
                    var RefDoctorAmt = response[PCHeader].RefDoctorAmt;
                    var PreDoctorAmt = response[PCHeader].PreDoctorAmt;
                    var HospitalRate = response[PCHeader].HospitalRate;
                    var IsDoctorOnly = response[PCHeader].IsDoctorOnly;
                    var ServiceUom = response[PCHeader].ServiceUom;

                    if (TestActive == true) {
                        $("#chkHosActive").prop("checked", true);
                        $("#HEFD").show();
                        $("#HEFT").show();
                    }
                    else {
                        $("#chkHosActive").prop("checked", false);
                    }
                    var QTY_Enable = response[PCHeader].QTY_Enable;
                    if (QTY_Enable == true)
                        $("#chkHosEnableQty").prop("checked", true);
                    else
                        $("#chkHosEnableQty").prop("checked", false);

                    var RATE_Enable = response[PCHeader].RATE_Enable;
                    if (RATE_Enable == true)
                        $("#chkHosEnableRate").prop("checked", true);
                    else
                        $("#chkHosEnableRate").prop("checked", false);

                    if (RefDocRate == true) {
                        $("#chkHosRefDocRate").prop("checked", true);
                        $("#divHosRefDocAmt").show();
                        $("#divHosHospitalAmt").show();
                    }
                    else {
                        $("#chkHosRefDocRate").prop("checked", false);
                        $("#divHosRefDocAmt").hide();
                        $("#divHosHospitalAmt").hide();
                    }
                    if (PreDocRate == true) {
                        $("#chkHosPreDocRate").prop("checked", true);
                        $("#divHosPerDocAmt").show();
                        $("#divHosHospitalAmt").show();
                    }
                    else {
                        $("#chkHosPreDocRate").prop("checked", false);
                        $("#divHosPerDocAmt").hide();
                        $("#divHosHospitalAmt").hide();
                    }
                    if (IsDoctorOnly == true)
                        $("#chkIsHosDoctorOnly").prop("checked", true);
                    else
                        $("#chkIsHosDoctorOnly").prop("checked", false);

                    $("#drpHosDepartment").val(DeptType);
                    $("#txtHosPreferredName").val(TestName);
                    $("#txtHosDisplayName").val(TestAliasNames);
                    $("#txtHosShortName").val(TestShortCode);
                    $("#txtHosOpRate").val(OPRate);
                    $("#txtHosIpRate").val(IPRate);
                    $("#txtHosTestEffectiveDate").val(EffectiveDate);
                    $("#txtHosTestEffectiveTime").val(EffesctiveTime);
                    $("#drpServiceCategory").val(ServiceId);
                    $("#txtHosRefDocAmt").val(RefDoctorAmt);
                    $("#txtHosPreDocAmt").val(PreDoctorAmt);
                    $("#txtHosHospitalAmt").val(HospitalRate);
                    $("#drpHServiceUom").val(ServiceUom);
                   
                }
            }
        }
    });
}
function UpdateHospitalService() {
    if (ValidationHospitalServices()) {
        var IsCalculated = false;
        var RATE_Enable = false;
        if ($("#chkHosEnableRate").is(':checked')) {
            RATE_Enable = true;
        }
        var QTY_Enable = false;
        if ($("#chkHosEnableQty").is(':checked')) {
            QTY_Enable = true;
        }
        var TestActive = false;
        if ($("#chkHosActive").is(':checked')) {
            TestActive = true;
        }
        var OPRate = $("#txtHosOpRate").val();
        if (OPRate.length > 0) {
            OPRate = parseFloat($("#txtHosOpRate").val());
        }
        else {
            OPRate = 0;
        }
        var IPRate = $("#txtHosIpRate").val();
        if (IPRate.length > 0) {
            IPRate = parseFloat($("#txtHosIpRate").val());
        }
        else {
            IPRate = 0;
        }
        var serviceCategory = $('#drpServiceCategory :selected').text();
        var RequiredVolume = $("#txtTestQty").val();
        if (RequiredVolume.length > 0) {
            RequiredVolume = parseInt($("#txtTestQty").val());
        }
        else {
            RequiredVolume = 0;
        }
        var Property = $("#drpProperty").val();
        if (Property == "0")
            Property = "";
        else
            Property = $("#drpProperty :selected").text();

        var Gender = $("#drpRadGender").val();
        if (Gender == "0")
            Gender = "";
        else
            Gender = $("#drpRadGender :selected").text();

        var TestUom = $("#drpUom").val();
        if (TestUom == "0")
            TestUom = "";
        else
            TestUom = $("#drpUom :selected").text();

        var LabTestUom = $("#drpTestUom").val();
        if (LabTestUom == "0")
            LabTestUom = "";
        else
            LabTestUom = $("#drpTestUom :selected").text();

        var SampleRunAt = $("#drpRadTestAt").val();
        if (SampleRunAt == "0")
            SampleRunAt = "";
        else
            SampleRunAt = $("#drpRadTestAt :selected").text();

        var testID = $("#hidTestID").val();
        if (testID.length > 0) {
            testID = parseFloat($("#hidTestID").val());
        }
        else {
            testID = 0;
        }
        var PreDocRate = false;
        if ($("#chkHosPreDocRate").is(':checked')) {
            PreDocRate = true;
        }
        else {
            PreDocRate = false;
        }
        var RefDocRate = false;
        if ($("#chkHosRefDocRate").is(':checked')) {
            RefDocRate = true;
        }
        else {
            RefDocRate = false;
        }
        var RefRate = $("#txtHosRefDocAmt").val();
        if (RefRate !== "")
            RefRate = parseFloat($("#txtHosRefDocAmt").val());
        else
            RefRate = 0;

        var PreRate = $("#txtHosPreDocAmt").val();
        if (PreRate !== "")
            PreRate = parseFloat($("#txtHosPreDocAmt").val());
        else
            PreRate = 0;

        var HospitalRate = $("#txtHosHospitalAmt").val();
        if (HospitalRate !== "")
            HospitalRate = parseFloat($("#txtHosHospitalAmt").val());
        else
            HospitalRate = 0;
        var IsDoctorOnly = false;
        if ($("#chkIsHosDoctorOnly").is(':checked')) {
            IsDoctorOnly = true;
        }
        else {
            IsDoctorOnly = false;
        }
        var ServiceUom = $("#drpHServiceUom").val();
        if (ServiceUom != "")
            ServiceUom = parseInt(ServiceUom);
        else
            ServiceUom = 0;
        var sendJsonData = {
            TestName: $("#txtHosPreferredName").val(),
            TestAliasNames: $("#txtHosDisplayName").val(),
            TestShortCode: $("#txtHosShortName").val(),
            DeptType: parseInt($("#drpHosDepartment").val()),
            Sampletype: parseInt($("#drpSpecimen").val()),
            ContainerType: parseInt($("#drpContainer").val()),
            TestType: parseInt($("#drpLabType").val()),
            Gender: "General",
            TestUom: TestUom,
            RequiredVolume: RequiredVolume,
            RequiredVolumeUom: LabTestUom,
            ContainerColor: $("#txtColor").val(),
            IsCalculated: IsCalculated,
            TestActive: TestActive,
            QTY_Enable: QTY_Enable,
            RATE_Enable: RATE_Enable,
            Outsourcelab_id: parseInt($("#drpTestLabName").val()),
            Processingdays: $("#txtProcDay").val(),
            Period: $("#txtProcHour").val(),
            EffectiveDate: $("#txtHosTestEffectiveDate").val(),
            EffesctiveTime: $("#txtHosTestEffectiveTime").val(),
            SampleRunAt: SampleRunAt,
            ServiceId: parseFloat($("#drpServiceCategory").val()),
            OPRate: OPRate,
            IPRate: IPRate,
            TestTypeString: $("#drpLabType :selected").text(),
            TestProperty: Property,
            TestId: testID,
            ProcedureName: 0,
            TemplateID: 0,
            Radio_Modality: "",
            PreDocRate: PreDocRate,
            RefDocRate: RefDocRate,
            RefDoctorAmt: RefRate,
            PreDoctorAmt: PreRate,
            HospitalRate: HospitalRate,
            IsDoctorOnly: IsDoctorOnly,
            ServiceUom: ServiceUom
        };
        $.ajax({
            url: "/api/LabSetupApi/UpdateTestMaster",
            type: 'post',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (data) {
                CancelHospitalServices();
                GetHospitalServiceByHospitalID();
                alert(data);
            },
            complete: function () { $("#loading").css("display", "none"); },
            error: function () {
                loading = false;
            }
        });

    }
}
function HospitalServiceFreeSearch() {
    var ServiceName = $("#drpServiceCategory :selected").text();
    $("#txtHosPreferredName").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/api/LabSetupApi/ServiceFreeSearch",
                type: "GET",
                data: {
                    SearchTearm: request.term,
                    ServiceName: ServiceName
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el,
                            value: el
                        };
                    }));
                }
            });
        },
        focus: function (event, ui) {
            event.preventDefault();
            $("#txtHosPreferredName").val(ui.item.label);
        },
        select: function (event, ui) {
            // $("#txtDrugSearch").prop('disabled', true);
            $("#txtHosPreferredName").val(ui.item.label);
            return false;
        },
        minLength: 0
    });
}
function HospitalAliasNamesFreeSearch() {
    var ServiceName = $("#drpServiceCategory :selected").text();
    $("#txtHosDisplayName").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/api/LabSetupApi/TestAliasNamesFreeSearch",
                type: "GET",
                data: {
                    SearchTearm: request.term,
                    ServiceName: ServiceName
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el,
                            value: el
                        };
                    }));
                }
            });
        },
        focus: function (event, ui) {
            event.preventDefault();
            $("#txtHosDisplayName").val(ui.item.label);
        },
        select: function (event, ui) {
            // $("#txtDrugSearch").prop('disabled', true);
            $("#txtHosDisplayName").val(ui.item.label);
            return false;
        },
        minLength: 0
    });
}
function HospitalShortCodeFreeSearch() {
    var ServiceName = $("#drpServiceCategory :selected").text();
    $("#txtHosShortName").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/api/LabSetupApi/TestShortCodeFreeSearch",
                type: "GET",
                data: {
                    SearchTearm: request.term,
                    ServiceName: ServiceName
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el,
                            value: el
                        };
                    }));
                }
            });
        },
        focus: function (event, ui) {
            event.preventDefault();
            $("#txtHosShortName").val(ui.item.label);
        },
        select: function (event, ui) {
            // $("#txtDrugSearch").prop('disabled', true);
            $("#txtHosShortName").val(ui.item.label);
            return false;
        },
        minLength: 0
    });
}
function GetRadiologyServiceMasterBySearch() {
    var SearchTearm = $("#txtRadSearch").val();
    var ServiceName = $("#drpServiceCategory :selected").text();
    $.ajax({
        url: rootUrl + "/api/LabSetupApi/GetAllServiceMasterBySearch",
        type: "GET",
        data: {
            Search: SearchTearm,
            Service: ServiceName
        },
        dataType: "json",
        success: function (response) {
            var html = "";
            var Sno = 0;
            $("#tblRadiologyServices tbody").empty();
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var TestId = response[PCHeader].TestId;
                    var TestName = response[PCHeader].TestName;
                    var TestAliasNames = response[PCHeader].TestAliasNames;
                    var OPRate = response[PCHeader].OPRate;
                    var IPRate = response[PCHeader].IPRate;
                    var Samnple = response[PCHeader].Samnple;
                    var TubeName = response[PCHeader].TubeName;
                    var Gender = response[PCHeader].Gender;
                    var SampleRunAt = response[PCHeader].SampleRunAt;
                    var TestActive = response[PCHeader].TestActive;
                    var TestShortCode = response[PCHeader].TestShortCode;
                    if (TestActive == true)
                        TestActive = "Active";
                    else
                        TestActive = "InActive";
                    var ProcedureType = response[PCHeader].ProcedureType;
                    var Radio_Modality = response[PCHeader].Radio_Modality;

                    html += "<tr><td>" + Sno + "</td>";
                    html += "<td style='display:none;'>" + TestId + "</td>";
                    html += "<td>" + TestName + "</td>";
                    html += "<td>" + TestAliasNames + "</td>";
                    html += "<td>" + TestShortCode + "</td>";
                    html += "<td>" + OPRate + "</td>";
                    html += "<td >" + IPRate + "</td>";
                    html += "<td >" + Radio_Modality + "</td>";
                    html += "<td >" + ProcedureType + "</td>";
                    html += "<td >" + SampleRunAt + "</td>";
                    html += "<td >" + TestActive + "</td>";
                    html += "<td style='text-align: center;'>";
                    html += "<img src='" + rootImgUrl + "/Images/Edit.jpg'  onclick='return SelectedRadiologyService(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";
                    html += "</tr>";
                }
                $("#tblRadiologyServices tbody").append(html);
            }
        }
    });
}
function GetHospitalServiceMasterBySearch() {
    var SearchTearm = $("#txtHosTestSearch").val();
    var ServiceName = $("#drpServiceCategory :selected").text();
    $.ajax({
        url: rootUrl + "/api/LabSetupApi/GetAllServiceMasterBySearch",
        type: "GET",
        data: {
            Search: SearchTearm,
            Service: ServiceName
        },
        dataType: "json",
        success: function (response) {
            var html = "";
            var Sno = 0;
            $("#tblHospitalAllServiceMaster tbody").empty();
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var TestId = response[PCHeader].TestId;
                    var TestName = response[PCHeader].TestName;
                    var TestAliasNames = response[PCHeader].TestAliasNames;
                    var TestShortCode = response[PCHeader].TestShortCode;
                    var OPRate = response[PCHeader].OPRate;
                    var IPRate = response[PCHeader].IPRate;
                    var Samnple = response[PCHeader].Samnple;
                    var TubeName = response[PCHeader].TubeName;
                    var Gender = response[PCHeader].Gender;
                    var SampleRunAt = response[PCHeader].SampleRunAt;
                    var TestActive = response[PCHeader].TestActive;
                    if (TestActive == true)
                        TestActive = "Active";
                    else
                        TestActive = "InActive";
                    var ProcedureType = response[PCHeader].ProcedureType;
                    var Radio_Modality = response[PCHeader].Radio_Modality;

                    html += "<tr><td>" + Sno + "</td>";
                    html += "<td style='display:none;'>" + TestId + "</td>";
                    html += "<td>" + TestName + "</td>";
                    html += "<td>" + TestAliasNames + "</td>";
                    html += "<td>" + TestShortCode + "</td>";
                    html += "<td>" + OPRate + "</td>";
                    html += "<td >" + IPRate + "</td>";
                    html += "<td >" + TestActive + "</td>";
                    html += "<td style='text-align: center;'>";
                    html += "<img src='" + rootImgUrl + "/Images/Edit.jpg'  onclick='return SelectedHospitalService(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";
                    html += "</tr>";
                }
                $("#tblHospitalAllServiceMaster tbody").append(html);
            }
        }
    });
}
function SearchTestServiceByDepartment() {
    var Dept = $("#hidDeptType").val();
    $("#drpProfServiceName").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/api/LabSetupApi/SearchTestServiceByDepartment",
                type: "GET",
                data: {
                    SearchTearm: request.term,
                    Department: Dept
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
            $("#drpProfServiceName").val(ui.item.label);
        },
        select: function (event, ui) {
            // $("#txtDrugSearch").prop('disabled', true);
            var serviceId = ui.item.value;
            $("#drpProfServiceName").val(ui.item.label);
            ProfileDeptServiceOnChange(serviceId);
            return false;
        },
        minLength: 0
    });
}
function ProfileDeptServiceOnChange(ServiceId) {
    try {
        //var ServiceId = $("#drpProfServiceName option:selected").val();
        //var ProfileId = $("#drpProfProfileName option:selected").val();
        
        var ProfileId = document.getElementById('drpProfProfileName').ej2_instances[0].value;
        if (ProfileId == null || !(IsOnlyNumbers(ProfileId))) {
            ProfileId = 0;
        }
        if (ServiceId == null) {
            ServiceId = 0;
        }
        if (ProfileId != "" && ProfileId != 0 && ServiceId != 0) {
            //document.getElementById('drpProfServiceName').ej2_instances[0].value = '';
            GetProfileTestDetailsByTestId(ProfileId, ServiceId);
            $("#drpProfServiceName").val("");
        }
        else if (ServiceId != 0) {
            document.getElementById('drpProfServiceName').value = '';
            alert("Please Select Any Profile");
        }
    }
    catch (e) {
        console.log(e);
    }
}