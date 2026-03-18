var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;

$(document).ready(function () {
    GetScheduleStoreName();
    //$("#dtScheduleFromDt").datepicker({
    //    dateFormat: 'dd/mm/yy',
    //    changeMonth: true,
    //    changeYear: true,
    //    yearRange: '1990:' + new Date().getFullYear().toString(),
    //    onClose: function (selectedDate) {
    //        $("#dtScheduleToDt").datepicker("option", "minDate", selectedDate);
    //    }
    //});
    //$("#dtScheduleToDt").datepicker({
    //    dateFormat: 'dd/mm/yy',
    //    changeMonth: true,
    //    changeYear: true,
    //    yearRange: '1990:' + new Date().getFullYear().toString(),
    //    onClose: function (selectedDate) {
    //        $("#dtScheduleFromDt").datepicker("option", "maxDate", selectedDate);
    //    }
    //});
    $("#dtScheduleFromDt").change(function () {
        var FromDate = $("#dtScheduleFromDt").val();
        $("#dtScheduleToDt").prop('min', FromDate);
        //GetScheduleTypeData();
    });
    $("#dtScheduleToDt").change(function () {
        var ToDate = $("#dtScheduleToDt").val();
        $("#dtScheduleFromDt").prop('max', ToDate);
        //GetScheduleTypeData();
    });
    SetCurrentScheduleTypeDate();
    GetScheduleTypeList();
});


function GetScheduleStoreName() {
    $.ajax({
        url: "/Pharma/Invoice/GetStoreName",
        type: "GET",
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    var HIS_PH_STOREMASTER = response[PCHeader].HIS_PH_STOREMASTER;
                    var HIS_PH_STORENAME = response[PCHeader].HIS_PH_STORENAME;
                    $('#drpSdlStoreName')
                        .append($("<option></option>").val(HIS_PH_STORENAME).html(HIS_PH_STORENAME));
                }
            }
        }
    });
}

