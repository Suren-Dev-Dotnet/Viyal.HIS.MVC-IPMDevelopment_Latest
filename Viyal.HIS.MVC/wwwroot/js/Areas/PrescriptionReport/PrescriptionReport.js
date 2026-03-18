$(document).ready(function () {
    var today = new Date();
    var currentyear = today.getFullYear();
    var onetwentyyearback = currentyear - 120;
    var daterange = onetwentyyearback + ':' + currentyear;

    $('#txtfromdate').datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: daterange,
        dateFormat: 'dd/mm/yy',
        endDate: "today",
        maxDate: today,
    });
    $('#txttodate').datepicker({
        changeMonth: true,
        changeYear: true,
        yearRange: daterange,
        dateFormat: 'dd/mm/yy',
        endDate: "today",
        maxDate: today,
    });
    $("#txtfromdate").datepicker('setDate', new Date());
    $("#txttodate").datepicker('setDate', new Date());

    $('#drpSdlPatientType').multiselect({
        maxHeight: 400,
        buttonWidth: '100%'
    });

    GetWarehouseName();
    //$('#drpSdlPatientType').
});

function GetWarehouseName() {
    $.ajax({
        url: "/Pharma/Invoice/GetStoreName",
        type: "GET",
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                $('#drpSdlWarehouseName')
                // .append($("<option></option>").val("All").text("--Select--" ));
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    var HIS_PH_STOREMASTER = response[PCHeader].HIS_PH_STOREMASTER;
                    var HIS_PH_STORENAME = response[PCHeader].HIS_PH_STORENAME;
                    $('#drpSdlWarehouseName')
                        .append($("<option></option>").val(HIS_PH_STORENAME).text(HIS_PH_STORENAME));
                }
            }
        }
    });
}

