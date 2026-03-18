var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
$(document).ready(function () {
    CanBillDateBind();
    SearchDrugPm();
    GetClientDetailsPm();
});
function CanBillDateBind() {
    try {
        var today = new Date();
        var currentyear = today.getFullYear();
        var onetwentyyearback = currentyear - 120;
        var daterange = onetwentyyearback + ':' + currentyear;

        $('#txtCanfromdate1').datepicker({
            changeMonth: true,
            changeYear: true,
            yearRange: daterange,
            dateFormat: 'mm/dd/yy',
            endDate: "today",
            maxDate: today,
        });
        $('#txtCantodate1').datepicker({
            changeMonth: true,
            changeYear: true,
            yearRange: daterange,
            dateFormat: 'mm/dd/yy',
            endDate: "today",
            maxDate: today,
        });
        $("#txtCanfromdate1").datepicker('setDate', new Date());
        $("#txtCantodate1").datepicker('setDate', new Date());
    }
    catch (e) {
    }
}

function GetStoreNameProfitmargin() {
    var ClientID = $("#drpClientIDPm").val();

    if (ClientID != "0" ) {
        $.ajax({
            url: "/api/ProfitMarginReport/GetWarehouseNameProfitMargin",
            type: "GET",
            dataType: "json",
            data: { ClientID: ClientID },
            success: function (response) {
                if (response.length > 0) {
                    $('#drpPharmacyPm').empty();
                    $('#drpPharmacyPm')
                        .append($("<option></option>").val("0").html("All"));
                    for (i = 0; i < response.length; i++) {
                        var WarehouseID = response[i].WarehouseID;
                        var Warehouse = response[i].Warehouse;
                        $('#drpPharmacyPm')
                            .append($("<option></option>").val(WarehouseID).html(Warehouse));
                    }
                }
            }
        });
    }
    else {

        $('#drpPharmacyPm').empty();
        $('#drpPharmacyPm')
            .append($("<option></option>").val("0").html("All"));

    }
    GetProfitMarginDetails();
}

function SearchDrugPm() {
    function extractTerm(data) {
        return data.map(p => p.PH_CUR_DRUGBRANDNAME)
    }

    $("#txtDrugSearchPm").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/Pharma/Invoice/GetDrugFromDrugMaster",
                dataType: "json",
                data: {
                    SearchTearm: request.term
                },
                success: function (data) {
                    response($.map(data, function (item) {
                        return {
                            label: item.PH_CUR_DRUGBRANDNAME,
                            value: item.PH_CUR_DRUGCODE
                        };
                    }));
                }
            })
        },
        select: function (event, ui) {
            $("#txtDrugSearchPm").val(ui.item.label);
            return false;
        }
    });
}

function GetProfitMarginDetails() {
    var ProfitMarginModel = {
        ClientID: parseInt($("#drpClientIDPm").val()),
        Warehouse: "",
        FromDate: $("#txtCanfromdate1").val(),
        ToDate: $("#txtCantodate1").val(),
        Drugname: $("#txtDrugSearchPm").val().trim(),
        Top: parseInt($("#idTopnumber").val())
    }

    $.ajax({
        url: rootUrl + "/api/ProfitMarginReport/GetProfitMarginDetails",
        type: "POST",
        contentType: "application/json",
        dataType: "json",
        data: JSON.stringify(ProfitMarginModel),
        success: function (response) {
            BindProfitMargin(response);
        }
    });

}