function ScheduleTypeReportPageLoad() {
    $("#dtScheduleFromDt").change(function () {
        var FromDate = $("#dtScheduleFromDt").val();
        $("#dtScheduleToDt").prop('min', FromDate);
        //GetScheduleTypeData();
    });
    $("#dtScheduleToDt").change(function () {
        var ToDate = $("#dtScheduleToDt").val();
        $("#dtScheduleFromDt").prop('max', ToDate);
        //GetScheduleTypeData();
    });
    SetCurrentScheduleTypeDate();
    GetScheduleTypeList();
}
function SetCurrentScheduleTypeDate() {
    try {
        var currentdate = new Date();
        var day = currentdate.getDate();
        var month = currentdate.getMonth() + 1;
        var year = currentdate.getFullYear();
        if (day < 10) {
            day = "0" + day;
        }
        if (month < 10) {
            month = "0" + month;
        }
        var datetime = year + "-" + month + "-" + day;
        //var datetime = day + "-" + month + "-" + year;

        $('#dtScheduleFromDt').val(datetime);
        $('#dtScheduleToDt').val(datetime);
        $("#dtScheduleFromDt").prop('max', datetime);
        $("#dtScheduleToDt").prop('min', datetime);
        $("#dtScheduleToDt").prop('max', datetime);
    }
    catch (e) { console.log(e); }
}
function GetScheduleTypeList() {
    try {
        $.ajax({
            url: rootUrl + "/api/DrugMastersApi/GetScheduleTypeList",
            type: 'GET',
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                $("#ddlScheduleType").empty();
                if (response.length > 0) {
                    for (var i = 0; i < response.length; i++) {
                        var ScheduleType = response[i].ScheduleType;
                        $('#ddlScheduleType').append($("<option></option>").val(ScheduleType).html(ScheduleType));
                    }
                }
                GetScheduleTypeData();
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    catch (e) { console.log(e); }
}
function GetScheduleTypeData() {
    try {
        var SchTypeName = $("#ddlScheduleType option:selected").text();
        var FromDate = $("#dtScheduleFromDt").val();
        var ToDate = $("#dtScheduleToDt").val();
        var StoreName = $("#drpSdlStoreName").val();
        if (SchTypeName != null && SchTypeName != "") {
            $.ajax({
                url: rootUrl + "/api/DrugMastersApi/GetScheduleTypeReportData",
                type: 'GET',
                contentType: "application/json; charset=utf-8",
                data: { ScheduleType: SchTypeName, FromDate: FromDate, ToDate: ToDate, StoreName: StoreName },
                dataType: "json",
                beforeSend: function () { $("#loading").css("display", "block"); },
                success: BindScheduleTypeData,
                complete: function () { $("#loading").css("display", "none"); }
            });

        }
    }
    catch (e) { console.log(e); }
}
function BindScheduleTypeData(response) {
    try {
        var html = "";
        $("#tblScheduleTypeReport tbody").empty();
        if (response.length > 0) {
            for (var dtl = 0; dtl < response.length; dtl++) {
                var sno = dtl + 1;
                var BillNo = response[dtl].BillNo;
                var BillDate = response[dtl].BillDate;
                var PatSaluation = response[dtl].PatSaluation;
                var PatientName = response[dtl].PatientName;
                var RefDoctor = response[dtl].RefDoctor;
                var PH_CUR_DRUGBRANDNAME = response[dtl].PH_CUR_DRUGBRANDNAME;
                var PH_ManufactureName = response[dtl].PH_ManufactureName;
                var PH_CSHDTL_DRUG_QTY = response[dtl].PH_CSHDTL_DRUG_QTY;
                var PH_CSHDTL_DRUGBATCHNO = response[dtl].PH_CSHDTL_DRUGBATCHNO;
                var PH_CSHDTL_DRUG_AMTEACH = response[dtl].PH_CSHDTL_DRUG_AMTEACH;
                var PH_CSHDTL_DRUG_ROWTOTALAMT = response[dtl].PH_CSHDTL_DRUG_ROWTOTALAMT;
                var PH_CSHDTL_DRUG_CONCESSION_AMT = response[dtl].PH_CSHDTL_DRUG_CONCESSION_AMT;
                var PH_CSHDTL_DRUG_TAXPERCENT = response[dtl].PH_CSHDTL_DRUG_TAXPERCENT;
                var PHCSHDTL_DRUG_TAXVALUE = response[dtl].PHCSHDTL_DRUG_TAXVALUE;
                var PH_CSHDTL_DRUG_NETTAMT = response[dtl].PH_CSHDTL_DRUG_NETTAMT;
                var PH_CSHDTL_DRUGEXPIRYDT = response[dtl].PH_CSHDTL_DRUGEXPIRYDT;

                html += "<tr>";
                html += "<td>" + sno + "</td>";
                html += "<td>" + BillNo + "</td>";
                html += "<td>" + BillDate + "</td>";
                html += "<td>" + PatSaluation + " " + PatientName + "</td>";
                html += "<td>" + RefDoctor + "</td>";
                html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                html += "<td>" + PH_ManufactureName + "</td>";
                html += "<td>" + PH_CSHDTL_DRUG_QTY + "</td>";
                html += "<td>" + PH_CSHDTL_DRUGBATCHNO + "</td>";
                html += "<td>" + PH_CSHDTL_DRUGEXPIRYDT + "</td>";
                html += "</tr>";
            }

           /* $(".table1").css('height', '400px');*/
            $("#tblScheduleTypeReport tbody").append(html);

        }
        else {
            html += "<tr>";
            html += "<td style='text-align:center;font-size:20px;' colspan='12'>No Records Found</td>";
            html += "</tr>";
            $("#tblScheduleTypeReport tbody").append(html);
        }
    }
    catch (e) { console.log(e); }
}


function BindScheduleTypeDataPrint(response) {
    try {
        var html = "";
        var value = response.html.length;
        html = value;
        $("#tblScheduleTypeReportPrint tbody").empty();
        if (response.length > 0) {
            for (var dtl = 0; dtl < response.lstSchedule.length; dtl++) {
                var sno = dtl + 1;
                var BillNo = response.lstSchedule[dtl].BillNo;
                var BillDate = response.lstSchedule[dtl].BillDate;
                var PatSaluation = response.lstSchedule[dtl].PatSaluation;
                var PatientName = response.lstSchedule[dtl].PatientName;
                var RefDoctor = response.lstSchedule[dtl].RefDoctor;
                var PH_CUR_DRUGBRANDNAME = response.lstSchedule[dtl].PH_CUR_DRUGBRANDNAME;
                var PH_ManufactureName = response.lstSchedule[dtl].PH_ManufactureName;
                var PH_CSHDTL_DRUG_QTY = response.lstSchedule[dtl].PH_CSHDTL_DRUG_QTY;
                var PH_CSHDTL_DRUGBATCHNO = response.lstSchedule[dtl].PH_CSHDTL_DRUGBATCHNO;
                var PH_CSHDTL_DRUG_AMTEACH = response.lstSchedule[dtl].PH_CSHDTL_DRUG_AMTEACH;
                var PH_CSHDTL_DRUG_ROWTOTALAMT = response.lstSchedule[dtl].PH_CSHDTL_DRUG_ROWTOTALAMT;
                var PH_CSHDTL_DRUG_CONCESSION_AMT = response.lstSchedule[dtl].PH_CSHDTL_DRUG_CONCESSION_AMT;
                var PH_CSHDTL_DRUG_TAXPERCENT = response.lstSchedule[dtl].PH_CSHDTL_DRUG_TAXPERCENT;
                var PHCSHDTL_DRUG_TAXVALUE = response.lstSchedule[dtl].PHCSHDTL_DRUG_TAXVALUE;
                var PH_CSHDTL_DRUG_NETTAMT = response.lstSchedule[dtl].PH_CSHDTL_DRUG_NETTAMT;
                var PH_CSHDTL_DRUGEXPIRYDT = response.lstSchedule[dtl].PH_CSHDTL_DRUGEXPIRYDT;

                html += "<tr>";
                html += "<td>" + sno + "</td>";
                html += "<td>" + BillNo + "</td>";
                html += "<td>" + BillDate + "</td>";
                html += "<td>" + PatSaluation + " " + PatientName + "</td>";
                html += "<td>" + RefDoctor + "</td>";
                html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                html += "<td>" + PH_ManufactureName + "</td>";
                html += "<td>" + PH_CSHDTL_DRUG_QTY + "</td>";
                html += "<td>" + PH_CSHDTL_DRUGBATCHNO + "</td>";
                html += "<td>" + PH_CSHDTL_DRUGEXPIRYDT + "</td>";
                html += "</tr>";
            }

           /* $(".table1").css('height', '400px');*/
            $("#tblScheduleTypeReportPrint tbody").append(html);

        }
        else {
            //html += "<tr>";
            //html += "<td style='text-align:center;font-size:20px;' colspan='12'>No Records Found</td>";
            //html += "</tr>";
            //$("#tblScheduleTypeReportPrint tbody").append(html);
        }
    }
    catch (e) { console.log(e); }
}
function GetScheduleTypePrint() {
    try {
        var SchTypeName = $("#ddlScheduleType option:selected").text();
        var FromDate = $("#dtScheduleFromDt").val();
        var ToDate = $("#dtScheduleToDt").val();
        var StoreName = $("#drpSdlStoreName").val();
        if (SchTypeName != null && SchTypeName != "") {
            $.ajax({
                url: rootUrl + "/api/DrugMastersApi/GetScheduleTypeHtmlPrint",
                type: 'GET',
                contentType: "application/json; charset=utf-8",
                data: { ScheduleType: SchTypeName, FromDate: FromDate, ToDate: ToDate, StoreName: StoreName },
                dataType: "json",
                beforeSend: function () { $("#loading").css("display", "block"); },
                success: function (response) {
                    var FDate = FromDate.split("-");
                    var TDate = ToDate.split("-");
                    var FrDate = FDate[2] + "-" + FDate[1] + "-" + FDate[0];
                    var TODate = TDate[2] + "-" + TDate[1] + "-" + TDate[0];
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
                    html += "<div style='text-align: Center;'>" + ClientName + "</div><br/>";
                    html += "<div style='text-align: Center;'>" + Address1 + "</div><br/>";
                    html += "<div style='text-align: Center;'>" + Address2 + "</div><br/>";
                    if (ARNNo != "" && ARNNo != null) {
                        html += "<div style='margin-right:10px;float:left;'>D.L No: " + ARNNo + "</div>";
                    }
                    if (gstTypes == "Registered") {
                        html += "<div style='margin-right:10px;float:right;'>GST No: " + GstNo + "</div><br/>";
                    }
                    else {
                        html += "<div style='margin-right:10px;float:right;'></div><br/>";
                    }
                    //var value = response.html;
                    //html = value;
                    if (response.lstSchedule.length > 0) {
                        html += "<hr>";
                        html += "<a style='font-size:14px;margin-left: 18px;'>Schedule " + SchTypeName + " Notified Drugs Sales Report from " + FrDate + " to " + TODate + "</a> "
                        html += "<table style='width:100%;' ><thead style='font-size: 14px;'><tr><th>S.No</th><th>Bill No</th>"
                        html += "<th>Bill Date</th><th>Patient Name</th><th>Doctor</th><th>Drug</th><th>Manufacture</th><th>Qty</th>"
                        html += "<th>Batch</th><th>Expiry Date</th><th>Signature</th></tr></thead><tbody style ='font-size:14px;text-align:center;'>"
                        html += "<hr>";
                        for (var dtl = 0; dtl < response.lstSchedule.length; dtl++) {
                            var sno = dtl + 1;
                            var BillNo = response.lstSchedule[dtl].BillNo;
                            var BillDate = response.lstSchedule[dtl].BillDate;
                            var PatSaluation = response.lstSchedule[dtl].PatSaluation;
                            var PatientName = response.lstSchedule[dtl].PatientName;
                            var RefDoctor = response.lstSchedule[dtl].RefDoctor;
                            var PH_CUR_DRUGBRANDNAME = response.lstSchedule[dtl].PH_CUR_DRUGBRANDNAME;
                            var PH_ManufactureName = response.lstSchedule[dtl].PH_ManufactureName;
                            var PH_CSHDTL_DRUG_QTY = response.lstSchedule[dtl].PH_CSHDTL_DRUG_QTY;
                            var PH_CSHDTL_DRUGBATCHNO = response.lstSchedule[dtl].PH_CSHDTL_DRUGBATCHNO;
                            var PH_CSHDTL_DRUG_AMTEACH = response.lstSchedule[dtl].PH_CSHDTL_DRUG_AMTEACH;
                            var PH_CSHDTL_DRUG_ROWTOTALAMT = response.lstSchedule[dtl].PH_CSHDTL_DRUG_ROWTOTALAMT;
                            var PH_CSHDTL_DRUG_CONCESSION_AMT = response.lstSchedule[dtl].PH_CSHDTL_DRUG_CONCESSION_AMT;
                            var PH_CSHDTL_DRUG_TAXPERCENT = response.lstSchedule[dtl].PH_CSHDTL_DRUG_TAXPERCENT;
                            var PHCSHDTL_DRUG_TAXVALUE = response.lstSchedule[dtl].PHCSHDTL_DRUG_TAXVALUE;
                            var PH_CSHDTL_DRUG_NETTAMT = response.lstSchedule[dtl].PH_CSHDTL_DRUG_NETTAMT;
                            var PH_CSHDTL_DRUGEXPIRYDT = response.lstSchedule[dtl].PH_CSHDTL_DRUGEXPIRYDT;
                            html += "<tr>";
                            html += "<td>" + sno + "</td>";
                            html += "<td>" + BillNo + "</td>";
                            html += "<td>" + BillDate + "</td>";
                            html += "<td>" + PatSaluation + " " + PatientName + "</td>";
                            html += "<td>" + RefDoctor + "</td>";
                            html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                            html += "<td>" + PH_ManufactureName + "</td>";
                            html += "<td>" + PH_CSHDTL_DRUG_QTY + "</td>";
                            html += "<td>" + PH_CSHDTL_DRUGBATCHNO + "</td>";
                            html += "<td>" + PH_CSHDTL_DRUGEXPIRYDT + "</td>";
                            html += "</tr>";
                        }
                        html += "</tbody>";
                        sessionStorage.setItem("PrintSchedule", html);
                        openRequestedPopup()
                        /*$("#tblScheduleTypeReportPrint tbody").append(html);*/

                    }
                    else {
                        //alert("No Data Available");
                    }
                },
                complete: function () { $("#loading").css("display", "none"); }
            })

        }
    }
    catch (e) { console.log(e); }
}


function openRequestedPopup() {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    var url = rootUrl + '/Pharmacy/ScheduleTypeReport/SchedulePrint';
    window.open(url, '_blank');
    sessionStorage.setItem("PrintSchedule", "");
}

function isNumeric(n) {
    return !isNaN(parseFloat(n)) && isFinite(n);
}
function GotoLogin() {
    try {
        window.location.href = "/Login/Login";
    }
    catch (e) {
    }
}