var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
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
    $("#txtfromdate").datepicker('setDate', new Date(currentyear, today.getMonth(), today.getDate() - 10));
    $("#txttodate").datepicker('setDate', new Date());
    BindAllPostingData();
});
function BindAllPostingData() {
    var StartDate = $("#txtfromdate").val();
    var EndDate = $("#txttodate").val();
    $.ajax({
        url: rootUrl + "/api/AccountPostingApi/GetAllKariKalAccountDetails",
        type: "GET",
        dataType: "json",
        data: {
            FromDate: StartDate,
            ToDate: EndDate
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            var html = "";
            if (response.length > 0) {
                $('#tblAccountposting tbody').empty();
                for (var i = 0; i < response.length; i++) {
                    var SNO = i + 1;
                    var TRANS_DATE = response[i].TRANS_DATE;
                    var PHARMAMT = response[i].PHARMAMT;
                    var PHARMTAX = response[i].PHARMTAX;
                    var PHARMTOTAL = response[i].PHARMTOTAL;
                    var COLLECTEDAMT = response[i].COLLECTEDAMT;
                    var Concession = response[i].Concession;
                    var FREETOT = response[i].FREETOT;
                    var FREETAX = response[i].FREETAX;

                    html += "<tr>";
                    html += "<td>" + SNO + "</td>"; //0
                    html += "<td>" + TRANS_DATE + "</td>"; //1
                    html += "<td>" + PHARMAMT + "</td>"; //2
                    html += "<td>" + PHARMTAX + "</td>"; //3
                    html += "<td>" + PHARMTOTAL + "</td>"; //4
                    html += "<td>" + COLLECTEDAMT + "</td>"; //5
                    html += "<td>" + Concession + "</td>"; //6
                    html += "<td>" + FREETOT + "</td>"; //7
                    html += "<td>" + FREETAX + "</td>"; //8
                    html += "<td  onclick='OnselectedPatientsRowforAccPost(this)' style='text-align: center;cursor: pointer; ' > Export </td>";//7
                    html += "</tr>";
                }
                $('#tblAccountposting tbody').html(html);
            }
            else {
                $('#tblAccountposting tbody').empty();
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
}
function OnselectedPatientsRowforAccPost(e) {
    try {
        var cell = e.target || window.event.srcElement;
        var RowNum = cell.parentNode.rowIndex;

        var TRANS_DATE = document.getElementById("tblAccountposting").rows[RowNum].cells[1].innerHTML;
        var PHARMAMT = parseFloat(document.getElementById("tblAccountposting").rows[RowNum].cells[2].innerHTML);
        var PHARMTAX = parseFloat(document.getElementById("tblAccountposting").rows[RowNum].cells[3].innerHTML);
        var PHARMTOTAL = parseFloat(document.getElementById("tblAccountposting").rows[RowNum].cells[4].innerHTML);
        var COLLECTEDAMT = parseFloat(document.getElementById("tblAccountposting").rows[RowNum].cells[5].innerHTML);
        var Concession = parseFloat(document.getElementById("tblAccountposting").rows[RowNum].cells[6].innerHTML);
        var FREETOT = parseFloat(document.getElementById("tblAccountposting").rows[RowNum].cells[7].innerHTML);
        var FREETAX = parseFloat(document.getElementById("tblAccountposting").rows[RowNum].cells[8].innerHTML);
        var AccountPosting = {
            TRANS_DATE: TRANS_DATE,
            PHARMAMT: PHARMAMT,
            PHARMTAX: PHARMTAX,
            PHARMTOTAL: PHARMTOTAL,
            COLLECTEDAMT: COLLECTEDAMT,
            Concession: Concession,
            FREETOT: FREETOT,
            FREETAX: FREETAX
        }
        $.ajax({
            url: rootUrl + "/api/AccountPostingApi/CreateSalesLedgerKarikal",
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(AccountPosting),
            dataType: 'json',
            success: function (data) {
                if (data == 1) {
                    alert('Exported Successfully');
                }
                else {
                    alert('Export Failed');
                }
            },
            failure: function (response) {
                alert(response);
            },
            error: function (response) {
                alert(response);
            }
        });
    }
    catch (e) {

    }
}
function DatewisePostingReport() {
    try {
        var GetdataType = "Datewise";
        BindAllPostingData(GetdataType);
    }
    catch (e) {

    }
}
function Cancel() {
    try {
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
        $("#txtfromdate").datepicker('setDate', new Date(currentyear, today.getMonth(), today.getDate() - 10));
        $("#txttodate").datepicker('setDate', new Date());
        var GetdataType = "All";
        BindAllPostingData(GetdataType);
    }
    catch (e) {

    }
}

function GotoLogin() {
    try {
        window.location.href = "/Login/Login";
    }
    catch (e) {
    }
}