function BindProfitMargin(response) {

    $("#tblProfitMargin tbody").empty();
    $("#tblProfitMargintotal tbody").empty();
    if (response.lstProfitMargin.length > 0) {
        var html = "";
        for (i = 0; i < response.lstProfitMargin.length; i++) {
            var Sno = i + 1;
            var DrugName = response.lstProfitMargin[i].DrugName;
            var Batch = response.lstProfitMargin[i].Batch;
            var ExpiryDate = response.lstProfitMargin[i].ExpiryDate;
            var SaleQty = response.lstProfitMargin[i].SaleQty;
            var PurchaseRatePerUnit = response.lstProfitMargin[i].PurchaseRatePerUnit;
            var PurchaseValue = response.lstProfitMargin[i].PurchaseValue;
            var SellingPricePerUnit = response.lstProfitMargin[i].SellingPricePerUnit;
            var SalesValue = response.lstProfitMargin[i].SalesValue;
            var DiscountValue = response.lstProfitMargin[i].DiscountValue;
            var NetSalevalue = response.lstProfitMargin[i].NetSalevalue;
            var MarginPerUnit = response.lstProfitMargin[i].MarginPerUnit;
            var TotalMargin = response.lstProfitMargin[i].TotalMargin;
            var MarginPercentage = response.lstProfitMargin[i].MarginPercentage;


            html += "<tr>";
            html += "<td>" + Sno + "</td>";
            html += "<td>" + DrugName + "</td>";
            html += "<td>" + Batch + "</td>";
            html += "<td>" + ExpiryDate + "</td>";
            html += "<td>" + SaleQty + "</td>";
            html += "<td>" + PurchaseRatePerUnit + "</td>";
            html += "<td>" + PurchaseValue + "</td>";
            html += "<td>" + SellingPricePerUnit + "</td>";
            html += "<td>" + SalesValue + "</td>";
            html += "<td>" + DiscountValue + "</td>";
            html += "<td>" + NetSalevalue + "</td>";
            html += "<td>" + MarginPerUnit + "</td>";
            html += "<td>" + TotalMargin + "</td>";
            html += "<td>" + MarginPercentage + "</td>";
            html += "<tr>";


        }
        $("#tblProfitMargin tbody").append(html);
        var html = "";

        var Total = "Total";
        var PurchaseValue = response.ProfitMarginTotal[0].PurchaseValue;
        var SalesValue = response.ProfitMarginTotal[0].SalesValue;
        var DiscountValue = response.ProfitMarginTotal[0].DiscountValue;
        var TotalMargin = response.ProfitMarginTotal[0].TotalMargin;
        var MarginPercentage = response.ProfitMarginTotal[0].MarginPercentage;
        html += "<tr>";
        html += "<td>" + Total + "</td>";
        html += "<td>" + PurchaseValue + "</td>";
        html += "<td>" + SalesValue + "</td>";
        html += "<td>" + DiscountValue + "</td>";
        html += "<td>" + TotalMargin + "</td>";
        html += "<td>" + MarginPercentage + "</td>";

        html += "<tr>";
        $("#tblProfitMargintotal tbody").append(html);

    }
    else {
        html += "<tr>";
        html += "<td style='text-align:center;' colspan='12'>No Records Found</td>";
        html += "</tr>";
        $("#tblProfitMargintotal tbody").append(html);
        $("#tblProfitMargin tbody").append(html);
    }
}

function GetClientDetailsPm() {
    $.ajax({
        url: rootUrl + "/api/ClientMaster/GetClinientByClinic",
        type: 'Get',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                for (i = 0; i < response.length; i++) {
                    var ClientName = response[i].ClientName;
                    var ClientID = response[i].SeqID;
                    $('#drpClientIDPm')
                        .append($("<option></option>").val(ClientID).html(ClientName));
                }
            }
        }
    })
}

function GetProfitMarginDetailsBySearch() {
    var ProfitMarginModel = {
        ClientID: parseInt($("#drpClientIDPm").val()),
        WarehouseID: parseInt($("#drpPharmacyPm").val()),
        FromDate: $("#txtCanfromdate1").val(),
        ToDate: $("#txtCantodate1").val(),
        Drugname: $("#txtDrugSearchPm").val().trim(),
        Top: parseInt($("#idTopnumber").val())
    }


    $.ajax({
        url: rootUrl + "/api/ProfitMarginReport/GetProfitMarginDetailsBySearch",
        method: "POST",
        contentType: "application/json",
        dataType: "json",

        data: JSON.stringify(ProfitMarginModel),
        success: function (response) {
            BindProfitMargin(response);

        }
    });


}