function GetPrescriptionReportDetails() {
    var WarehouseName = $("#drpSdlWarehouseName option:selected").val();

    $.ajax({
        url: "/api/PrescriptionReportApi/GetPrescriptionReportDetails",
        type: "GET",
        dataType: "json",
        data: {
            WarehouseName: WarehouseName,
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                var html = "";
                $("#tblPrescriptionReport tbody").empty();
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    var Sno = PCHeader + 1;
                    var PH_CSH_BILLDT = response[PCHeader].DOS;
                    var PH_CSHDTL_BILLNO = response[PCHeader].BillNo;
                    var PH_REF_DOCTOR = response[PCHeader].NameOfDoctor;
                    var PH_CSH_PATSALUTATION = response[PCHeader].PatientSaluation
                    var PH_CSH_PATNAME = response[PCHeader].PatientName;
                    var PH_ITEM_DRUGNAME_BRAND = response[PCHeader].DrugName;
                    var PH_CSHDTL_DRUG_QTY = response[PCHeader].Quantity;
                    var PH_ManufactureID = response[PCHeader].Manufacture;
                    var PH_CSHDTL_DRUGBATCHNO = response[PCHeader].BatchNo;
                    var PH_CSHDTL_DRUGEXPIRYDT = response[PCHeader].DrugExpiryDate;

                    html += "<tr><td>" + Sno + "</td>";//0
                    html += "<td>" + PH_CSH_BILLDT + "</td>";//1
                    html += "<td>" + PH_CSHDTL_BILLNO + "</td>";//2
                    html += "<td>" + PH_REF_DOCTOR + "</td>";//3
                    html += "<td>" + PH_CSH_PATSALUTATION + " " + PH_CSH_PATNAME + "</td>";//4
                    html += "<td>" + PH_ITEM_DRUGNAME_BRAND + "</td>";//5
                    html += "<td>" + PH_CSHDTL_DRUG_QTY + "</td>";//6
                    html += "<td>" + PH_ManufactureID + "</td>";//7
                    html += "<td>" + PH_CSHDTL_DRUGBATCHNO + "</td>";//8
                    html += "<td>" + PH_CSHDTL_DRUGEXPIRYDT + "</td>";//9
                    html += "</tr>";
                }
                $("#tblPrescriptionReport tbody").append(html);
            }
            else {
                $("#tblPrescriptionReport tbody").empty();
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}

function GetPrescriptionReportPrint() {
    try {
        var FromDate = $("#txtfromdate").val();
        var ToDate = $("#txttodate").val();
        var WarehouseName = $("#drpSdlWarehouseName option:selected").val();
        var PatientTypes = [];
        $("#drpSdlPatientType option:checked").each(function () {
            PatientTypes.push($(this).val());
        });
        var PatientType = PatientTypes.join(', ');
        if (WarehouseName != "All") {
            $.ajax({
                url: rootUrl + "/api/PrescriptionReportApi/GetPrescriptionReportPrint",
                type: 'GET',
                contentType: "application/json; charset=utf-8",
                data: {
                    FromDate: FromDate,
                    ToDate: ToDate,
                    WarehouseName: WarehouseName,
                    PatientType: PatientType
                },
                dataType: "json",
                beforeSend: function () { $("#loading").css("display", "block"); },
                success: function (response) {
                    var html = "";

                    var ClientName = response.Client[0].ClientName;
                    var Address1 = response.Client[0].Address1;
                    var Address2 = response.Client[0].Address2;
                    var Email = response.Client[0].Email;
                    var PhomeNumber = response.Client[0].PhomeNumber;
                    var GstNo = response.Client[0].Gst;
                    var ARNNo = response.Client[0].ARNNo;
                    var CityName = response.Client[0].CityName;
                    var StateName = response.Client[0].StateName;
                    var CountryName = response.Client[0].CountryName;
                    var BillHeader = response.Client[0].BillHeader;
                    var gstTypes = $('#lblGst').html();
                    var DLNOs = response.Client[0].DLNo;
                    html += "<div style='text-align: left;font-size: 11px;'>" + ClientName + "</div>";
                    html += "<div style='text-align: left;font-size: 11px;'>" + Address1 + "</div>";
                    html += "<div style='text-align: left;font-size: 11px;'>" + Address2 + "</div></br>";
                    if (ARNNo != "" && ARNNo != null) {
                        html += "<div style='margin-right:10px;float:left;font-size: 11px;'>D.L No: " + ARNNo + "</div>";
                    }
                    if (DLNOs != "" && DLNOs != null) {
                        html += "<div style='margin-right:10px;float:left;font-size: 11px;'>D.L No: " + DLNOs + "</div>";
                    }
                    if (gstTypes == "Registered") {
                        html += "<div style='margin-right:10px;float:right;font-size: 11px;'>GST No: " + GstNo + "</div><br/>";
                    }
                    else {
                        html += "<div style='margin-right:10px;float:right;'></div><br/>";
                    }
                    if (response.PrpReportData.length > 0) {
                        html += "<hr>";
                        html += "<h6 style='text-align: Center;'>PRESCRIPTION REGISTER UNDER RULE 65 (3) & (9) </h6>"
                        html += "<a style='font-size:16px;margin-left: 18px;'>From: " + FromDate + " 00:00:00 &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;To: " + ToDate + " 23:59:59 &emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp; Warehouse: " + WarehouseName + "</a> "
                        html += "<table  style='width:100%;' ><thead style='font-size:14px;text-align:left;'><tr><th>S.No</th><th>DOS</th><th>Bill No</th>"
                        html += "<th>Name of Doctor</th><th>Name of Patient</th><th>Drug Name</th><th>Qty</th><th>Manufacturer</th><th>Batch No</th>"
                        html += "<th>Expiry</th><th>Pharmacist Sign</th></tr></thead><tbody style ='font-size:14px;text-align:left; font-family: Arial'>"
                        html += "<hr>";
                        for (var dtl = 0; dtl < response.PrpReportData.length; dtl++) {
                            var sno = dtl + 1;
                            var DOS = response.PrpReportData[dtl].DOS;
                            var BillNo = response.PrpReportData[dtl].BillNo;
                            var BillDate = response.PrpReportData[dtl].BillDate;
                            var NameofDoctor = response.PrpReportData[dtl].NameOfDoctor;
                            var PatientSaluation = response.PrpReportData[dtl].PatientSaluation;
                            var PatientName = response.PrpReportData[dtl].PatientName;
                            var DrugName = response.PrpReportData[dtl].DrugName;
                            var Quantity = response.PrpReportData[dtl].Quantity;
                            var Manufacture = response.PrpReportData[dtl].Manufacture;
                            var BatchNo = response.PrpReportData[dtl].BatchNo;
                            var DrugExpiryDate = response.PrpReportData[dtl].DrugExpiryDate;
                            html += "<tr>";
                            html += "<td>" + sno + "</td>";
                            html += "<td>" + DOS + "</td>";
                            html += "<td>" + BillNo + "</td>";
                            html += "<td>" + NameofDoctor + "</td>";
                            html += "<td>" + PatientSaluation + " " + PatientName + "</td>";
                            html += "<td>" + DrugName + "</td>";
                            html += "<td>" + Quantity + "</td>";
                            html += "<td>" + Manufacture + "</td>";
                            html += "<td>" + BatchNo + "</td>";
                            html += "<td>" + DrugExpiryDate + "</td>";
                            html += "<td>" + "" + "</td>";
                            html += "</tr>";
                        }
                        html += "</tbody>";
                        sessionStorage.setItem("PrintPrescriptionReport", html);
                        openPrescriptionReportRequestedPopup()
                    }
                    else {
                        //alert("No Data Available");
                    }
                },
                complete: function () { $("#loading").css("display", "none"); }
            });
        }
    }
    catch (e) { console.log(e); }
}

function openPrescriptionReportRequestedPopup() {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    var url = rootUrl + '/Pharmacy/PrescriptionReport/ReportPrint';
    window.open(url, '_blank');
    sessionStorage.setItem("PrintPrescriptionReport", "");
}

function GetPrescriptionReportDetailsBySearch() {
    var FromDate = $("#txtfromdate").val();
    var ToDate = $("#txttodate").val();
    var WarehouseName = $("#drpSdlWarehouseName option:selected").val();
    var PatientTypes = [];
    $("#drpSdlPatientType option:checked").each(function () {
        PatientTypes.push($(this).text());
    });
    var PatientType = PatientTypes.join(', ');
    $.ajax({
        url: "/api/PrescriptionReportApi/GetPrescriptionReportDetailsBySearch",
        type: "GET",
        dataType: "json",
        data: {
            FromDate: FromDate,
            ToDate: ToDate,
            WarehouseName: WarehouseName,
            PatientType: PatientType
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                var html = "";
                $("#tblPrescriptionReport tbody").empty();
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    var Sno = PCHeader + 1;
                    var PH_CSH_BILLDT = response[PCHeader].DOS;
                    var PH_CSHDTL_BILLNO = response[PCHeader].BillNo;
                    var PH_REF_DOCTOR = response[PCHeader].NameOfDoctor;
                    var PH_CSH_PATSALUTATION = response[PCHeader].PatientSaluation
                    var PH_CSH_PATNAME = response[PCHeader].PatientName;
                    var PH_ITEM_DRUGNAME_BRAND = response[PCHeader].DrugName;
                    var PH_CSHDTL_DRUG_QTY = response[PCHeader].Quantity;
                    var PH_ManufactureID = response[PCHeader].Manufacture;
                    var PH_CSHDTL_DRUGBATCHNO = response[PCHeader].BatchNo;
                    var PH_CSHDTL_DRUGEXPIRYDT = response[PCHeader].DrugExpiryDate;

                    html += "<tr><td>" + Sno + "</td>";//0
                    html += "<td>" + PH_CSH_BILLDT + "</td>";//1
                    html += "<td>" + PH_CSHDTL_BILLNO + "</td>";//2
                    html += "<td>" + PH_REF_DOCTOR + "</td>";//3
                    html += "<td>" + PH_CSH_PATSALUTATION + " " + PH_CSH_PATNAME + "</td>";//4
                    html += "<td>" + PH_ITEM_DRUGNAME_BRAND + "</td>";//5
                    html += "<td>" + PH_CSHDTL_DRUG_QTY + "</td>";//6
                    html += "<td>" + PH_ManufactureID + "</td>";//7
                    html += "<td>" + PH_CSHDTL_DRUGBATCHNO + "</td>";//8
                    html += "<td>" + PH_CSHDTL_DRUGEXPIRYDT + "</td>";//9
                    html += "</tr>";
                }
                $("#tblPrescriptionReport tbody").append(html);
            }
            else {
                $("#tblPrescriptionReport tbody").empty();
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}