function GetProfitMarginPrint() {
    try {
        var ProfitMarginModel = {
            ClientID: parseInt($("#drpClientIDPm").val()),
            WarehouseID: parseInt($("#drpPharmacyPm").val()),
            FromDate: $("#txtCanfromdate1").val(),
            ToDate: $("#txtCantodate1").val(),
            Drugname: $("#txtDrugSearchPm").val().trim(),
                Top: parseInt($("#idTopnumber").val())          }
        if (ProfitMarginModel.ClientID != null || ProfitMarginModel.ClientID != "" || ProfitMarginModel.ClientID != "select") {
            $.ajax({
                url: rootUrl + "/api/ProfitMarginReport/GetProfitMarginPrint",
                type: 'POST',
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify(ProfitMarginModel),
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
                    html += "<div style='text-align: Center;'>" + ClientName + "</div><br/>";
                    html += "<div style='text-align: Center;'>" + Address1 + "</div><br/>";
                    html += "<div style='text-align: Center;'>" + Address2 + "</div><br/>";
                    if (ARNNo != "" && ARNNo != null) {
                        html += "<div style='margin-right:10px;float:left;'>D.L No: " + ARNNo + ",</div>";
                        if (DLNOs != "" && DLNOs != null) {
                            html += "<div style='margin-right:10px;float:left;'>" + DLNOs + " </div><br/>";
                        }
                    }

                    if (gstTypes == "Registered") {
                        html += "<div style='margin-right:10px;float:right;'>GST No: " + GstNo + "</div><br/>";
                    }
                    else {
                        html += "<div style='margin-right:10px;float:right;'></div>";
                    }
                    if (response.lstProfitMargin.length > 0) {
                        html += "<hr>";
                        html += "<p style='text-align:center'><strong>Profit Margin Report</strong></p> "

                        html += "<div ><table id='tblProfitMargintotal' style='align:center; margin-left:auto'; ><thead style='font-size: 12px;'>"
                        html += "<th></th><th>P.Value</th>"
                        html += "<th>Sales Value</th><th>Disc Value</th><th>T.Margin</th><th>Margin %</th></tr></thead>"

                        html += "<tbody style ='font-size:12px;text-align:right;'>"
                        html += "<hr>";

                        var Total = "Total";
                        var PurchaseValue = response.ProfitMarginTotal[0].PurchaseValue;
                        var SalesValue = response.ProfitMarginTotal[0].SalesValue;
                        var DiscountValue = response.ProfitMarginTotal[0].DiscountValue;
                        var TotalMargin = response.ProfitMarginTotal[0].TotalMargin;
                        var MarginPercentage = response.ProfitMarginTotal[0].MarginPercentage;
                        html += "<tr>";
                        html += "<td>" + Total + "</td>";
                        html += "<td>" + PurchaseValue + "</td>";
                        html += "<td>" + SalesValue + "</td>";
                        html += "<td>" + DiscountValue + "</td>";
                        html += "<td>" + TotalMargin + "</td>";
                        html += "<td>" + MarginPercentage + "</td>";
                        html += "<tr>";

                        html += "</tbody>";

                        html += "<table id='tblProfitMargin' style='width:100%;' ><thead style='font-size: 12px;'>"
                        html += "<tr><th>S.No</th><th>Drug Name</th>"
                        html += "<th>Batch</th><th>Expiry Date</th><th>Sale Qty</th><th>PR/Unit</th><th>P.Value</th>"
                        html += "<th>SP/Unit</th><th>Sales Value</th><th>Disc Value</th><th>NS Value</th><th>M/unit</th><th>T.Margin</th><th>Margin %</th></tr></thead>"

                        html += "<tbody style ='font-size:12px;text-align:center;'>"
                        html += "<hr>";
                        for (var i = 0; i < response.lstProfitMargin.length; i++) {


                            var Sno = i + 1;
                            var DrugName = response.lstProfitMargin[i].DrugName;
                            var Batch = response.lstProfitMargin[i].Batch;
                            var ExpiryDate = response.lstProfitMargin[i].ExpiryDate;
                            var SaleQty = response.lstProfitMargin[i].SaleQty;
                            var PurchaseRatePerUnit = response.lstProfitMargin[i].PurchaseRatePerUnit;
                            var PurchaseValue = response.lstProfitMargin[i].PurchaseValue;
                            var SellingPricePerUnit = response.lstProfitMargin[i].SellingPricePerUnit;
                            var SalesValue = response.lstProfitMargin[i].SalesValue;
                            var DiscountValue = response.lstProfitMargin[i].DiscountValue;
                            var NetSalevalue = response.lstProfitMargin[i].NetSalevalue;
                            var MarginPerUnit = response.lstProfitMargin[i].MarginPerUnit;
                            var TotalMargin = response.lstProfitMargin[i].TotalMargin;
                            var MarginPercentage = response.lstProfitMargin[i].MarginPercentage;

                            html += "<td>" + Sno + "</td>";
                            html += "<td>" + DrugName + "</td>";
                            html += "<td>" + Batch + "</td>";
                            html += "<td>" + ExpiryDate + "</td>";
                            html += "<td>" + SaleQty + "</td>";
                            html += "<td>" + PurchaseRatePerUnit + "</td>";
                            html += "<td>" + PurchaseValue + "</td>";
                            html += "<td>" + SellingPricePerUnit + "</td>";
                            html += "<td>" + SalesValue + "</td>";
                            html += "<td>" + DiscountValue + "</td>";
                            html += "<td>" + NetSalevalue + "</td>";
                            html += "<td>" + MarginPerUnit + "</td>";
                            html += "<td>" + TotalMargin + "</td>";
                            html += "<td>" + MarginPercentage + "</td>";
                            html += "<tr>";

                        }
                        html += "</tbody>";



                        sessionStorage.setItem("PrintProfitMargin", html);
                        openRequestedPopupProfitMarginReport()
                    }
                   
                    
                },
                complete: function () { $("#loading").css("display", "none"); }
            })
        }
        else {
            alert("Please Select Valid Input");

        }
    }
    catch (e) { console.log(e); }
}

function openRequestedPopupProfitMarginReport() {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    var url = rootUrl + '/Pharmacy/ProfitMargin/ProfitMarginPrint';
    window.open(url, '_blank');
    sessionStorage.setItem("PrintProfitMargin", "");
}