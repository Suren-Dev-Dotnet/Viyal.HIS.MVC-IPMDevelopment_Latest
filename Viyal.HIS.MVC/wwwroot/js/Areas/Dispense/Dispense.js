
$(document).ready(function () {
    CurrentDate();
    GetStoreName();

    $("#tblBillHold tbody").on('click', 'td', function () {
        var indexx = $(this).index();
        if (indexx != 11) {
            SelectHoldBillRow($(this));
        }
    });
    $('#btnBillSave').click(function (event) {
        event.stopPropagation();
        BillSave();
    });
    SearchState();
    GetIntGroupSearch();
    GetIntSearchCity();
    GetIntentSearchCountry();
    GetFeaturesByRolee()
    GetEditGroupMasterByHospital();

});

var hasDiscountFeature;
function GetFeaturesByRolee() {
    try {
        var newurl = rootUrl + "/api/UserRoleApi/GetAllFeaturesByRoleID";
        // console.log("Fetching features from:", newurl); Debugging API URL

        $.ajax({
            url: newurl,
            type: 'GET',
            contentType: "application/json",
            dataType: "json",
            success: function (response) {
                console.log("API Response:", response);

                hasDiscountFeature = response.some(feature => feature.FeatureName === "Pharmacy Dispense Discount");

                if (hasDiscountFeature) {
                    // console.log("Discount feature is available, showing #trDiscount.");
                    $("#DiscountSectionTH").show();
                } else {
                    console.log("Discount feature is NOT available, hiding #trDiscount.");
                    //$("#thDiscount").hide();
                    $("#DiscountSectionTH").hide();
                }
            },
            error: function (response) {
                // console.error("Error fetching features:", response);
                alert("Error fetching features: " + response.responseText);
            }
        });
    } catch (e) {
        console.error("Exception in GetFeaturesByRole:", e);
    }
}


function GetExpiryNotification() {
    var StoreID = $("#ddlStoreName option:selected").val();
    $.ajax({
        url: "/api/ExpiryReport/GetClientDetailsByWarehosueIDExpiryReport",
        type: "GET",
        dataType: "json",
        data: { WarehouseID: StoreID },
        success: function (response) {
            if (response.length > 0) {
                GetExpiryDrugByStore(response);
            }
            else {
                $("#txtExpbutton").prop('hidden', true);
            }
        }
    });

}
function PendingAmt() {
    $('#modal-Pay').modal('show');
}
function GetCurretntStockByDrugCode(DrugCode, StoreName, gstType) {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    var isSalesRetrun = false;
    if ($("#chkSalesRetun").is(':checked')) {
        isSalesRetrun = true;
    }
    $.ajax({
        url: "/Pharma/Dispense/GetCurrentStockByDrugCode",
        type: "GET",
        data: {
            DrugCode: DrugCode,
            StoreName: StoreName,
            GstType: gstType,
            isSalesRetrun: isSalesRetrun
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                var html = "";
                var table = document.getElementById("tblDrugSales");
                var tbodyRowCount = table.tBodies[0].rows.length;
                if (response.length <= 1)   {
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        var PH_CUR_DRUGCODE = response[PCHeader].PH_CUR_DRUGCODE;
                        var PH_CUR_DRUGBRANDNAME = response[PCHeader].PH_CUR_DRUGBRANDNAME;
                        var PH_CUR_STOCK_EXPIRYDT = response[PCHeader].PH_CUR_STOCK_EXPIRYDT;
                        var DISPENSE_EXPIRYDT = response[PCHeader].DispenseExpiry;
                        //Date checked in Store Procedure -Habib 07/07/21
                        //if (PH_CUR_STOCK_EXPIRYDT != "") {
                        //    var getpurchase = GetDispnesePurchaseExpiry(DISPENSE_EXPIRYDT);
                        //    if (getpurchase == false) {
                        //        alert("Cannot Dispense Expired Drug");
                        //        $('#txtDrugSearch').val('');
                        //        return false;
                        //    }
                        //}
                        var PH_CUR_STOCK_BILLINGPRICE = response[PCHeader].PH_CUR_STOCK_BILLINGPRICE;
                        var PH_CUR_STOCK_BATCHNO = response[PCHeader].PH_CUR_STOCK_BATCHNO;
                        var PH_CUR_STOCK = response[PCHeader].PH_CUR_STOCK;

                        var PH_ITEM_DRUG_VAT = response[PCHeader].PH_ITEM_DRUG_VAT;
                        var PH_CUR_STOCKUOM = response[PCHeader].PH_CUR_STOCKUOM;
                        var PH_ITEM_HSNCODE = response[PCHeader].PH_ITEM_HSNCODE;
                        var PH_CUR_STOCK_PURCHCOST = response[PCHeader].PH_CUR_STOCK_PURCHCOST;
                        var ExpiryDt = response[PCHeader].ExpiryDt;
                        var PH_ITEM_RACK = response[PCHeader].PH_ITEM_RACK;
                        var Sno = tbodyRowCount + 1;
                        var $tr = $('#tblDrugSales tr[data-id="' + PH_CUR_DRUGCODE + '"]');
                        var chkIntent = document.getElementById("chkIntent").checked;
                        if ($tr.length === 0) {
                            var DiscountPre = $("#txtDisc").val();
                            if (DiscountPre !== "")
                                DiscountPre = parseFloat($("#txtDisc").val());
                            else
                                DiscountPre = 0;
                            if (chkIntent == true) {
                                html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\" data-Batch=\"" + PH_CUR_STOCK_BATCHNO + "\"><td>" + Sno + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";
                                if (PH_ITEM_RACK !== "")
                                    html += "<td>" + PH_CUR_DRUGBRANDNAME + " / <span style='color:Red;'>" + PH_ITEM_RACK + "</span></td>";
                                else
                                    html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                                html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";
                                html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";
                                //html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";
                                html += "<td>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                                if (hasDiscountFeature) {
                                    html += "<td><input value=" + 0 + " disabled style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";
                                }
                                else {
                                    html += `<td style="display: none;"><input type="hidden" value="${0}" /></td>`;
                                }
                                html += "<td><input value=''style='height:28px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/> " + PH_CUR_STOCK + "</td>";
                                html += "<td  class='AmountCell'></td>";
                                html += "<td class='TaxCell'></td>";
                                html += "<td class='TotalAmountCell'></td>";
                                html += "<td style='display:none;'>" + PH_ITEM_DRUG_VAT + "</td>";
                                html += "<td>";
                                html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' class='img1'>";
                                html += "</td><td style='display:none;'>" + PH_CUR_STOCK + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                                html += "<td style='display:none;'>" + ExpiryDt + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_STOCKUOM + "</td>";
                                html += "<td style='display:none;'>" + PH_ITEM_HSNCODE + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_DRUGBRANDNAME + "</td></tr>";
                            }
                            else {
                                html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\" data-Batch=\"" + PH_CUR_STOCK_BATCHNO + "\"><td>" + Sno + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";
                                if (PH_ITEM_RACK !== "")
                                    html += "<td>" + PH_CUR_DRUGBRANDNAME + " / <span style='color:Red;'>" + PH_ITEM_RACK + "</span></td>";
                                else
                                    html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                                html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";
                                html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";
                                html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";
                                //html += "<td><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";
                                if (hasDiscountFeature) {
                                    html += "<td><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";
                                } else {
                                    html += `<td style="display: none;">
                                       <input type="hidden" value="${DiscountPre}" /></td>`;
                                }
                                html += "<td><input value='' style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/> " + PH_CUR_STOCK + "</td>";
                                html += "<td  class='AmountCell'></td>";
                                html += "<td class='TaxCell'></td>";
                                html += "<td class='TotalAmountCell'></td>";
                                html += "<td style='display:none;'>" + PH_ITEM_DRUG_VAT + "</td>";
                                html += "<td>";
                                html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' class='img1'>";
                                html += "</td><td style='display:none;'>" + PH_CUR_STOCK + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                                html += "<td style='display:none;'>" + ExpiryDt + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_STOCKUOM + "</td>";
                                html += "<td style='display:none;'>" + PH_ITEM_HSNCODE + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_DRUGBRANDNAME + "</td></tr>";
                            }
                            $("#tblDrugSales tbody").append(html);
                            $("#tblDrugSales").find("input[type='text']").last().focus();
                            $("#txtDrugSearch").val('');
                            html = "";
                        }
                    }
                }
                else {
                    $("#tblSelectBatch tbody").empty();
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        var PH_CUR_DRUGCODE = response[PCHeader].PH_CUR_DRUGCODE;
                        var PH_CUR_DRUGBRANDNAME = response[PCHeader].PH_CUR_DRUGBRANDNAME;
                        var PH_CUR_STOCK_EXPIRYDT = response[PCHeader].PH_CUR_STOCK_EXPIRYDT;
                        var PH_CUR_STOCK_BILLINGPRICE = response[PCHeader].PH_CUR_STOCK_BILLINGPRICE;
                        var PH_CUR_STOCK_BATCHNO = response[PCHeader].PH_CUR_STOCK_BATCHNO;
                        var PH_CUR_STOCK = response[PCHeader].PH_CUR_STOCK;

                        var PH_ITEM_DRUG_VAT = response[PCHeader].PH_ITEM_DRUG_VAT;
                        // var PH_CUR_STOCKUOM = response[PCHeader].PH_CUR_STOCKUOM;
                        //var PH_ITEM_HSNCODE = response[PCHeader].PH_ITEM_HSNCODE;
                        // var PH_CUR_STOCK_PURCHCOST = response[PCHeader].PH_CUR_STOCK_PURCHCOST;
                        html += "<tr  onclick='SelectedBatchChange(this)' data-id=\"" + PH_CUR_DRUGCODE + "\">";
                        html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";
                        html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                        html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";
                        html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";
                        html += "<td>" + PH_CUR_STOCK + "</td>";
                        html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td></tr>";
                        $("#tblSelectBatch tbody").append(html);
                        html = "";
                    }
                    $("#ModalAdd").modal('show');

                }
            }
            else {
                alert("Cannot Dispense Expired Drug");
                $('#txtDrugSearch').val('');
                return false;
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function GetCurrentStockByDrugCodeAndBatch(DrugCode, StoreName, Btach, Qty, GstType) {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    $.ajax({
        url: "/Pharma/Dispense/GetCurrentStockByDrugCodeAndBatch",
        type: "GET",
        data: {
            DrugCode: DrugCode,
            StoreName: StoreName,
            Batch: Btach,
            GstType: GstType
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            var gst = $('#lblGst').html();
            if (response.length > 0) {
                var html = "";
                var table = document.getElementById("tblDrugSales");
                var tbodyRowCount = table.tBodies[0].rows.length;
                var DiscountPre = $("#txtDisc").val();
                if (DiscountPre !== "")
                    DiscountPre = parseFloat($("#txtDisc").val());
                else
                    DiscountPre = 0;
                if (response.length <= 1) {
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        var PH_CUR_DRUGCODE = response[PCHeader].PH_CUR_DRUGCODE;
                        var PH_CUR_DRUGBRANDNAME = response[PCHeader].PH_CUR_DRUGBRANDNAME;
                        var PH_CUR_STOCK_EXPIRYDT = response[PCHeader].PH_CUR_STOCK_EXPIRYDT;
                        var PH_CUR_STOCK_BILLINGPRICE = response[PCHeader].PH_CUR_STOCK_BILLINGPRICE;
                        var PH_CUR_STOCK_BATCHNO = response[PCHeader].PH_CUR_STOCK_BATCHNO;
                        var PH_CUR_STOCK = response[PCHeader].PH_CUR_STOCK;
                        var PH_ITEM_DRUG_VAT = response[PCHeader].PH_ITEM_DRUG_VAT;
                        var PH_CUR_STOCKUOM = response[PCHeader].PH_CUR_STOCKUOM;
                        var PH_ITEM_HSNCODE = response[PCHeader].PH_ITEM_HSNCODE;
                        var PH_CUR_STOCK_PURCHCOST = response[PCHeader].PH_CUR_STOCK_PURCHCOST;
                        var ExpiryDt = response[PCHeader].ExpiryDt;
                        var DISPENSE_EXPIRYDT = response[PCHeader].DispenseExpiry;
                        var chkIntent = document.getElementById("chkIntent").checked;
                        var PH_ITEM_RACK = response[PCHeader].PH_ITEM_RACK;
                        if (Qty > PH_CUR_STOCK) {
                            Qty = 0;
                            alert('Stock Limit Exceeded For ' + PH_CUR_DRUGBRANDNAME);
                            //errormsg += 'Stock Limit Exceeded For ' + PH_CUR_DRUGBRANDNAME+'. /n';
                        }
                        if (gst == "Registered") {
                            if (chkIntent == true) {
                                var amount = parseFloat(Qty * PH_CUR_STOCK_PURCHCOST).toFixed(2);
                                var Tax = parseFloat(PH_ITEM_DRUG_VAT).toFixed(2);
                                var vatamt = parseFloat((amount * Tax) / 100).toFixed(2);
                                var total = parseFloat(amount) + parseFloat(vatamt);
                                total = total.toFixed(2);
                            }
                            else {
                                var amount = parseFloat(Qty * PH_CUR_STOCK_BILLINGPRICE).toFixed(2);
                                var Tax = parseFloat(PH_ITEM_DRUG_VAT).toFixed(2);
                                var vatamt = parseFloat((amount * Tax) / 100).toFixed(2);
                                var total = parseFloat(amount) + parseFloat(vatamt);
                                total = total.toFixed(2);
                            }

                        }

                        else {
                            if (chkIntent == true) {
                                var amount = parseFloat(Qty * PH_CUR_STOCK_PURCHCOST).toFixed(2);
                                var Tax = "";
                                var vatamt = 0;
                                var total = parseFloat(amount);
                                total = total.toFixed(2);
                            }
                            else {
                                var amount = parseFloat(Qty * PH_CUR_STOCK_BILLINGPRICE).toFixed(2);
                                var Tax = "";
                                var vatamt = 0;
                                var total = parseFloat(amount);
                                total = total.toFixed(2);
                            }

                        }
                        //Date checked in Store Procedure -Habib 07/07/21
                        //if (PH_CUR_STOCK_EXPIRYDT != "") {
                        //    var getpurchase = GetDispnesePurchaseExpiry(DISPENSE_EXPIRYDT);
                        //    if (getpurchase == false) {
                        //        alert("Cannot Dispense Expired Drug");
                        //        $('#txtDrugSearch').val('');
                        //        return false;
                        //    }
                        //}

                        var Sno = tbodyRowCount + 1;

                        var $tr = $('#tblDrugSales tr[data-id="' + PH_CUR_DRUGCODE + '"]');
                        if ($tr.length === 0) {
                            if (chkIntent == true) {
                                html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\" data-Batch=\"" + PH_CUR_STOCK_BATCHNO + "\"><td>" + Sno + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";
                                if (PH_ITEM_RACK !== "")
                                    html += "<td>" + PH_CUR_DRUGBRANDNAME + " / <span style='color:Red;'>" + PH_ITEM_RACK + "</span></td>";
                                else
                                    html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                                html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";
                                html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";
                                //html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";
                                html += "<td>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                                if (hasDiscountFeature) {
                                    html += "<td><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";
                                } else {
                                    html += `<td style="display: none;">
                                       <input type="hidden" value="${DiscountPre}" /></td>`;
                                }                               
                                html += "<td><input style='height:28px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' value='" + Qty + "' onkeypress='return isNumberKey(event)'/> " + PH_CUR_STOCK + "</td></td>";
                                html += "<td  class='AmountCell'>" + amount + "</td>";
                                html += "<td class='TaxCell'>" + vatamt + "</td>";
                                html += "<td class='TotalAmountCell'>" + total + "</td>";
                                html += "<td style='display:none;'>" + PH_ITEM_DRUG_VAT + "</td>";
                                html += "<td>";
                                html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' class='img1'>";
                                html += "</td><td style='display:none;'>" + PH_CUR_STOCK + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                                html += "<td style='display:none;'>" + ExpiryDt + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_STOCKUOM + "</td>";
                                html += "<td style='display:none;'>" + PH_ITEM_HSNCODE + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_DRUGBRANDNAME + "</td></tr>";
                                $("#tblDrugSales tbody").append(html);
                                $("#tblDrugSales").find("input[type='text']").last().focus();
                                $("#txtDrugSearch").val('');
                                html = "";
                            }
                            else {
                                html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\" data-Batch=\"" + PH_CUR_STOCK_BATCHNO + "\"><td>" + Sno + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";
                                if (PH_ITEM_RACK !== "")
                                    html += "<td>" + PH_CUR_DRUGBRANDNAME + " / <span style='color:Red;'>" + PH_ITEM_RACK + "</span></td>";
                                else
                                    html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                                html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";
                                html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";
                                html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";
                                if (hasDiscountFeature) {
                                    html += "<td><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";
                                } else {
                                    html += `<td style="display: none;">
                                       <input type="hidden" value="${DiscountPre}" /></td>`;
                                }
                                html += "<td><input style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' value='" + Qty + "' onkeypress='return isNumberKey(event)'> " + PH_CUR_STOCK + "</td></td>";
                                html += "<td  class='AmountCell'>" + amount + "</td>";
                                html += "<td class='TaxCell'>" + vatamt + "</td>";
                                html += "<td class='TotalAmountCell'>" + total + "</td>";
                                html += "<td style='display:none;'>" + PH_ITEM_DRUG_VAT + "</td>";
                                html += "<td>";
                                html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' class='img1'>";
                                html += "</td><td style='display:none;'>" + PH_CUR_STOCK + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                                html += "<td style='display:none;'>" + ExpiryDt + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_STOCKUOM + "</td>";
                                html += "<td style='display:none;'>" + PH_ITEM_HSNCODE + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_DRUGBRANDNAME + "</td></tr>";
                                $("#tblDrugSales tbody").append(html);
                                $("#tblDrugSales").find("input[type='text']").last().focus();
                                $("#txtDrugSearch").val('');
                                html = "";
                            }


                        }
                        else {
                            var $tr = $('#tblDrugSales tr[data-Batch="' + PH_CUR_STOCK_BATCHNO + '"]');
                            if ($tr.length === 0) {
                                if (chkIntent == true) {
                                    html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\" data-Batch=\"" + PH_CUR_STOCK_BATCHNO + "\"><td>" + Sno + "</td>";
                                    html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";
                                    if (PH_ITEM_RACK !== "")
                                        html += "<td>" + PH_CUR_DRUGBRANDNAME + " / <span style='color:Red;'>" + PH_ITEM_RACK + "</span></td>";
                                    else
                                        html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                                    html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";
                                    html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";
                                    //html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";
                                    html += "<td>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                                    if (hasDiscountFeature) {
                                        html += "<td><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";
                                    } else {
                                        html += `<td style="display: none;">
                                       <input type="hidden" value="${DiscountPre}" /></td>`;
                                    }                                
                                    html += "<td><input value=''style='height:28px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' value='" + Qty + "'  onkeypress='return isNumberKey(event)'/> " + PH_CUR_STOCK + "</td>";
                                    html += "<td  class='AmountCell'>" + amount + "</td>";
                                    html += "<td class='TaxCell'>" + vatamt + "</td>";
                                    html += "<td class='TotalAmountCell'>" + total + "</td>";
                                    html += "<td style='display:none;'>" + PH_ITEM_DRUG_VAT + "</td>";
                                    html += "<td>"
                                    html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' class='img1'>";
                                    html += "</td><td style='display:none;'>" + PH_CUR_STOCK + "</td>";
                                    html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                                    html += "<td style='display:none;'>" + ExpiryDt + "</td>";
                                    html += "<td style='display:none;'>" + PH_CUR_STOCKUOM + "</td>";
                                    html += "<td style='display:none;'>" + PH_ITEM_HSNCODE + "</td>";
                                    html += "<td style='display:none;'>" + PH_CUR_DRUGBRANDNAME + "</td></tr>";
                                    $("#tblDrugSales tbody").append(html);
                                    $("#tblDrugSales").find("input[type='text']").last().focus();
                                    $("#txtDrugSearch").val('');
                                    html = "";
                                }
                                else {
                                    html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\" data-Batch=\"" + PH_CUR_STOCK_BATCHNO + "\"><td>" + Sno + "</td>";
                                    html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";
                                    if (PH_ITEM_RACK !== "")
                                        html += "<td>" + PH_CUR_DRUGBRANDNAME + " / <span style='color:Red;'>" + PH_ITEM_RACK + "</span></td>";
                                    else
                                        html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                                    html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";
                                    html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";
                                    html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";
                                    if (hasDiscountFeature) {
                                        html += "<td><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";
                                    } else {
                                        html += `<td style="display: none;">
                                       <input type="hidden" value="${DiscountPre}" /></td>`;
                                    }
                                    html += "<td><input style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' value='" + Qty + "' onkeypress='return isNumberKey(event)'> " + PH_CUR_STOCK + "</td></td>";
                                    html += "<td  class='AmountCell'>" + amount + "</td>";
                                    html += "<td class='TaxCell'>" + vatamt + "</td>";
                                    html += "<td class='TotalAmountCell'>" + total + "</td>";
                                    html += "<td style='display:none;'>" + PH_ITEM_DRUG_VAT + "</td>";
                                    html += "<td>";
                                    html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' class='img1'>";
                                    html += "</td><td style='display:none;'>" + PH_CUR_STOCK + "</td>";
                                    html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                                    html += "<td style='display:none;'>" + ExpiryDt + "</td>";
                                    html += "<td style='display:none;'>" + PH_CUR_STOCKUOM + "</td>";
                                    html += "<td style='display:none;'>" + PH_ITEM_HSNCODE + "</td>";
                                    html += "<td style='display:none;'>" + PH_CUR_DRUGBRANDNAME + "</td></tr>";
                                    $("#tblDrugSales tbody").append(html);
                                    $("#tblDrugSales").find("input[type='text']").last().focus();
                                    $("#txtDrugSearch").val('');
                                    html = "";
                                }
                            }
                            else {
                                alert("Already Drug and Batch Added");
                                //errormsg += "Already Drug and Batch Added. /n";
                            }
                        }
                        TotalCalculation();
                        TotalDiscountCalculation();
                        //$("#txtDrugSearch").focus();
                    }
                }
            }
            else {
                alert("Cannot Dispense Expired Drug");
                //errormsg += "Cannot Dispense Expired Drug. /n";
                $('#txtDrugSearch').val('');
                return false;
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function SelectedBatchChange(selectedrow) {
    var myrow = selectedrow.rowIndex;
    var DrugCode = selectedrow.cells[0].innerHTML;
    var Batch = selectedrow.cells[2].innerHTML;
    var StoreName = $('#ddlStoreName :selected').text();
    var gstType = $('#lblGst').html();
    GetCurrentStockBatchByDrugCodeAndBatch(DrugCode, StoreName, Batch, 0, gstType);
    //  $('#modal-default').modal().hide();
    $("#ModalAdd").modal('hide');
}
function CalculateTableRowAmount() {
    try {
        var tblDrugSales = document.getElementById("tblDrugSales");
        //$("#tblDrugSales");
    }
    catch (e) { console.log(e); }
}
function SearchDrug() {
    var StoreName = $('#ddlStoreName :selected').text();
    var isSalesRetrun = false;
    if ($("#chkSalesRetun").is(':checked')) {
        isSalesRetrun = true;
    }
    $("#txtDrugSearch").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/Pharma/Dispense/GetDrugSearchByFreeText",
                type: "GET",
                data: {
                    SearchTearm: request.term,
                    StoreName: StoreName,
                    isSalesRetrun: isSalesRetrun
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el.PH_CUR_DRUGBRANDNAME,
                            value: el.PH_CUR_DRUGCODE
                        };
                    }));
                }
            });
        },
        focus: function (event, ui) {
            event.preventDefault();
            //$("#txtDrugSearch").val(ui.item.label);
        },
        select: function (event, ui) {
            // $("#txtDrugSearch").prop('disabled', true);
            $("#txtDrugSearch").val(ui.item.label);
            var DrugCode = parseInt(ui.item.value);
            var chkIntent = document.getElementById("chkIntent").checked;
            if (chkIntent == true) {
                GetCurretntStockByDrugCode(DrugCode, StoreName, gstType);
                return false;
            }
            var gstType = $('#lblGst').html();

            /*GetDispnesePurchaseExpiry(StoreName);*/
            GetCurretntStockByDrugCode(DrugCode, StoreName, gstType);
            return false;
        },
        minLength: 0
    });
}
function isNumeric(n) {
    return !isNaN(parseFloat(n)) && isFinite(n);
}
function isNumberKey(evt) {
    var charCode = (evt.which) ? evt.which : event.keyCode
    if (charCode > 32 && (charCode < 48 || charCode > 57) || (charCode == 32))

        return false;

    return true;
}
function QtyValu(SelectedRow) {  // SR_DEV -- issue 3 ticket no 497
    var StoreName = $('#ddlStoreName :selected').text();
    // var DrugName = $("#txtSearchDrugType").val();
    var row = SelectedRow.parentNode.parentNode;
    var rowIndex = SelectedRow.rowIndex;
    var DiscountAmt = 0;
    if ($("#txtDiscountAmt").val().length > 0)
        DiscountAmt = parseFloat($("#txtDiscountAmt").val());
    var Qty = parseInt(row.cells[7].getElementsByTagName("input")[0].value);
    if (row.cells[6].getElementsByTagName("input")[0].value != "" && row.cells[6].getElementsByTagName("input")[0].value <= 100) {
        var DiscountPre = parseFloat(row.cells[6].getElementsByTagName("input")[0].value);
    }
    else {
        alert("Discount percentage cannot exceed 100%");
        DiscountPre = 0;
    }


    var CurrentQty = parseInt(row.cells[13].innerHTML);
    var Gst = parseFloat(row.cells[11].innerHTML);
    var gstTypes = $('#lblGst').html();
    var chkIntent = document.getElementById("chkIntent").checked;
    if ($("#chkSalesRetun").is(':checked')) {
        isSalesRetrun = true;
        if (gstTypes == "Registered") {
            var sno = row.cells[0].innerHTML;
            var Itemname = row.cells[1].innerHTML;
            var Batchno = row.cells[3].innerHTML;
            var ExpiryDate = row.cells[4].innerHTML;
            var DrugCode = parseInt(row.cells[1].innerHTML);
            var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
            $.ajax({
                url: "/Pharma/Dispense/DrugCalculation",
                type: "GET",
                data: {
                    Qty: Qty,
                    DrugCode: DrugCode,
                    StoreName: StoreName,
                    Batch: Batchno,
                    DisPre: DiscountPre,
                    GST: Gst,
                    DisTotal: DiscountAmt,
                    Intent: chkIntent
                },
                dataType: "json",

                success: function (response) {
                    if (response.length > 0) {
                        for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                            var NewBilling = response[PCHeader].NewBilling;
                            var Tax = response[PCHeader].Tax;
                            var TotalAmt = response[PCHeader].TotalAmt;
                            var DiscountPrize = parseFloat(response[PCHeader].DiscountPrize);
                            var DisTotalAmount = response[PCHeader].DisTotalAmount;
                            var BillingCost = response[PCHeader].BillingCost;
                            row.cells[8].innerHTML = NewBilling;
                            row.cells[9].innerHTML = Tax;
                            row.cells[10].innerHTML = TotalAmt;
                            //if(DiscountPrize>0)
                            //    row.cells[5].innerHTML = DiscountPrize;
                            //else
                            //    row.cells[5].innerHTML = BillingCost;

                            var html = "<td><input value='" + DiscountPre + "' style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/>" + DiscountPrize + "</td>";
                            row.cells[6].innerHTML = html;
                            $("#txtDiscountAmt").val(DisTotalAmount);
                            TotalCalculation();
                            //  TotalDiscountCalculation();
                            $("#txtDrugSearch").focus();
                        }
                    }
                }
            });
        }
    }
    else {
        if (Qty <= CurrentQty) {
            if (gstTypes == "Registered") {

                var sno = row.cells[0].innerHTML;
                var Itemname = row.cells[1].innerHTML;
                var Batchno = row.cells[3].innerHTML;
                var ExpiryDate = row.cells[4].innerHTML;
                var DrugCode = parseInt(row.cells[1].innerHTML);
                var BillCost = parseFloat(row.cells[5].innerHTML);
                var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
                $.ajax({
                    url: "/Pharma/Dispense/DrugCalculation",
                    type: "GET",
                    data: {
                        Qty: Qty,
                        DrugCode: DrugCode,
                        StoreName: StoreName,
                        Batch: Batchno,
                        DisPre: DiscountPre,
                        GST: Gst,
                        DisTotal: DiscountAmt,
                        Intent: chkIntent,
                        Cost: BillCost
                    },
                    dataType: "json",

                    success: function (response) {
                        if (response.length > 0) {
                            for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                                var NewBilling = response[PCHeader].NewBilling;
                                var Tax = response[PCHeader].Tax;
                                var TotalAmt = response[PCHeader].TotalAmt;
                                var DiscountPrize = parseFloat(response[PCHeader].DiscountPrize);
                                var DisTotalAmount = response[PCHeader].DisTotalAmount;
                                var BillingCost = response[PCHeader].BillingCost;
                                row.cells[8].innerHTML = NewBilling;
                                row.cells[9].innerHTML = Tax;
                                row.cells[10].innerHTML = TotalAmt;
                                //if(DiscountPrize>0)
                                //    row.cells[5].innerHTML = DiscountPrize;
                                //else
                                //    row.cells[5].innerHTML = BillingCost;

                                var html = "<td><input value='" + DiscountPre + "' style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/>" + DiscountPrize + "</td>";
                                row.cells[6].innerHTML = html;
                                $("#txtDiscountAmt").val(DisTotalAmount);
                                TotalCalculation();
                                //  TotalDiscountCalculation();
                                $("#txtDrugSearch").focus();
                            }
                        }
                    }
                });
            }
            else if (gstTypes == "UnRegistered") {

                var sno = row.cells[0].innerHTML;
                var Itemname = row.cells[1].innerHTML;
                var Batchno = row.cells[3].innerHTML;
                var ExpiryDate = row.cells[4].innerHTML;
                var DrugCode = parseInt(row.cells[1].innerHTML);
                var BillCost = parseFloat(row.cells[5].innerHTML);
                var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
                $.ajax({
                    url: "/Pharma/Dispense/DrugCalculation",
                    type: "GET",
                    data: {
                        Qty: Qty,
                        DrugCode: DrugCode,
                        StoreName: StoreName,
                        Batch: Batchno,
                        DisPre: DiscountPre,
                        GST: 0,
                        DisTotal: DiscountAmt,
                        Intent: chkIntent,
                        Cost: BillCost
                    },
                    dataType: "json",

                    success: function (response) {
                        if (response.length > 0) {
                            for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                                var NewBilling = response[PCHeader].NewBilling;
                                var Tax = response[PCHeader].Tax;
                                var TotalAmt = response[PCHeader].TotalAmt;
                                var DiscountPrize = parseFloat(response[PCHeader].DiscountPrize);
                                var DisTotalAmount = response[PCHeader].DisTotalAmount;
                                var BillingCost = response[PCHeader].BillingCost;
                                row.cells[8].innerHTML = NewBilling;
                                row.cells[9].innerHTML = Tax;
                                row.cells[10].innerHTML = TotalAmt;
                                //if(DiscountPrize>0)
                                //    row.cells[5].innerHTML = DiscountPrize;
                                //else
                                //    row.cells[5].innerHTML = BillingCost;

                                var html = "<td><input value='" + DiscountPre + "' style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/>" + DiscountPrize + "</td>";    //SR ticket no 497                           
                                row.cells[6].innerHTML = html;
                                $("#txtDiscountAmt").val(DisTotalAmount);
                                TotalCalculation();
                                //  TotalDiscountCalculation();
                                $("#txtDrugSearch").focus();
                            }
                        }
                    }
                });
            }
        }
        else {
            if (Qty === "" || Qty === 0 || isNaN(Qty)) {  // SR_DEV -- issue 3 ticket no 497

                row.cells[8].innerHTML = 0;
                row.cells[9].innerHTML = 0;
                row.cells[10].innerHTML = 0;
                if (DiscountPre <= 100) {
                    let DiscountPrize = 0;
                    var html = "<td><input value='" + DiscountPre + "' style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/>" + DiscountPrize + "</td>";
                    row.cells[6].innerHTML = html;
                }
                else {
                    let DiscountPre = 0;
                    let DiscountPrize = 0;
                    var html = "<td><input value='" + DiscountPre + "' style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/>" + DiscountPrize + "</td>";
                    row.cells[6].innerHTML = html;

                }


                $("#txtDiscountAmt").val(DisTotalAmount);
                TotalCalculation();
                $("#txtDrugSearch").focus();
                row.cells[6].getElementsByTagName("input")[0].focus();
            }
            else {
                alert("Stock Limit Exceeded");
                //Qty = 0;
                row.cells[8].innerHTML = 0;
                row.cells[9].innerHTML = 0;
                row.cells[10].innerHTML = 0;
                //  row.cells[5].innerHTML = DiscountPrize;
                var html = "<td><input value='" + DiscountPre + "' style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/>" + DiscountPrize + "</td>";
                row.cells[6].innerHTML = html;
                $("#txtDiscountAmt").val(DisTotalAmount);
                TotalCalculation();
                //  TotalDiscountCalculation();
                $("#txtDrugSearch").focus();
                row.cells[6].getElementsByTagName("input")[0].focus();
            }
        }
    }

}
function TotalCalculation() {
    var AmountCells = document.getElementsByClassName("AmountCell"); //returns a list with all the elements that have class 'priceCell'
    var Amount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < AmountCells.length; i++) {
        if (AmountCells[i].innerHTML != "") {
            var thisPrice = parseFloat(AmountCells[i].innerHTML); //get inner text of this cell in number format
            Amount = Amount + thisPrice;
        }
    };
    Amount = Amount.toFixed(2);
    $("#txtTotalamt").val(Amount);

    var TaxCells = document.getElementsByClassName("TaxCell"); //returns a list with all the elements that have class 'priceCell'
    var Tax = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < TaxCells.length; i++) {
        if (TaxCells[i].innerHTML != "") {
            var thisPrice = parseFloat(TaxCells[i].innerHTML); //get inner text of this cell in number format
            Tax = Tax + thisPrice;
        }
    };
    Tax = Tax.toFixed(2);
    $("#txtTotalVatmat").val(Tax);

    var TotalAmountCells = document.getElementsByClassName("TotalAmountCell"); //returns a list with all the elements that have class 'priceCell'
    var TotalAmount = 0;
    //loop over the cells array and add to total price
    for (var i = 0; i < TotalAmountCells.length; i++) {
        if (TotalAmountCells[i].innerHTML != "") {
            var thisPrice = parseFloat(TotalAmountCells[i].innerHTML); //get inner text of this cell in number format
            TotalAmount = TotalAmount + thisPrice;
        }
    };
    TotalAmount = TotalAmount.toFixed(2);
    TotalAmount = parseFloat(TotalAmount);
    var Roundoff = parseFloat(TotalAmount - Math.round(TotalAmount)).toFixed(2);
    if ($("#chkroundoff").is(':checked')) {
        var PayMode = $("#ddlPaymentMode option:selected").text();
        if (PayMode === "Self Payment")
            TotalAmount = Math.round(TotalAmount);
    }
    $("#txtRoundoff").val(Roundoff);
    $("#txtNetTotal").val(TotalAmount);
    $("#txtGrandTotal").val(TotalAmount);
    $("#lbltotalAmts").html(TotalAmount);
}
function DeleteOrdersRow(selectedrow) {
    var StoreName = $('#ddlStoreName :selected').text();
    var row = selectedrow.parentNode.parentNode;
    var DiscountAmt = 0;
    if ($("#txtDiscountAmt").val().length > 0)
        DiscountAmt = parseFloat($("#txtDiscountAmt").val());
    var Qty = parseInt(row.cells[7].getElementsByTagName("input")[0].value);
    var DiscountPre = parseFloat(row.cells[6].getElementsByTagName("input")[0].value);
    var CurrentQty = parseInt(row.cells[13].innerHTML);
    var Gst = parseFloat(row.cells[11].innerHTML);
    var chkIntent = document.getElementById("chkIntent").checked;
    var gstTypes = $('#lblGst').html();
    if (gstTypes == "Registered") {
        var sno = row.cells[0].innerHTML;
        var Itemname = row.cells[1].innerHTML;
        var Batchno = row.cells[3].innerHTML;
        var ExpiryDate = row.cells[4].innerHTML;
        var DrugCode = parseInt(row.cells[1].innerHTML);
        var BillCost = parseFloat(row.cells[5].innerHTML);
        var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
        $.ajax({
            url: "/Pharma/Dispense/DeletDrugCalculation",
            type: "GET",
            data: {
                Qty: Qty,
                DrugCode: DrugCode,
                StoreName: StoreName,
                Batch: Batchno,
                DisPre: DiscountPre,
                GST: Gst,
                DisTotal: DiscountAmt,
                Intent: chkIntent,
                Cost: BillCost
            },
            dataType: "json",

            success: function (response) {
                if (response.length > 0) {
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        var NewBilling = response[PCHeader].NewBilling;
                        var Tax = response[PCHeader].Tax;
                        var TotalAmt = response[PCHeader].TotalAmt;
                        var DiscountPrize = response[PCHeader].DiscountPrize;
                        var DisTotalAmount = response[PCHeader].DisTotalAmount;
                        //row.cells[8].innerHTML = NewBilling;
                        //row.cells[9].innerHTML = Tax;
                        //row.cells[10].innerHTML = TotalAmt;
                        //var html = "<td><input value='" + DiscountPre + "' style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/>" + DiscountPrize + "</td>";
                        //row.cells[6].innerHTML = html;
                        $("#txtDiscountAmt").val(DisTotalAmount);
                        TotalCalculation();
                        //  TotalDiscountCalculation();
                        $("#txtDrugSearch").focus();
                    }
                }
            }
        });
    }
    var myrow = selectedrow.parentNode.parentNode;
    var rowIndex = myrow.rowIndex;
    document.getElementById("tblDrugSales").deleteRow(myrow.rowIndex);
    var table = document.getElementById("tblDrugSales");
    var rowCount = table.rows.length;
    var i = myrow.rowIndex;
    regroup(i, rowCount, "tblDrugSales");
    $("#txtRateValue").val('');
    $("#txtDiscountAmt").val('');
    $("#txtCurrentDue").val('');
    $("#txtCashAmt").val('');
    $("#txtBankAmt").val();
    $("#txtBankRefNum").val('');
    $("#txtChequeAmt").val('');
    $("#txtChequeNumber").val('');
    TotalCalculation();
    TotalDiscountCalculation();
}
function regroup(i, rc, ti) {
    for (j = (i + 1); j < rc; j++) {
        if (j > 0) {
            document.getElementById(ti).rows[j].cells[0].innerHTML = j;
        }
    }
}
function percentage(percent, total) {
    return ((percent / 100) * total).toFixed(2)
}
function TotalDiscountCalculation() {
    var CurrentDue = $("#txtCurrentDue").val();
    if (CurrentDue == "" || CurrentDue == '' || CurrentDue == null)
        CurrentDue = 0;
    else
        CurrentDue = parseFloat(CurrentDue);
    var CalculationType = $("#ddlDiscountType").val();
    var Amount = $("#txtTotalamt").val();
    var PrecentageValue = $("#txtRateValue").val();
    var Tax = parseFloat($("#txtTotalVatmat").val());
    if (CalculationType === "PER") {
        if (Amount.length > 0 && PrecentageValue.length > 0) {
            if (isNumeric(Amount) && isNumeric(PrecentageValue)) {
                if (parseFloat(PrecentageValue) <= 100) {
                    var PrecResult = percentage(PrecentageValue, Amount);
                    $("#txtDiscountAmt").val(PrecResult);
                    //var NetAmount = (Amount - PrecResult) + CurrentDue + Tax;
                    var NetAmount = (Amount - PrecResult) + Tax;
                    NetAmount = Math.round(NetAmount);
                    //var Roundoff = (Amount - PrecResult) + CurrentDue + Tax;
                    var Roundoff = (Amount - PrecResult) + Tax;
                    Roundoff = NetAmount - Roundoff;
                    $("#txtRoundoff").val(Roundoff.toFixed(2));
                    $("#txtNetTotal").val(NetAmount.toFixed(2));
                    $("#lbltotalAmts").html(NetAmount.toFixed(2));
                }
                else {
                    $("#txtDiscountAmt").val('');
                    $("#txtRateValue").val('');
                    TotalCalculation();
                    TotalDiscountCalculation();
                    alert('Discount % shall not be more than 100% Or the total value of the Service');
                }
            }
        }
        else {
            var SubTot = $("#txtTotalamt").val();
            var DueTot = $("#txtCurrentDue").val();
            if (SubTot.length > 0 && DueTot.length > 0) {
                //var NetTotal = parseFloat(SubTot) + parseFloat(DueTot) + Tax;
                var NetTotal = parseFloat(SubTot) + Tax;
                NetTotal = Math.round(NetTotal);
                //var Roundoff = parseFloat(SubTot) + parseFloat(DueTot) + Tax;
                var Roundoff = parseFloat(SubTot) + Tax;
                Roundoff = NetTotal - Roundoff;
                $("#txtRoundoff").val(Roundoff.toFixed(2));
                $("#txtDiscountAmt").val(0);
                $("#txtNetTotal").val(NetTotal.toFixed(2));
                $("#lbltotalAmts").html(NetTotal.toFixed(2));

            }
            else {
                if (SubTot == "" || SubTot == null || SubTot == '')
                    SubTot = 0;
                if (DueTot == "" || DueTot == null || DueTot == '')
                    DueTot = 0;
                //var NetTotal = parseFloat(SubTot) + parseFloat(DueTot) + Tax;
                var NetTotal = parseFloat(SubTot) + Tax;
                NetTotal = Math.round(NetTotal);
                //var Roundoff = parseFloat(SubTot) + parseFloat(DueTot) + Tax;
                var Roundoff = parseFloat(SubTot) + Tax;
                Roundoff = NetTotal - Roundoff;
                $("#txtRoundoff").val(Roundoff.toFixed(2));
                $("#txtDiscountAmt").val(0);
                $("#txtNetTotal").val(NetTotal.toFixed(2));
                $("#lbltotalAmts").html(NetTotal.toFixed(2));
            }
        }
    }
    else {
        if (Amount.length > 0 && PrecentageValue.length > 0) {
            if (isNumeric(Amount) && isNumeric(PrecentageValue)) {
                if (parseFloat(PrecentageValue) <= parseFloat(Amount)) {
                    //var PrecResult = (Amount - PrecentageValue) + CurrentDue + Tax;
                    var PrecResult = (Amount - PrecentageValue) + Tax;
                    PrecResult = Math.round(PrecResult);
                    //var Roundoff = (Amount - PrecResult) + CurrentDue + Tax;
                    var Roundoff = (Amount - PrecResult) + Tax;
                    Roundoff = PrecResult - Roundoff;
                    $("#txtRoundoff").val(Roundoff.toFixed(2));
                    $("#txtDiscountAmt").val(PrecentageValue);
                    $("#txtNetTotal").val(PrecResult.toFixed(2));
                    $("#lbltotalAmts").html(PrecResult.toFixed(2));
                }
                else {
                    $("#txtDiscountAmt").val('');
                    $("#txtRateValue").val('');
                    TotalCalculation();
                    TotalDiscountCalculation();
                    alert('Discount % shall not be more than 100% Or the total value of the Service');
                }
            }
        }
        else {
            var SubTot = $("#txtTotalamt").val();
            var DueTot = $("#txtCurrentDue").val();
            if (SubTot.length > 0 && DueTot.length > 0) {
                //var NetTotal = parseFloat(SubTot) + parseFloat(DueTot) + Tax;
                var NetTotal = parseFloat(SubTot) + Tax;
                NetTotal = Math.round(NetTotal);
                //var Roundoff = parseFloat(SubTot) + parseFloat(DueTot) + Tax;
                var Roundoff = parseFloat(SubTot) + Tax;
                Roundoff = NetTotal - Roundoff;
                $("#txtRoundoff").val(Roundoff.toFixed(2));
                $("#txtDiscountAmt").val(0);
                $("#txtNetTotal").val(NetTotal.toFixed(2));
                $("#lbltotalAmts").html(NetTotal.toFixed(2));
            }
            else {
                if (SubTot == "" || SubTot == null || SubTot == '')
                    SubTot = 0;
                if (DueTot == "" || DueTot == null || DueTot == '')
                    DueTot = 0;
                //var NetTotal = parseFloat(SubTot) + parseFloat(DueTot) + Tax;
                var NetTotal = parseFloat(SubTot) + Tax;
                NetTotal = Math.round(NetTotal);
                //var Roundoff = parseFloat(SubTot) + parseFloat(DueTot) + Tax;
                var Roundoff = parseFloat(SubTot) + Tax;
                Roundoff = NetTotal - Roundoff;
                $("#txtRoundoff").val(Roundoff.toFixed(2));
                $("#txtDiscountAmt").val(0);
                $("#txtNetTotal").val(NetTotal.toFixed(2));
                $("#lbltotalAmts").html(NetTotal.toFixed(2));
            }
        }
    }
}
function TotalCalculationChange(ControlValue) {
    var Currentpendingamount = 0;
    var RECIEVEDAMT = 0;
    var OP_Current_Refund = 0;
    var OP_Old_Refund = parseFloat($("#lblRefundAmount").text());
    var OP_Old_Due = parseFloat($("#lblCurrentAmount").text());

    var PENDINGTOPAY = 0;
    var Currentpendingamount = 0;


    var OP_Current_Refund = 0;

    var CashReceivedAmt = 0;
    var DebitCardAmt = 0;
    var CreditCardAmt = 0;
    var ThroughBankAmt = 0;
    var ChequeAmt = 0;

    if ($("#txtCashAmt").val().length > 0)
        CashReceivedAmt = $("#txtCashAmt").val();
    if ($("#txtDebitCardAmt").val().length > 0)
        DebitCardAmt = $("#txtDebitCardAmt").val();
    if ($("#txtCreditCardAmt").val().length > 0)
        CreditCardAmt = $("#txtCreditCardAmt").val();
    if ($("#txtBankAmt").val().length > 0)
        ThroughBankAmt = $("#txtBankAmt").val();
    if ($("#txtChequeAmt").val().length > 0)
        ChequeAmt = $("#txtChequeAmt").val();

    var Ord_nettotal = $("#txtNetTotal").val();
    var RECIEVEDAMT = parseFloat(CashReceivedAmt) + parseFloat(DebitCardAmt) + parseFloat(ThroughBankAmt) + parseFloat(ChequeAmt) + parseFloat(CreditCardAmt);
    if (RECIEVEDAMT > Ord_nettotal) {
        //OP_Current_Refund = RECIEVEDAMT - Ord_nettotal;
        ////OP_Current_Refund = OP_Current_Refund.toFixed(2);
        //OP_Current_Refund = parseFloat(OP_Current_Refund);
        //if (OP_Old_Refund != 0) {
        //    OP_Old_Refund = OP_Old_Refund + OP_Current_Refund;
        //}
        //else
        //    OP_Old_Refund = OP_Current_Refund;
        //OP_Old_Refund = OP_Old_Refund.toFixed(2);
        //$("#txtCurrentRefund").val(OP_Old_Refund);
        //$("#txtCurrentDue").val(0.00);
        //$("#lblCurrentAmount").text(0);
        //OP_Current_Refund = ''+OP_Current_Refund;
        //$("#lblRefundAmount").text(OP_Old_Refund);
        var id = $(ControlValue).attr("id");
        document.getElementById(id).value = 0.00;
        alert('Recieved Amount  shall not be more than Net Total Payable');
    }
    else {
        Currentpendingamount = Ord_nettotal - RECIEVEDAMT;
        //Currentpendingamount = Currentpendingamount.toFixed(2);
        Currentpendingamount = parseFloat(Currentpendingamount).toFixed(2);
        //if (OP_Old_Due != 0)
        //    OP_Old_Due = OP_Old_Due + Currentpendingamount;
        //else
        //    OP_Old_Due = Currentpendingamount;
        //OP_Old_Due = OP_Old_Due.toFixed(2);
        $("#txtCurrentDue").val(Currentpendingamount);
        //  $("#txtCurrentRefund").val(0.00);
        $("#lblRefundAmount").text(0);
        OP_Old_Due = '' + OP_Old_Due;
        // $("#lblCurrentAmount").text(OP_Old_Due);
    }
}
function isNumberAndDecimal(el, evt) {
    var charCode = (evt.which) ? evt.which : event.keyCode
    var number = el.value.split('.');
    if (charCode != 46 && charCode > 32 && (charCode < 48 || charCode > 57) || (charCode == 32))

        return false;

    if (number.length > 1 && charCode == 46) {
        return false;
    }

    return true;
}
// Patinet Search
function SearchPatient() {
    $("#txtSearchPatID").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/Pharma/Dispense/GetPatientIDByFreeSearch",
                type: "GET",
                data: {
                    FreeSearch: request.term
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el
                        };
                    }));
                }
            });
        },
        focus: function (event, ui) {
            event.preventDefault();
            $("#txtSearchPatID").val(ui.item.label);
        },
        select: function (event, ui) {
            // $("#txtDrugSearch").prop('disabled', true);
            $("#txtSearchPatID").val(ui.item.label);
            GetPatDeatilsByPatID();
            var PatinetID = $("#txtSearchPatID").val();
            GetTreatmentHeaderByPatientID(PatinetID);
            $("#txtDrugSearch").focus();
            return false;
        },
        minLength: 0
    });
}
function GetPatDeatilsByPatID(ClinicID, Pattype, IPOPtype, HISCompanyName) {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    var PatinetID = $("#txtSearchPatID").val();

    $.ajax({
        url: "/Pharma/Dispense/GetPatDeatilsByPatID",
        type: "GET",
        data: {
            PatientID: PatinetID,
            Pattype: Pattype,
            ClinicID: ClinicID,
            IPOPtype: IPOPtype,
            HISCompanyName: HISCompanyName
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                if (response.length <= 1) {
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        var Lis_PatFirstName = response[PCHeader].Lis_PatFirstName;
                        var Lis_Sex = response[PCHeader].Lis_Sex;
                        var Lis_AgeDays = response[PCHeader].Lis_AgeDays;
                        var Lis_AgeMonth = response[PCHeader].Lis_AgeMonth;
                        var Lis_AgeYear = response[PCHeader].Lis_AgeYear;
                        var HIS_RELATION = response[PCHeader].HIS_RELATION;
                        var HIS_RELATIONNAME = response[PCHeader].HIS_RELATIONNAME;
                        var HIS_PHONE = response[PCHeader].HIS_PHONE;
                        var LisAddress = response[PCHeader].LisAddress;
                        var LIS_RefDRNAME = response[PCHeader].LIS_RefDRNAME;
                        var LIS_Pattype = response[PCHeader].LIS_Pattype;
                        var PH_CSH_CompanyId = response[PCHeader].PH_CSH_CompanyId;
                        var HIS_CompanyName = response[PCHeader].HIS_CompanyName;
                        var HIS_StaffID = response[PCHeader].HIS_StaffID;
                        var HIS_StaffDepartment = response[PCHeader].HIS_StaffDepartment;
                        var HIS_IsPatientResponsible = response[PCHeader].HIS_IsPatientResponsible;
                        var Lis_Salutation = response[PCHeader].Lis_Salutation;
                        var MobileNo = 0;
                        var HIS_InsuranceCompanyID = response[PCHeader].HIS_InsuranceCompanyID;
                        var InsuranceName = response[PCHeader].InsuranceName;
                        var UserClinicID = response[0].ClinicID;
                        if (LIS_RefDRNAME === "")
                            LIS_RefDRNAME = "-";
                        if (HIS_PHONE === "") {
                            HIS_PHONE = "-";
                        }
                        else {
                            HIS_PHONE = HIS_PHONE;
                        }

                        if (HIS_RELATION == null) {
                            HIS_RELATION = "";
                        }
                        if (HIS_RELATIONNAME == null) {
                            HIS_RELATIONNAME = "";
                        }
                        if (HIS_RELATIONNAME === "" && HIS_RELATION !== "") {
                            HIS_RELATIONNAME = "-";
                        }

                        if (Lis_Salutation == "" || Lis_Salutation == null) {
                            Lis_Salutation = "";
                        }
                        if (HIS_CompanyName == null)
                            HIS_CompanyName = "";

                        if (PH_CSH_CompanyId == null)
                            PH_CSH_CompanyId = 0;

                        if (HIS_InsuranceCompanyID == null)
                            HIS_InsuranceCompanyID = 0;

                        if (InsuranceName == null)
                            InsuranceName = "";

                        var LIS_Pattype_text = "";
                        $("#ddlPaymentMode").empty();
                        $("#divPatientDetail").prop('hidden', false);
                        $("#borderPaymentScreen").prop('hidden', false);
                        $("#tblDispCashPayment").prop('hidden', false);

                        if (ClinicID === UserClinicID) {
                            if (LIS_Pattype == "0") {
                                LIS_Pattype_text = "OP";
                                $("#ddlPaymentMode").empty();
                                if (HIS_CompanyName != "") {
                                    $("#ddlPaymentMode").append($("<option></option>").val('Company Payment').html('Company Payment'));
                                    $("#ddlPaymentMode").append($("<option></option>").val('Self Payment').html('Self Payment'));
                                }
                                else {
                                    $("#ddlPaymentMode").append($("<option></option>").val('Self Payment').html('Self Payment'));

                                }
                                OnPaymentModeChange();
                            }
                            else if (LIS_Pattype == undefined || LIS_Pattype == "") {
                                LIS_Pattype_text = "OTC";
                                $("#ddlPaymentMode").append($("<option selected ></option>").val('Self Payment').html('Self Payment'));
                                OnPaymentModeChange();
                            }
                            else if (LIS_Pattype == "1") {
                                LIS_Pattype_text = "IP";
                                $("#ddlPaymentMode").empty();
                                if (HIS_CompanyName != "") {
                                    $("#ddlPaymentMode").append($("<option></option>").val('Company Payment').html('Company Payment'));
                                    $("#ddlPaymentMode").append($("<option></option>").val('Self Payment').html('Self Payment'));
                                }
                                else if (HIS_InsuranceCompanyID > 0) {
                                    $("#ddlPaymentMode").append($("<option></option>").val('Insurance Payment').html('Insurance Payment'));
                                    $("#ddlPaymentMode").append($("<option></option>").val('Self Payment').html('Self Payment'));
                                }
                                else {
                                    $("#ddlPaymentMode").append($("<option></option>").val('IP Payment').html('IP Payment'));
                                    $("#ddlPaymentMode").append($("<option></option>").val('Self Payment').html('Self Payment'));
                                }
                                OnPaymentModeChange();
                            }
                        }
                        else {
                            LIS_Pattype_text = "OTC";
                            $("#ddlPaymentMode").empty();
                            $("#ddlPaymentMode").append($("<option selected ></option>").val('Self Payment').html('Self Payment'));
                            OnPaymentModeChange();
                        }


                        $("#divPatientDetail").prop("hidden", false);
                        $("#txtPatName").val(Lis_PatFirstName);
                        $("#txthidPatientName").val(Lis_PatFirstName);
                        $("#txtSex").val(Lis_Sex);
                        $("#txtYear").val(Lis_AgeYear);
                        $("#txtMonth").val(Lis_AgeMonth);
                        $("#txtDay").val(Lis_AgeDays);
                        $("#txtReleation").val(HIS_RELATION + ' ' + HIS_RELATIONNAME);
                        $("#txtPhoneNumber").val(HIS_PHONE);
                        $("#txtRefDoctor").val(LIS_RefDRNAME);
                        var relation = $("#hidReleation").text().trim();
                        var patientName = "";
                        if (Lis_Salutation != "") {
                            patientName = Lis_Salutation + " . " + Lis_PatFirstName;
                        }
                        else {
                            patientName = Lis_PatFirstName;
                        }

                        if (relation != "") {
                            $("#lblPatinetName").text(patientName + " / " + relation);
                        }
                        else {
                            $("#lblPatinetName").text(patientName);
                        }
                        var GenderImageUrl = '';
                        if (Lis_Sex == 'Male')
                            GenderImageUrl = "/images/MALE.png";
                        else if (Lis_Sex == 'Female')
                            GenderImageUrl = "/images/FEMALE.png";
                        else if (Lis_Sex != 'Male' && 'Female')
                            GenderImageUrl = "/images/OTHERS.png";
                        $("#lblGender").html("<img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + Lis_Sex + "' />");
                        $("#lblPatientID").text(PatinetID);
                        $('#lblPatientID').prop("hidden", false);


                        var Age = '';
                        if (Lis_AgeYear == 0 || Lis_AgeYear == null) {
                            Lis_AgeYear = 0;
                            Age += Lis_AgeYear + "Y/";
                        }
                        else
                            Age = Lis_AgeYear + "Y/";

                        if (Lis_AgeMonth == 0 || Lis_AgeMonth == null) {
                            Lis_AgeMonth = 0;
                            Age += Lis_AgeMonth + "M/";
                        }
                        else
                            Age += Lis_AgeMonth + "M/";
                        if (Lis_AgeDays == 0 || Lis_AgeDays == null) {
                            Lis_AgeDays = 0;
                            Age += Lis_AgeDays + "D";
                        }
                        else
                            Age += Lis_AgeDays + "D";


                        $("#lblAge").text(Age);
                        $("#lblMobileNo").text(HIS_PHONE);
                        $("#hidReleation").text(HIS_RELATIONNAME);
                        $("#lblDoctor").text(LIS_RefDRNAME);
                        $("#lblPatType").text(LIS_Pattype_text);
                        $("#lblPatInsurance").prop('hidden', true);
                        $("#lblPatCompany").prop('hidden', true);

                        if (HIS_CompanyName != "") {
                            $("#lblPatCompanyId").text(PH_CSH_CompanyId);
                            $("#lblPatCompany").text(HIS_CompanyName);
                            $("#lblStaffCode").text(HIS_StaffID);
                            $("#lblStaffDept").text(HIS_StaffDepartment);
                            $("#lblIsResponse").text(HIS_IsPatientResponsible);
                            $("#lblPatCompany").prop('hidden', false);
                        }
                        else if (HIS_InsuranceCompanyID > 0) {
                            $("#lblPatInsuranceId").text(HIS_InsuranceCompanyID);
                            $("#lblPatInsurance").text(InsuranceName);
                            $("#lblPatInsurance").prop('hidden', false);
                        }

                        $("#hidSex").val(Lis_Sex);
                        $("#hidAge").val(Lis_AgeYear);

                    }
                }
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
var loading = false;
function BillSave() {
    if (loading) {
        return false;
    }
    loading = true;
    if (validate()) {
        if ($("#chkSalesRetun").is(':checked')) {
            if ($("#txtCashAmt").val().length > 0) {
                ConfirmedReturnBillSave();
            }
            else {
                alert("Please Enter Bill No");
            }
        }
        else {
            ConfirmedBillSave();
        }
    }
    loading = false;
    return false;
}
function ConfirmedBillSave() {
    try {
        var DrugInfo = new Array();
        var tblDrugSales = document.getElementById("tblDrugSales");
        var rowtblDrugSales = tblDrugSales.rows.length;
        var ErrorMsg = "";
        DrugInfo.length = 0;
        for (M = 1; M < rowtblDrugSales; M++) {
            var rowDrug = tblDrugSales.rows[M];
            var ObjectDetails = new Object();
            ObjectDetails.PH_CUR_DRUGBRANDNAME = rowDrug.cells[18].innerHTML;
            ObjectDetails.PH_CUR_STOCK_EXPIRYDT = rowDrug.cells[4].innerHTML;
            ObjectDetails.PH_CUR_STOCK_BILLINGPRICE = parseFloat(rowDrug.cells[5].innerHTML);
            ObjectDetails.PH_CUR_STOCK_BATCHNO = rowDrug.cells[3].innerHTML;
            var Qty = rowDrug.cells[7].getElementsByTagName("input")[0].value;
            if (Qty !== "") {
                Qty = parseInt(rowDrug.cells[7].getElementsByTagName("input")[0].value);
                if (Qty > 0)
                    ObjectDetails.Qty = parseInt(rowDrug.cells[7].getElementsByTagName("input")[0].value);
                else
                    ErrorMsg += "\n - Please Enter Qty for:" + ObjectDetails.PH_CUR_DRUGBRANDNAME + "";
            }
            else {
                ErrorMsg += "\n - Please Enter Qty for:" + ObjectDetails.PH_CUR_DRUGBRANDNAME + "";
            }
            ObjectDetails.PH_CUR_STOCK = parseInt(rowDrug.cells[13].innerHTML);
            ObjectDetails.PH_CUR_DRUGCODE = parseInt(rowDrug.cells[1].innerHTML);
            ObjectDetails.PH_ITEM_DRUG_VAT = parseFloat(rowDrug.cells[11].innerHTML);
            ObjectDetails.PH_CUR_STOCK_PURCHCOST = parseFloat(rowDrug.cells[14].innerHTML);
            ObjectDetails.Amount = parseFloat(rowDrug.cells[8].innerHTML);
            ObjectDetails.Tax = parseFloat(rowDrug.cells[9].innerHTML);
            ObjectDetails.TotalAmount = parseFloat(rowDrug.cells[10].innerHTML);
            ObjectDetails.ExpiryDt = rowDrug.cells[15].innerHTML;
            var DiscountPre = rowDrug.cells[6].getElementsByTagName("input")[0].value;
            if (DiscountPre !== "" && DiscountPre !== "0")
                ObjectDetails.DiscountPre = parseFloat(rowDrug.cells[6].getElementsByTagName("input")[0].value);
            DrugInfo.push(ObjectDetails);
        }


        var Amount = $("#txtTotalamt").val();
        if (Amount == "" || Amount == null || Amount == '')
            Amount = 0;
        else
            Amount = parseFloat(Amount);

        var Tax = $("#txtTotalVatmat").val();
        if (Tax == "" || Tax == null || Tax == '')
            Tax = 0;
        else
            Tax = parseFloat(Tax);

        var TotalAmount = $("#txtGrandTotal").val();
        if (TotalAmount == "" || TotalAmount == null || TotalAmount == '')
            TotalAmount = 0;
        else
            TotalAmount = parseFloat(TotalAmount);

        var DiscountType = $("#ddlDiscountType").val();

        var DiscountRate = $("#txtDiscountAmt").val();
        if (DiscountRate == "" || DiscountRate == null || DiscountRate == '')
            TotalAmount = 0;
        else
            DiscountRate = parseFloat(DiscountRate);

        var DueCollected = $("#txtCurrentDue").val();
        if (DueCollected == "" || DueCollected == null || DueCollected == '')
            DueCollected = 0;
        else
            DueCollected = parseFloat(DueCollected);

        var NetCollected = $("#txtNetTotal").val();
        if (NetCollected == "" || NetCollected == null || NetCollected == '')
            NetCollected = 0;
        else
            NetCollected = parseFloat(NetCollected);

        var Roundoff = $("#txtRoundoff").val();
        if (Roundoff == "" || Roundoff == null || Roundoff == '')
            Roundoff = 0;
        else
            Roundoff = parseFloat(Roundoff);

        var Consession = $("#txtDiscountAmt").val();
        if (Consession == "" || Consession == null || Consession == '')
            Consession = 0;
        else
            Consession = parseFloat(Consession);
        var MobileNo = $("#txtPhoneNumber").val();
        if (MobileNo !== "") {
            if (isNumeric(MobileNo)) {
                MobileNo = parseFloat($("#txtPhoneNumber").val());
            }
            else {
                MobileNo = 0;
            }
        }
        else
            MobileNo = 0;
        var CashReceivedAmt = 0;
        var DebitCardAmt = 0;
        var CreditCardAmt = 0;
        var ThroughBankAmt = 0;
        var ChequeAmt = 0;

        if ($("#txtCashAmt").val().length > 0)
            CashReceivedAmt = parseFloat($("#txtCashAmt").val());
        if ($("#txtDebitCardAmt").val().length > 0)
            DebitCardAmt = parseFloat($("#txtDebitCardAmt").val());
        if ($("#txtCreditCardAmt").val().length > 0)
            CreditCardAmt = parseFloat($("#txtCreditCardAmt").val());
        if ($("#txtBankAmt").val().length > 0)
            ThroughBankAmt = parseFloat($("#txtBankAmt").val());
        if ($("#txtChequeAmt").val().length > 0)
            ChequeAmt = parseFloat($("#txtChequeAmt").val());

        var CreditCardNumber = $("#txtCreditCardNum").val();
        var DebitCardNumber = $("#txtDebitCardNumber").val();
        var ChequeNo = $("#txtChequeNumber").val();
        var BankRefNo = $("#txtBankRefNum").val();
        var HoldBillId = $("#hidHoldBillId").val();
        if (HoldBillId != null && HoldBillId != "") {
            HoldBillId = parseInt(HoldBillId);
        }
        else {
            HoldBillId = 0;
        }
        var IsPatientResponse = $("#lblIsResponse").text();
        var boolIsResponse = false;
        if (IsPatientResponse == "true") {
            boolIsResponse = true;
        }
        var patType = $('#txtPatType').val();
        var chkIntent = document.getElementById("chkIntent").checked;
        var group = "";


        if (patType === "" && chkIntent == false) {
            var patTypes = "OTC";
        }
        else if (patType === "" && chkIntent == true) {
            var patTypes = "Intent";
            var lblIntentGroup = $('#lblintentGroupSearch').text();
            $("#lblPatinetName").text(lblIntentGroup);
            $("#txthidPatientName").val(lblIntentGroup);
            $("#lblPatType").text(patTypes);
            group = "Intent";

        }
        else {
            patTypes = $("#lblPatType").text();
        }

        var ReleationName = $("#hidReleation").text();
        var PaymentMode = $("#ddlPaymentMode option:selected").text();
        var PH_CSH_CompanyId = $("#lblPatCompanyId").text();
        var PH_CSH_Company = $("#lblPatCompany").text();
        var IsCompanyBill = false;
        var IsInsuranceBill = false;
        var InsuranceId = $("#lblPatInsuranceId").text();
        var InsuranceName = $("#lblPatInsurance").text();
        var Isroundoff = document.getElementById('chkroundoff').checked;

        if (PH_CSH_Company != "" && PaymentMode == "Company Payment") {
            PH_CSH_CompanyId = parseInt(PH_CSH_CompanyId);
            IsCompanyBill = true;
            InsuranceId = 0;
            InsuranceName = "";
        }
        else if (InsuranceId != "" && InsuranceId != "0" && PaymentMode == "Insurance Payment") {
            IsInsuranceBill = true;
            InsuranceId = parseFloat(InsuranceId);
            PH_CSH_CompanyId = 0;
            PH_CSH_Company = "";
        }
        else {
            InsuranceId = 0;
            InsuranceName = "";
            PH_CSH_CompanyId = 0;
            PH_CSH_Company = "";
        }

        var month = "0";
        var day = "0";
        if (ErrorMsg === "") {
            var sendJsonData = {
                PatinetID: $("#lblPatientID").text(),
                Lis_PatFirstName: $("#txthidPatientName").val(),
                Lis_Sex: $("#hidSex").val(),
                Lis_AgeDays: day,
                Lis_AgeMonth: month,
                Lis_AgeYear: $("#txtYear").val(),
                HIS_RELATION: ReleationName,
                HIS_PHONE: $("#txtPhoneNumber").val(),
                LisAddress: '',
                LIS_RefDRNAME: $("#txtRefDoctor").val(),
                DrugInfos: DrugInfo,
                Amount: Amount,
                Tax: Tax,
                TotalAmount: TotalAmount,
                Roundoff: Roundoff,
                Consession: Consession,
                DiscountType: DiscountType,
                DiscountRate: DiscountRate,
                PendingtoPay: DueCollected,
                NetTotlaAmount: NetCollected,
                CashReceivedAmt: CashReceivedAmt,
                CreditCardAmt: CreditCardAmt,
                DebitCardAmt: DebitCardAmt,
                ThroughBankAmt: ThroughBankAmt,
                ChequeAmt: ChequeAmt,
                CreditCardNumber: CreditCardNumber,
                DebitCardNumber: DebitCardNumber,
                ChequeNo: ChequeNo,
                BankRefNo: BankRefNo,
                StoreName: $('#ddlStoreName :selected').text(),
                Mobile: MobileNo,
                HoldBillId: HoldBillId,
                PaymentMode: $("#ddlPaymentMode option:selected").text(),
                IsCompanyBill: IsCompanyBill,
                PH_CSH_CompanyId: PH_CSH_CompanyId,
                PH_CSH_Company: PH_CSH_Company,
                PH_CSH_StaffCode: $("#lblStaffCode").text(),
                PH_CSH_Department: $("#lblStaffDept").text(),
                PH_CSH_IsResponse: boolIsResponse,
                PatType: patTypes,
                Lis_Pattype: $("#lblPatType").text(),
                IsInsuranceBill: IsInsuranceBill,
                InsuranceId: InsuranceId,
                InsuranceName: InsuranceName,
                Isroundoff: Isroundoff
            };
            $.ajax({
                url: "/Pharma/Dispense/BillSave",
                type: 'post',
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify(sendJsonData),
                dataType: "json",
                beforeSend: function () { $("#loading").css("display", "block"); },
                success: function (data) {
                    if (data.ErrorList.length <= 0) {
                        if (data.PrintDeatils.length > 0) {
                            loading = false;
                            ClearAll();
                            BillPrint(data);
                        }
                    }
                    else {
                        var tblResultEntry = document.getElementById("tblDrugSales");
                        var rowtblResultEntry = tblResultEntry.rows.length;
                        var html = "";
                        html += "Insufficient stock for:";
                        html += "<br/>";
                        for (M = 1; M < rowtblResultEntry; M++) {
                            var rowResult = tblResultEntry.rows[M];
                            var DrugID = parseFloat(rowResult.cells[1].innerHTML);
                            var Batch = rowResult.cells[3].innerHTML;
                            var DrugIDExits = data.ErrorList.findIndex(user => user.PH_CUR_DRUGCODE === DrugID);
                            if (DrugIDExits !== -1) {
                                var BatchExits = data.ErrorList.findIndex(user => user.PH_CUR_STOCK_BATCHNO === Batch);
                                if (BatchExits !== -1) {
                                    var item = data.ErrorList.find(item => item.PH_CUR_STOCK_BATCHNO === Batch);
                                    var ControlText = "<td><input value=''style='height:28px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/> " + item.PH_CUR_STOCK + "</td>";
                                    rowResult.cells[6].innerHTML = ControlText;
                                    var RowText = "<td class='middle'>" + item.PH_CUR_DRUGBRANDNAME + "</td>";
                                    rowResult.cells[2].innerHTML = RowText;
                                    rowResult.cells[2].style.backgroundColor = "yellow";
                                    rowResult.cells[12].innerHTML = item.PH_CUR_STOCK;
                                    html += "-" + item.PH_CUR_DRUGBRANDNAME + "";
                                }
                            }
                        }
                        $("#txtCashAmt").val('');
                        $("#txtBankAmt").val();
                        $("#txtChequeAmt").val('');
                        $("#txtCreditCardAmt").val('');
                        $("#txtDebitCardAmt").val('');
                        $("#divErrorList").html(html);
                        $('#modal-ErrorList').modal({
                            backdrop: 'static',
                            keyboard: false
                        });
                    }
                },
                complete: function () { $("#loading").css("display", "none"); },
                error: function () {
                    loading = false;
                }
            });
        }
        else {
            loading = false;
            alert(ErrorMsg);
        }

        $("#modal-DueConfirm").modal('hide');
    }
    catch (e) { console.log(e); }
}
function HideErrorList() {
    $("#modal-ErrorList").modal('hide');
}
function BillPrint(response) {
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

                var gstTypes = $('#lblGst').html();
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

                if (gstTypes == "Registered") {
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

            if (gstTypes == "Registered") {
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
                    if (gstTypes == "Registered") {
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

                        if (gstTypes == "Registered") {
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

                    if (gstTypes == "Registered") {
                        html += "<td align='right' style='width: 63px !important;'>" + PH_CSHDTL_DRUG_ROWTOTALAMT.toFixed(2) + "</td>";
                        html += "<td align='right' style='width: 63px !important;'>" + PH_CSHDTL_DRUG_TAXPERCENT + " %</td>";
                        html += "<td align='right' style='width: 63px !important;'>" + TaxDivied + "</td>";
                        html += "<td align='right' style='width: 63px !important;'>" + TaxDivied + "</td>";
                    }

                    html += "<td align='right' style='width: 63px !important;'>" + PH_CSHDTL_DRUG_NETTAMT.toFixed(2) + "</td>";

                    html += "</tr>";
                }
                html += "<tr><td colspan='12' style='height:8px;'></td></tr>";
                if (gstTypes == "Registered") {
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
                if (gstTypes == "Registered") {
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
            html += "<tr style='font-size:16px !important;'><td colspan='10' style='width: 80%;' ></td><td style='width: 188px !important;'>Net Total:</td><td align='right' style='width: 53px !important;'>" + PH_CSH_NETTAMOUNT + "</td></tr>";
            if (PH_CSH_Company == "" && PatientType != "IP") {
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
                    html += "<tr><td colspan='10'></td><td style='width: 188px !important;'>Due:</td><td align='right' style='width: 53px !important;'>" + PH_CSH_PENDINGTOPAY.toFixed(2) + "</td></tr>";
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
            html += "<tr></tr>";
            html += "<tr></tr>";
            html += "<tr></tr>";
            //html += "<tr><td colspan='9'></td><td colspan='3'>PHARMACIST SIGNATURE</td></tr></table>";
            html += "<tr><td colspan='8'></td><td colspan='4' style='width: 100px; text-align: right;'>PHARMACIST SIGNATURE</td></tr></table>";

            // html += "<tr><td colspan='3'></td><td colspan='3'>PHARMACIST SIGNATURE</td></tr></table>";
            // html += "</table>";

        }
        sessionStorage.setItem("PrintDetails", html);
        openRequestedPopup();
    }
}
async function SalesReturnReprintByDispenseBill(BillNo, BillHtmlPrint) {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    $.ajax({
        url: rootUrl + "/Pharma/SalesReturn/GetReturnBillByDispenseBill",
        type: "GET",
        data: {
            BillNo: BillNo
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.PrintHeader.length > 0)
                RetrunBillPrintInDispense(response, BillHtmlPrint);
            else {
                sessionStorage.setItem("PrintDetails", BillHtmlPrint);
                openRequestedPopup();
            }

        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
    $("#ModelReturnReprint").dialog("close");
}
function RetrunBillPrintInDispense(response, BillHtmlPrint) {
    if (response.PrintHeader.length > 0) {
        var retHtml = BillHtmlPrint;
        retHtml += "<br>";
        retHtml += "<p style='font-size:14px; font-weight:700;'>Sales Return</p>";
        for (PCHeader = 0; PCHeader < response.PrintHeader.length; PCHeader++) {
            var PH_RET_BILLNO = response.PrintHeader[PCHeader].PH_RET_BILLNO;
            var PH_RET_BILLDT = response.PrintHeader[PCHeader].PH_RET_BILLDT;
            var PH_RET_PATNAME = response.PrintHeader[PCHeader].PH_RET_PATNAME;
            var PH_RET_PATSEX = response.PrintHeader[PCHeader].PH_RET_PATSEX;
            var PH_RET_PATTYPE = response.PrintHeader[PCHeader].PH_RET_PATTYPE;
            var PH_RET_TOTAMOUNT = response.PrintHeader[PCHeader].PH_RET_TOTAMOUNT;
            var gsT = $('#lblSalesGst').html();
            var PH_RET_TAXAMOUNT = parseFloat(response.PrintHeader[PCHeader].PH_RET_TAXAMOUNT);
            var TotalTaxDived = parseFloat(PH_RET_TAXAMOUNT).toFixed(2) / 2;
            TotalTaxDived = TotalTaxDived.toFixed(2);
            var PH_RET_CASHRECIVEDAMT = response.PrintHeader[PCHeader].PH_RET_CASHRECIVEDAMT;
            var PH_CSH_BILLNO = response.PrintHeader[PCHeader].PH_CSH_BILLNO;
            var PH_CSH_BILLDT = response.PrintHeader[PCHeader].PH_CSH_BILLDT;
            var RET_STORENAME = response.PrintHeader[PCHeader].RET_STORENAME;
            var CSH_STORENAME = response.PrintHeader[PCHeader].CSH_STORENAME;
            var PH_RET_CONCESSION = response.PrintHeader[PCHeader].PH_RET_CONCESSION;

            //Header
            retHtml += "<table style='font-family:sans-serif;font-size: 12px;font-weight: 500;'>";
            retHtml += "<tr><td style='width:196px !important;'>Return Voucher No</td><td>:</td><td style='width:341px !important;'>" + PH_RET_BILLNO + "</td>";
            retHtml += "<td style='width:196px !important;'>Date</td><td>:</td><td style='width:341px !important;'>" + PH_RET_BILLDT + "</td></tr>";
            //html += "<tr><td>Patient name</td><td>:</td><td style='width:341px !important;'>" + PH_RET_PATNAME + "</td>";
            //html += "<td>Bill No / Bill Date</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_BILLNO + " / " + PH_CSH_BILLDT + "</td></tr>";
            //html += "<tr><td>Sex/Age</td><td>:</td><td style='width:341px !important;'>" + PH_RET_PATSEX + "</td>";
            //html += "<td>Bill type</td><td>:</td><td style='width:341px !important;'>" + PH_RET_PATTYPE + "</td></tr>";
            retHtml += "<tr><td>Return Outlet</td><td>:</td><td style='width:341px !important;'>" + RET_STORENAME + "</td>";
            retHtml += "<td>Sales Outlet</td><td>:</td><td style='width:341px !important;'>" + CSH_STORENAME + "</td></tr>";
            //html += "<tr><td>GST NO</td><td>:</td><td style='width:341px !important;'></td><td>ARN NO</td><td>:</td><td style='width:341px !important;'></td></tr></table>";
            //Deatils
            retHtml += "<table border='1' style='font-family:sans-serif;font-size: 12px;font-weight: 500;border-collapse:collapse;width: 100%;'><tr>";
            retHtml += "<td style='width: 53px !important;'>S.no</td>";
            retHtml += "<td style='width: 109px !important;'>Hsn Code</td>";
            retHtml += "<td style='width: 275px !important;'>Particular</td>";
            retHtml += "<td style='width: 140px !important;'>Batch No</td>";
            retHtml += "<td style='width: 53px !important;'>ExpiryDt</td>";
            retHtml += " <td align='right' style='width: 53px !important;'>Qty</td>";
            if (PH_RET_CONCESSION > 0)
                retHtml += " <td align='right' style='width: 53px !important;'>MRP</td>";
            retHtml += "<td align='right' style='width: 53px !important;'>Rate</td>";
            retHtml += "<td align='right' style='width: 63px !important;'>Amount</td>";
            if (gsT == "Registered") {
                retHtml += "<td colspan='3' align='center' style='width: 130px !important;'>Tax<table border='1' style='border-collapse:collapse;width: 100%;'>";
                retHtml += "<tbody><tr><td align='right'>SGST</td><td align='right'>CGST</td><td align='right'>%</td></tr></tbody></table></td>";
            }

            retHtml += "<td align='right' style='width: 63px !important;'>Total</td></tr>";
            var Sno = 0;
            var retDetail = response.PrintDeatils.filter(x => x.PH_RETDTL_BILLNO == PH_RET_BILLNO);
            for (PCDetails = 0; PCDetails < retDetail.length; PCDetails++) {
                Sno = Sno + 1;
                var PH_ITEM_DRUGNAME_BRAND = retDetail[PCDetails].PH_ITEM_DRUGNAME_BRAND;
                var PH_RETDTL_DRUGBATCHNO = retDetail[PCDetails].PH_RETDTL_DRUGBATCHNO;
                var PH_RETDTL_DRUGEXPIRYDT = retDetail[PCDetails].PH_RETDTL_DRUGEXPIRYDT;
                var PH_RETDTL_DRUG_QTY = retDetail[PCDetails].PH_RETDTL_DRUG_QTY;
                var PH_RETDTL_DRUG_AMTEACH = retDetail[PCDetails].PH_RETDTL_DRUG_AMTEACH;
                var PH_RETDTL_DRUG_ROWTOTALAMT = retDetail[PCDetails].PH_RETDTL_DRUG_ROWTOTALAMT;
                var PHRETDTL_DRUG_TAXVALUE = retDetail[PCDetails].PHRETDTL_DRUG_TAXVALUE;
                var PH_RETDTL_DRUG_NETTAMT = retDetail[PCDetails].PH_RETDTL_DRUG_NETTAMT;
                var DiscountPrecenatge = retDetail[PCDetails].DiscountPrecenatge;

                // var Uom = retDetail[PCDetails].Uom;

                if (gsT == "Registered") {
                    var PH_RETDTL_DRUG_TAXPERCENT = retDetail[PCDetails].PH_RETDTL_DRUG_TAXPERCENT;
                }
                else {
                    var PH_RETDTL_DRUG_TAXPERCENT = "";
                }

                var PH_ITEM_HSNCODE = retDetail[PCDetails].PH_ITEM_HSNCODE;
                var TaxDivied = parseFloat(PHRETDTL_DRUG_TAXVALUE).toFixed(2) / 2;
                TaxDivied = TaxDivied.toFixed(2);
                retHtml += "<tr><td style='width: 53px !important;'>" + Sno + "</td>";
                retHtml += "<td style='width: 109px !important;'>" + PH_ITEM_HSNCODE + "</td>";
                retHtml += "<td style='width: 275px !important;'>" + PH_ITEM_DRUGNAME_BRAND + "</td>";
                retHtml += "<td style='width: 140px !important;'>" + PH_RETDTL_DRUGBATCHNO + "</td>";
                retHtml += "<td style='width: 53px !important;'>" + PH_RETDTL_DRUGEXPIRYDT + "</td>";
                retHtml += "<td align='right' style='width: 53px !important;'>" + PH_RETDTL_DRUG_QTY + "</td>";
                retHtml += "<td align='right' style='width: 53px !important;'>" + PH_RETDTL_DRUG_AMTEACH + "</td>";
                if (PH_RET_CONCESSION > 0)
                    retHtml += "<td align='right' style='width: 53px !important;'>" + DiscountPrecenatge + "</td>";
                if (gsT == "Registered") {
                    retHtml += "<td align='right' style='width: 63px !important;'>" + PH_RETDTL_DRUG_ROWTOTALAMT + "</td>";
                    retHtml += "<td colspan='3'><table border='1' style='border-collapse:collapse;width: 100%;'><tbody><tr><td align='right'>" + TaxDivied + "</td><td align='right'>" + TaxDivied + "</td><td align='right'>" + PH_RETDTL_DRUG_TAXPERCENT + "%</td></tr></tbody></table></td>";
                }
                retHtml += "<td align='right' style='width: 63px !important;'>" + PH_RETDTL_DRUG_NETTAMT + "</td></tr>";
            }
            retHtml += "</table>";
            //Amount Details
            retHtml += "<table style='font-family:sans-serif;font-weight: 500;font-size: 12px;'><tr>";
            if (PH_RET_CONCESSION > 0) {
                retHtml += "<td style='width: 188px !important;font-weight: 700;'>Discount Applied</td><td align='right' style='width: 53px !important;font-weight: 700;'>" + PH_RET_CONCESSION + "</td>";
            }
            retHtml += "<td style='width: 275px !important;'></td><td style='width: 100px !important;'></td>";
            retHtml += "<td style='width: 53px !important;'></td><td style='width: 53px !important;'></td><td style='width: 63px !important;'></td>";
            retHtml += "<td style='width: 53px !important;'></td><td></td><td align='right' style='width: 53px !important;'></td></tr>";
            if (gsT == "Registered") {
                retHtml += "<tr><td colspan='8' style='width: 90px !important;'></td><td style='width: 90px !important;'>SGST:</td><td align='right' style='width: 90px !important;'>" + TotalTaxDived + "</td>";
                retHtml += "<tr><td colspan='8' style='width: 53px !important;'></td><td>CGST:</td><td align='right' style='width: 53px !important;'>" + TotalTaxDived + "</td></tr>";
            }
            retHtml += "<tr style='font-size:16px !important;'><td colspan='8' style='width: 53px !important;'></td><td>Net Total:</td><td align='right' style='width: 53px !important;'>" + PH_RET_CASHRECIVEDAMT + "</td></tr>";
            retHtml += "<tr></tr><tr></tr></table>";
            //retHtml += "<tr></tr><tr></tr><tr><td colspan='6'></td><td colspan='3'>PHARMACIST SIGNATURE</td></tr></table>";
        }
        sessionStorage.setItem("PrintDetails", retHtml);
        openReturnRequestedPopup();
    }
}
function openRequestedPopup() {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    var url = rootUrl + '/Pharmacy/Dispense/print';
    window.open(url, '_blank');
    sessionStorage.setItem("PrintDetails", "");
}
function OpenReprint() {
    $('#txtDisReprintBillSearch').val('');
    $('#txtBillNo').val('');
    onclickGetReprintDetailsByDate();

    $('#modal-ModelReprint').modal({
        backdrop: 'static',
        keyboard: false
    })

}
function GetLast100BillHeader() {
    var StoreName = $("#ddlStoreName option:selected").text();
    $.ajax({
        url: "/Pharma/Dispense/GetLast100BillHeader",
        type: "GET",
        dataType: "json",
        data: { StoreName: StoreName },
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            $("#tblBillReprint tbody").empty();
            if (response.length > 0) {
                var NetTotal = 0;
                var html = "";
                var Sno = 0;
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var PH_CSH_BILLNO = response[PCHeader].PH_CSH_BILLNO;
                    var BillDt = response[PCHeader].BillDt;
                    var PH_CSH_PATNAME = response[PCHeader].PH_CSH_PATNAME;
                    var PH_CSH_PATSEX = response[PCHeader].PH_CSH_PATSEX;
                    var PH_CSH_PROCESSKEY = response[PCHeader].PH_CSH_PROCESSKEY;
                    var PH_CSH_PATTYPE = response[PCHeader].PH_CSH_PATTYPE;
                    var PH_CSH_PATID = response[PCHeader].PH_CSH_PATID;
                    var PH_CSH_NETTAMOUNT = response[PCHeader].PH_CSH_NETTAMOUNT;
                    NetTotal = NetTotal + PH_CSH_NETTAMOUNT;

                    var GenderImageUrl = '';
                    if (PH_CSH_PATSEX == 'Male')
                        GenderImageUrl = "/images/MALE.png";
                    else if (PH_CSH_PATSEX == 'Female')
                        GenderImageUrl = "/images/FEMALE.png";
                    else if (PH_CSH_PATSEX != 'Male' && 'Female')
                        GenderImageUrl = "/images/OTHERS.png";

                    html += "<tr onclick='SelectedReprint(this)'><td>" + Sno + "</td>";
                    html += "<td>" + PH_CSH_BILLNO + "</td>";
                    html += "<td>" + PH_CSH_PATID + "</td>";
                    html += "<td>" + PH_CSH_PATNAME + "</td>";
                    html += "<td>" + BillDt + "</td>";
                    html += "<td id='genderCellreprint' data-gender='" + PH_CSH_PATSEX + "'><img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + PH_CSH_PATSEX + "' /></td>";
                    html += "<td>" + PH_CSH_NETTAMOUNT + "</td>";
                    html += "<td>" + PH_CSH_PATTYPE + "</td>";
                    html += "<td style='display:none;'>" + PH_CSH_PROCESSKEY + "</td></tr>";
                }
                $("#tblBillReprint tbody").append(html);
                $('#netTotalAmount').html(NetTotal.toFixed(2));
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function BindLast100BillHeader(response) {
    $('#netTotalAmount').html('');
    $("#tblBillReprint tbody").empty();
    if (response.length > 0) {
        var NetTotal = 0;
        var html = "";
        var Sno = 0;
        for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
            Sno = PCHeader + 1;
            var PH_CSH_BILLNO = response[PCHeader].PH_CSH_BILLNO;
            var BillDt = response[PCHeader].BillDt;
            var PH_CSH_PATNAME = response[PCHeader].PH_CSH_PATNAME;
            var PH_CSH_PATSEX = response[PCHeader].PH_CSH_PATSEX;
            var PH_CSH_PROCESSKEY = response[PCHeader].PH_CSH_PROCESSKEY;
            var PH_CSH_PATTYPE = response[PCHeader].PH_CSH_PATTYPE;
            var PH_CSH_PATID = response[PCHeader].PH_CSH_PATID;
            var PH_CSH_NETTAMOUNT = response[PCHeader].PH_CSH_NETTAMOUNT;
            NetTotal = NetTotal + PH_CSH_NETTAMOUNT;

            var GenderImageUrl = '';
            if (PH_CSH_PATSEX == 'Male')
                GenderImageUrl = "/images/MALE.png";
            else if (PH_CSH_PATSEX == 'Female')
                GenderImageUrl = "/images/FEMALE.png";
            else if (PH_CSH_PATSEX != 'Male' && 'Female')
                GenderImageUrl = "/images/OTHERS.png";

            html += "<tr onclick='SelectedReprint(this)'><td>" + Sno + "</td>";
            html += "<td>" + PH_CSH_BILLNO + "</td>";
            html += "<td>" + PH_CSH_PATID + "</td>";
            html += "<td>" + PH_CSH_PATNAME + "</td>";
            html += "<td>" + BillDt + "</td>";
            html += "<td id='genderCellreprint' data-gender='" + PH_CSH_PATSEX + "'><img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + PH_CSH_PATSEX + "' /></td>";
            html += "<td>" + PH_CSH_NETTAMOUNT + "</td>";
            html += "<td>" + PH_CSH_PATTYPE + "</td>";
            html += "<td style='display:none;'>" + PH_CSH_PROCESSKEY + "</td></tr>";
        }
        $("#tblBillReprint tbody").append(html);
        $('#netTotalAmount').html(NetTotal.toFixed(2));
    }
}
function SelectedReprint(selectedrow) {
    var myrow = selectedrow.rowIndex;
    var BillNo = parseFloat(selectedrow.cells[1].innerHTML);
    var PatientType = selectedrow.cells[7].innerHTML;
    $("#lblPatType").text(PatientType);
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    $.ajax({
        url: "/Pharma/Dispense/GetBillReprint",
        type: "GET",
        data: {
            BillNo: BillNo
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            BillPrint(response);
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
    //  $('#modal-default').modal().hide();
    $("#ModelReprint").dialog("close");
}
function OpenBillCancel() {
    GetLast100BillCancelHeader();
    $('#ModelBillCancel').modal('show');
    $('#ModelBillCancel').find('input').val('');
}
function GetLast100BillCancelHeader() {
    var StoreName = $("#ddlStoreName option:selected").text();
    $.ajax({
        url: "/Pharma/Dispense/GetLast100BillHeader",
        type: "GET",
        dataType: "json",
        data: {
            StoreName: StoreName
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            $("#tblBillCancel tbody").empty();
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var PH_CSH_BILLNO = response[PCHeader].PH_CSH_BILLNO;
                    var BillDt = response[PCHeader].BillDt;
                    var PH_CSH_PATNAME = response[PCHeader].PH_CSH_PATNAME;
                    var PH_CSH_PATSEX = response[PCHeader].PH_CSH_PATSEX;
                    var PH_CSH_PROCESSKEY = response[PCHeader].PH_CSH_PROCESSKEY;
                    var PH_CSH_NETTAMOUNT = response[PCHeader].PH_CSH_NETTAMOUNT;
                    var PH_CSH_ROUNDOFF = response[PCHeader].PH_CSH_ROUNDOFF;
                    var PH_CSH_TAXAMOUNT = response[PCHeader].PH_CSH_TAXAMOUNT;
                    var PH_CSH_CONCESSION = response[PCHeader].PH_CSH_CONCESSION;
                    var PH_CSH_TOTAMOUNT = response[PCHeader].PH_CSH_TOTAMOUNT;
                    var PH_CSH_CASHRECIVEDAMT = response[PCHeader].PH_CSH_CASHRECIVEDAMT;
                    var HIS_Active = response[PCHeader].HIS_Active;

                    var GenderImageUrl = '';
                    if (PH_CSH_PATSEX == 'Male')
                        GenderImageUrl = "/images/MALE.png";
                    else if (PH_CSH_PATSEX == 'Female')
                        GenderImageUrl = "/images/FEMALE.png";
                    else if (PH_CSH_PATSEX != 'Male' && 'Female')
                        GenderImageUrl = "/images/OTHERS.png";

                    html += "<tr ><td>" + Sno + "</td>";
                    html += "<td>" + PH_CSH_BILLNO + "</td>";
                    html += "<td>" + PH_CSH_PATNAME + "</td>";
                    html += "<td>" + BillDt + "</td>";
                    html += "<td id='genderCell1' data-gender='" + PH_CSH_PATSEX + "'><img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + PH_CSH_PATSEX + "' /></td>";
                    html += "<td>" + PH_CSH_TOTAMOUNT + "</td>";
                    html += "<td>" + PH_CSH_TAXAMOUNT + "</td>";
                    html += "<td>" + PH_CSH_ROUNDOFF + "</td>";
                    html += "<td>" + PH_CSH_CASHRECIVEDAMT + "</td>";
                    html += "<td style='text-align: center;'>";
                    html += "<button class='btn btn-outline-primary' onclick='SelectBillCancel(this)'>Cancel</button></td>";
                    html += "<td style='display:none;'>" + PH_CSH_PROCESSKEY + "</td>";
                    html += "<td style='display:none;'>" + HIS_Active + "</td></tr>";

                }
                $("#tblBillCancel tbody").append(html);
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function SelectBillCancel(SelectedRow) {
    var row = SelectedRow.parentNode.parentNode;
    var BillNo = parseFloat(row.cells[1].innerHTML);
    var HIS_Active = row.cells[11].innerHTML.trim();
    //var HIS_Active = row.cells[8].innerHTML.trim();
    if (HIS_Active == "true") {
        alert("User will not be able to cancel the Bill.");
        return false; // Prevent further execution
    }
    if (confirm('Are you sure you want to Cancel this Bill ?')) {
        $.ajax({
            url: "/Pharma/SalesReturn/GetHeaderSelectedReturnBill",
            type: "GET",
            data: {
                BillNo: BillNo
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                //changed the response to also check the due - Habib 13/09/2021 
                //if (response.length > 0) {
                if (response != "") {
                    if (response == "Returned Bill") {
                        alert("Cannot Cancel The Returned Bill.");
                        return false;
                    }
                    else if (response == "Due Bill") {
                        alert("Cannot Cancel The Due Bill. Please Clear The Due.");
                        return false;
                    }
                }
                else {
                    $.ajax({
                        url: "/Pharma/Dispense/GetBillCancel",
                        type: "GET",
                        data: {
                            BillNo: BillNo
                        },
                        dataType: "json",
                        beforeSend: function () { $("#loading").css("display", "block"); },
                        success: function (response) {
                            GetLast100BillCancelHeader();
                        },
                        complete: function () { $("#loading").css("display", "none"); }
                    });
                }

            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    else {
        return false;
    }
}
function OpenCasPatientEntry() {
    OpenOtcDetails();
    $('#lblPatientID').val('');
    $('#lblPatientID').prop("hidden", false);
    $('#ModelCashBill').modal('show');
    $('#ModelCashBill').find('input').val('');

    $('#ModelCashBill').find('select').prop('selectedIndex', 0);

}
function StoreNameChange() {
    var StoreName = document.getElementById("ddlStoreName").options[document.getElementById('ddlStoreName').selectedIndex].text;
    if (StoreName === 'CASH') {
        OpenCasPatientEntry()
    }
    GetClientGstDetailsByStoreName();
    $("#txtTotalamt").val('');
    $("#txtTotalVatmat").val('');
    $("#txtGrandTotal").val('');
    $("#txtRateValue").val('');
    $("#txtDiscountAmt").val('');
    $("#txtCurrentDue").val('');
    $("#txtRoundoff").val('');
    $("#txtNetTotal").val('');
    $("#lbltotalAmts").html('0.00');

    $("#txtCashAmt").val('');
    $("#txtBankAmt").val();
    $("#txtBankRefNum").val('');
    $("#txtChequeAmt").val('');
    $("#txtChequeNumber").val('');

    $("#txtDebitCardAmt").val('');
    $("#txtDebitCardNumber").val('');
    $("#txtBankRefNum").val('');
    $("#txtChequeAmt").val('');
    $("#txtChequeNumber").val('');
    $("#tblDrugSales tbody").empty();
    GetExpiryNotification();
}
function DisplayPatientInfo() {
    //$("#lblPatientID").text('');

    var errors = "";
    if ($("#txtPatName").val() === "") {
        errors += "* Please Fill Patient Name.\n";
    }
    if ($("#txtSex").val() === "0") {
        errors += "* Please Select Gender. \n";
    }
    if ($("#txtYear").val() === "") {
        errors += "* Please Enter Age. \n";
    }
    if ($("#txtPhoneNumber").val() === "") {
        errors += "* Please Enter Mobile Number. \n";
    }
    if (errors === "") {
        var ReleationName = $("#txtReleation").val();
        $("#divPatientDetail").prop("hidden", false);
        $("#lblPatinetName").text($("#txtPatName").val());
        $("#txthidPatientName").val($("#txtPatName").val());
        var Age = '';
        if ($("#txtYear").val() != '') {
            Age = " " + $("#txtYear").val() + "Y";
        }
        var gender = $("#txtSex").val()
        var GenderImageUrl = '';
        if (gender == 'Male')
            GenderImageUrl = "/images/MALE.png";
        else if (gender == 'Female')
            GenderImageUrl = "/images/FEMALE.png";
        else if (gender != 'Male' && 'Female')
            GenderImageUrl = "/images/OTHERS.png";
        $("#lblGender").html("<img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + gender + "' />")

        $("#lblAge").text(Age);
        $("#lblMobileNo").text($("#txtPhoneNumber").val());
        $("#hidReleation").text(ReleationName);
        $("#lblDoctor").text($("#txtRefDoctor").val());
        $("#txtPatType").val("OTC");
        $("#lblPatType").text("OTC");
        $("#hidSex").val($("#txtSex").val());
        $("#hidAge").val($("#txtYear").val());
        $("#hidReleation").val(ReleationName);
        if (ReleationName !== "") {
            $("#lblPatinetName").text($("#txtPatName").val() + "/ " + ReleationName)
        }
        //$("#ModelCashBill").dialog("close");
        $('#ModelCashBill').modal('hide');

    }
    else {
        alert('One or more errors occurred:\n\n' + errors);
        //$("#ModelCashBill").dialog("open");
        $('#ModelCashBill').modal('show');
        return false;

    }
    var Id = $('#lblPatientID').val();
    var PatientId = parseFloat(Id);
    if (Id == "") {
        $.ajax({
            url: "/Pharma/Dispense/GetMaxBillNoForOTC",
            type: "GET",
            data: {
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                var billNo = response;
                var BillNo = 1 + billNo;
                $('#lblPatientID').text(BillNo);
                $('#lblPatientID').prop("hidden", true);

            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }



}
function validate() {
    var PatientName = $("#lblPatinetName").text();
    var chkIntent = document.getElementById("chkIntent").checked;
    if (chkIntent == true) {
        PatientName = $("#lblintentGroupSearch").text();
    }

    var RECIEVEDAMT = "";
    var CashReceivedAmt = "";
    var DebitCardAmt = "";
    var CreditCardAmt = "";
    var ThroughBankAmt = "";
    var ChequeAmt = "";

    var amt = $("#txtCashAmt").val();
    var debitCard = $("#txtDebitCardAmt").val();
    var creditamt = $("#txtCreditCardAmt").val();
    var Bankamt = $("#txtBankAmt").val();
    var CheqAmt = $("#txtChequeAmt").val();
    var PayMode = $("#ddlPaymentMode option:selected").text();
    if (amt > "0")
        CashReceivedAmt = parseFloat($("#txtCashAmt").val());

    if (debitCard > "0")
        DebitCardAmt = parseFloat($("#txtDebitCardAmt").val());
    if (creditamt > "0")
        CreditCardAmt = parseFloat($("#txtCreditCardAmt").val());
    if (Bankamt > "0")
        ThroughBankAmt = parseFloat($("#txtBankAmt").val());
    if (CheqAmt > "0") {
        ChequeAmt = parseFloat($("#txtChequeAmt").val());
    }

    if (amt == "" && debitCard == "" && creditamt == "" && Bankamt == "" && CheqAmt == "") {
        if (PayMode == "Self Payment") {
            alert("Please Enter the Minimum 0 Value ");
            return false;
        }
    }
    if (RECIEVEDAMT == "") {
        RECIEVEDAMT = 0;
    }
    if (CashReceivedAmt == "") {
        CashReceivedAmt = 0;
    }
    if (DebitCardAmt == "") {
        DebitCardAmt = 0;
    }
    if (CreditCardAmt == "") {
        CreditCardAmt = 0;
    }
    if (ThroughBankAmt == "") {
        ThroughBankAmt = 0;
    }
    if (ChequeAmt == "") {
        ChequeAmt = 0;
    }




    var errors = "";
    if (PatientName == "") {
        errors += "* Please Fill Patient Name.\n";
    }
    var Ord_nettotal = $("#txtNetTotal").val();
    var RECIEVEDAMT = parseFloat(CashReceivedAmt) + parseFloat(DebitCardAmt) + parseFloat(ThroughBankAmt) + parseFloat(ChequeAmt) + parseFloat(CreditCardAmt);
    var PayMode = $("#ddlPaymentMode option:selected").text();

    var NoDue = false;
    var wareHouse = $("#ddlStoreName").val();
    $.ajax({
        url: "/Pharma/Dispense/GetNoDueDetailsByHospitalId?WareHouse=" + wareHouse,
        type: "GET",
        data: {
        },
        async: false,
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                NoDue = response[0].NoDue;
                /* NoDue = true;*/
            }

        },
    });
    if (NoDue == true && PayMode == "Self Payment") {
        if (RECIEVEDAMT < Ord_nettotal) {
            alert("Please Enter The Net Total Amount");
            return false;
        }
    }

    if (RECIEVEDAMT > Ord_nettotal) {
        errors += "* Please do not enter greater amount.\n";
    }

    var table = document.getElementById("tblDrugSales");
    var tbodyRowCount = table.tBodies[0].rows.length;
    if (tbodyRowCount <= 0) {
        errors += "* Please Select Drugs.\n";
    }

    if (errors.length > 0) {
        alert('One or more errors occurred:\n\n' + errors);
        return false;
    }
    else {
        if (PayMode == "Self Payment") {
            if (RECIEVEDAMT < Ord_nettotal) {
                $("#txtCurrentDue").val(Ord_nettotal - RECIEVEDAMT);
                DueAmount = $("#txtCurrentDue").val();

                $("#lblDueAmount").text(DueAmount);
                $('#modal-DueConfirm').modal({
                    backdrop: 'static',
                    keyboard: false
                });
                $("#btnDueConfirmCancel").focus();
                return false;

            }
        }

        return true;
    }
}



function ClearAll() {

    $("#txtSearchPatID").val('');
    $("#txtPatName").val('');
    $("#txthidPatientName").val('');
    $("#txtSex").val('');
    $("#txtYear").val('');
    $("#txtMonth").val('');
    $("#txtDay").val('');
    $("#txtReleation").val('');
    $("#txtPhoneNumber").val('');
    $("#txtRefDoctor").val('');
    $("#txtDrugSearch").val('');

    $("#lblPatientID").text('');
    $('#lblPatientID').prop("hidden", false);
    $("#lblPatinetName").text('');
    $("#lblGender").text('');
    $("#lblMobileNo").text('');
    $("#hidReleation").text('');
    $("#lblDoctor").text('');

    $("#txtTotalamt").val('');
    $("#txtTotalVatmat").val('');
    $("#txtGrandTotal").val('');
    $("#txtRateValue").val('');
    $("#txtDiscountAmt").val('');
    $("#txtCurrentDue").val('');
    $("#txtRoundoff").val('');
    $("#txtNetTotal").val('');
    $("#lbltotalAmts").html('0.00');

    $("#txtCashAmt").val('');
    $("#txtBankAmt").val();
    $("#txtBankRefNum").val('');
    $("#txtChequeAmt").val('');
    $("#txtChequeNumber").val('');

    $("#txtCreditCardAmt").val('');
    $("#txtCreditCardNum").val('');
    $("#txtDebitCardAmt").val('');
    $("#txtDebitCardNumber").val('');
    $("#txtBankAmt").val('');
    $("#txtBankRefNum").val('');
    $("#txtChequeAmt").val('');
    $("#txtChequeNumber").val('');
    $("#lblPatCompanyId").text('');
    $("#lblPatCompany").text('');
    $("#lblPatInsuranceId").text('');
    $("#lblPatInsurance").text('');
    $("#lblStaffCode").text('');
    $("#lblStaffDept").text('');
    $("#divPatientDetail").prop('hidden', true);
    $("#drpPayment").prop('hidden', true);
    $("#tblDrugSales tbody").empty();
    $("#hidHoldBillId").val(0);
    $("#ddlPaymentMode").empty();
    $("#ddlPaymentMode").append($("<option selected></option>").val('Self Payment').html('Self Payment'));
    $("#tblDispCashPayment").prop('hidden', false);
    $("#borderPaymentScreen").prop('hidden', false);
    document.getElementById("chkIntent").checked = false;
    $('#lblGroupName').attr("hidden", true);
    $('#intentGroupName').attr("hidden", true);
    $('#intentSearch').attr("hidden", true);
    $('#intentGroupNameAdd').attr("hidden", true);
    $('#divPatId').attr("hidden", false);
    $('#divotc').attr("hidden", false);
    $("#intentGroupSearch").val('');
    $("#lblintentGroupSearch").val('');
    //$('#trDiscount').attr("hidden", false);
    $("#txtSalesReturn").val('');
    document.getElementById("chkSalesRetun").checked = false;
}
function GetCashBillHeaderByBillNo() {
    var billSearch = $('#txtDisReprintBillSearch').val();
    if (billSearch != "") {
        $('#txtDisReprintBillSearch').val('');
    }
    if ($("#txtBillNo").val().length > 0) {
        var BillNo = parseFloat($("#txtBillNo").val());
        $.ajax({
            url: "/Pharma/Dispense/GetDispenseBillBySearch",
            type: "GET",
            data: {
                BillNo: BillNo
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                BindLast100BillHeader(response);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
        return false;
    }
}
function GetBillCancelByBillNo() {
    if ($("#txtBillNoCancel").val().length > 0) {
        var BillNo = parseFloat($("#txtBillNoCancel").val());
        $.ajax({
            url: "/Pharma/Dispense/GetDispenseBillBySearch",
            type: "GET",
            data: {
                BillNo: BillNo
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response.length > 0) {
                    var html = "";
                    var Sno = 0;
                    $("#tblBillCancel tbody").empty();
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        Sno = PCHeader + 1;
                        var PH_CSH_BILLNO = response[PCHeader].PH_CSH_BILLNO;
                        var BillDt = response[PCHeader].BillDt;
                        var PH_CSH_PATNAME = response[PCHeader].PH_CSH_PATNAME;
                        var PH_CSH_PATSEX = response[PCHeader].PH_CSH_PATSEX;
                        var PH_CSH_PROCESSKEY = response[PCHeader].PH_CSH_PROCESSKEY;
                        var PH_CSH_NETTAMOUNT = response[PCHeader].PH_CSH_NETTAMOUNT;
                        var PH_CSH_ROUNDOFF = response[PCHeader].PH_CSH_ROUNDOFF;
                        var PH_CSH_TAXAMOUNT = response[PCHeader].PH_CSH_TAXAMOUNT;
                        var PH_CSH_CONCESSION = response[PCHeader].PH_CSH_CONCESSION;
                        var PH_CSH_TOTAMOUNT = response[PCHeader].PH_CSH_TOTAMOUNT;
                        var PH_CSH_CASHRECIVEDAMT = response[PCHeader].PH_CSH_CASHRECIVEDAMT;
                        var HIS_Active = response[PCHeader].HIS_Active;

                        var GenderImageUrl = '';
                        if (PH_CSH_PATSEX == 'Male')
                            GenderImageUrl = "/images/MALE.png";
                        else if (PH_CSH_PATSEX == 'Female')
                            GenderImageUrl = "/images/FEMALE.png";
                        else if (PH_CSH_PATSEX != 'Male' && 'Female')
                            GenderImageUrl = "/images/OTHERS.png";


                        html += "<tr ><td>" + Sno + "</td>";
                        html += "<td>" + PH_CSH_BILLNO + "</td>";
                        html += "<td>" + PH_CSH_PATNAME + "</td>";
                        html += "<td>" + BillDt + "</td>";
                        html += "<td id='genderCell1' data-gender='" + PH_CSH_PATSEX + "'><img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + PH_CSH_PATSEX + "' /></td>";
                        //html += "<td>" + PH_CSH_PATSEX + "</td>";
                        html += "<td>" + PH_CSH_TOTAMOUNT + "</td>";
                        html += "<td>" + PH_CSH_TAXAMOUNT + "</td>";
                        html += "<td>" + PH_CSH_ROUNDOFF + "</td>";
                        html += "<td>" + PH_CSH_CASHRECIVEDAMT + "</td>";
                        html += "<td style='text-align: center;'>";
                        html += "<button class='btn btn-outline-primary' onclick='SelectBillCancel(this)'>Cancel</button></td>";
                        html += "<td style='display:none;'>" + PH_CSH_PROCESSKEY + "</td>";
                        html += "<td style='display:none;'>" + HIS_Active + "</td></tr>";
                    }
                    $("#tblBillCancel tbody").append(html);
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
        return false;
    }
}

function GetCashBillBySearch() {
    if ($("#txtBillSearch").val().length > 0) {
        var Search = $("#txtBillSearch").val();
        $.ajax({
            url: "/Pharma/Dispense/GetCashBillBySearch",
            type: "GET",
            data: {
                Search: Search
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response.length > 0) {
                    var html = "";
                    var Sno = 0;
                    $("#tblBillReprint tbody").empty();
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        Sno = PCHeader + 1;
                        var PH_CSH_BILLNO = response[PCHeader].PH_CSH_BILLNO;
                        var BillDt = response[PCHeader].BillDt;
                        var PH_CSH_PATNAME = response[PCHeader].PH_CSH_PATNAME;
                        var PH_CSH_PATSEX = response[PCHeader].PH_CSH_PATSEX;
                        var PH_CSH_PROCESSKEY = response[PCHeader].PH_CSH_PROCESSKEY;
                        var PH_CSH_PATID = response[PCHeader].PH_CSH_PATID;

                        var GenderImageUrl = '';
                        if (PH_CSH_PATSEX == 'Male')
                            GenderImageUrl = "/images/MALE.png";
                        else if (PH_CSH_PATSEX == 'Female')
                            GenderImageUrl = "/images/FEMALE.png";
                        else if (PH_CSH_PATSEX != 'Male' && 'Female')
                            GenderImageUrl = "/images/OTHERS.png";

                        html += "<tr onclick='SelectedReprint(this)'><td>" + Sno + "</td>";
                        html += "<td>" + PH_CSH_BILLNO + "</td>";
                        html += "<td>" + PH_CSH_PATID + "</td>";
                        html += "<td>" + PH_CSH_PATNAME + "</td>";
                        html += "<td>" + BillDt + "</td>";
                        html += "<td id='genderCellreprint' data-gender='" + PH_CSH_PATSEX + "'><img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + PH_CSH_PATSEX + "' /></td>";
                        //html += "<td>" + PH_CSH_PATSEX + "</td>";
                        html += "<td style='display:none;'>" + PH_CSH_PROCESSKEY + "</td></tr>";
                    }
                    $("#tblBillReprint tbody").append(html);
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
        return false;
    }
}
function GetCancelCashBillBySearch() {
    if ($("#txtCancelBillSearch").val().length > 0) {
        var Search = $("#txtCancelBillSearch").val();
        $.ajax({
            url: "/Pharma/Dispense/GetCashBillBySearch",
            type: "GET",
            data: {
                Search: Search
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                var html = "";
                var Sno = 0;
                $("#tblBillCancel tbody").empty();
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var PH_CSH_BILLNO = response[PCHeader].PH_CSH_BILLNO;
                    var BillDt = response[PCHeader].BillDt;
                    var PH_CSH_PATNAME = response[PCHeader].PH_CSH_PATNAME;
                    var PH_CSH_PATSEX = response[PCHeader].PH_CSH_PATSEX;
                    var PH_CSH_PROCESSKEY = response[PCHeader].PH_CSH_PROCESSKEY;
                    var PH_CSH_NETTAMOUNT = response[PCHeader].PH_CSH_NETTAMOUNT;
                    var PH_CSH_ROUNDOFF = response[PCHeader].PH_CSH_ROUNDOFF;
                    var PH_CSH_TAXAMOUNT = response[PCHeader].PH_CSH_TAXAMOUNT;
                    var PH_CSH_CONCESSION = response[PCHeader].PH_CSH_CONCESSION;
                    var PH_CSH_TOTAMOUNT = response[PCHeader].PH_CSH_TOTAMOUNT;
                    var PH_CSH_CASHRECIVEDAMT = response[PCHeader].PH_CSH_CASHRECIVEDAMT;

                    var GenderImageUrl = '';
                    if (PH_CSH_PATSEX == 'Male')
                        GenderImageUrl = "/images/MALE.png";
                    else if (PH_CSH_PATSEX == 'Female')
                        GenderImageUrl = "/images/FEMALE.png";
                    else if (PH_CSH_PATSEX != 'Male' && 'Female')
                        GenderImageUrl = "/images/OTHERS.png";

                    html += "<tr ><td>" + Sno + "</td>";
                    html += "<td>" + PH_CSH_BILLNO + "</td>";
                    html += "<td>" + PH_CSH_PATNAME + "</td>";
                    html += "<td>" + BillDt + "</td>";
                    html += "<td id='genderCell1' data-gender='" + PH_CSH_PATSEX + "'><img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + PH_CSH_PATSEX + "' /></td>";

                    // html += "<td>" + PH_CSH_PATSEX + "</td>";
                    html += "<td>" + PH_CSH_TOTAMOUNT + "</td>";
                    html += "<td>" + PH_CSH_TAXAMOUNT + "</td>";
                    html += "<td>" + PH_CSH_ROUNDOFF + "</td>";
                    html += "<td>" + PH_CSH_CASHRECIVEDAMT + "</td>";
                    html += "<td style='text-align: center;'>";
                    html += "<button class='btn btn-outline-primary' onclick='SelectBillCancel(this)'>Cancel</button></td>";
                    html += "<td style='display:none;'>" + PH_CSH_PROCESSKEY + "</td></tr>";
                }
                $("#tblBillCancel tbody").append(html);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
        return false;
    }
}
function GetSearchPatDeatils() {
    $.ajax({
        url: "/Pharma/Dispense/GetSearchPatDeatils",
        type: "GET",
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            $("#tblHISPatient tbody").empty();
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var Lis_Patient_Id = response[PCHeader].Lis_Patient_Id;
                    var Lis_PatFirstName = response[PCHeader].Lis_PatFirstName;
                    var Lis_AgeYear = response[PCHeader].Lis_AgeYear;
                    var Lis_AgeMonth = response[PCHeader].Lis_AgeMonth;
                    var Lis_AgeDays = response[PCHeader].Lis_AgeDays;
                    var Lis_Sex = response[PCHeader].Lis_Sex;
                    var HIS_PHONE = response[PCHeader].HIS_PHONE;
                    var LisAddress = response[PCHeader].LisAddress;
                    var LIS_RefDRNAME = response[PCHeader].LIS_RefDRNAME;
                    var LIS_Pattype = response[PCHeader].LIS_Pattype;
                    var ClinicID = response[PCHeader].ClinicID;
                    if (LIS_Pattype == "0") {
                        LIS_Pattype = "OP"
                    }
                    else if (LIS_Pattype == "1") {
                        LIS_Pattype = "IP"
                    }

                    var LIS_VisitDate = response[PCHeader].LIS_VisitDate;
                    var HIS_IsPatientResponsible = response[PCHeader].HIS_IsPatientResponsible;

                    var GenderImageUrl = '';
                    if (Lis_Sex == 'Male')
                        GenderImageUrl = "/images/MALE.png";
                    else if (Lis_Sex == 'Female')
                        GenderImageUrl = "/images/FEMALE.png";
                    else if (Lis_Sex != 'Male' && 'Female')
                        GenderImageUrl = "/images/OTHERS.png";

                    html += "<tr onclick='SelectPatRow(this)'><td>" + Sno + "</td>";//0
                    html += "<td>" + Lis_Patient_Id + "</td>";//1
                    html += "<td>" + Lis_PatFirstName + "</td>";//2
                    html += "<td id='genderCellsearch' data-gender='" + Lis_Sex + "'><img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + Lis_Sex + "' /></td>";

                    // html += "<td>" + Lis_Sex + "</td>";//3
                    html += "<td>" + Lis_AgeYear + 'Y ' + Lis_AgeMonth + 'M ' + Lis_AgeDays + "D </td>";//4
                    html += "<td>" + LIS_RefDRNAME + "</td>";//5
                    html += "<td>" + HIS_PHONE + "</td>";//6
                    html += "<td>" + LisAddress + "</td>";//7
                    html += "<td>" + LIS_VisitDate + "</td>";//8
                    html += "<td>" + LIS_Pattype + "</td>";//9
                    html += "<td style='display:none;'>" + HIS_IsPatientResponsible + "</td>";//10
                    html += "<td style='display:none;'>" + ClinicID + "</td>";//11

                    html += "</tr>";
                }
                $("#tblHISPatient tbody").append(html);
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}

function GetSearchPatDeatilsBySearchTearm() {
    var Search = $("#txtPatientSearch").val();
    var patientType = $("#switchPatient").val();

    $.ajax({
        url: "/Pharma/Dispense/GetSearchPatDeatilsBySearchTearm",
        type: "GET",
        data: {
            Search: Search,
            patientType: patientType
            //ToDate: toDate,
        },
        dataType: "json",
        beforeSend: function () {
            $("#loading").css("display", "block");
            $("#txtPatientSearch").prop("disabled", true);
        },
        success: function (response) {
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                $("#tblHISPatient tbody").empty();
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var Lis_Patient_Id = response[PCHeader].Lis_Patient_Id;
                    var Lis_PatFirstName = response[PCHeader].Lis_PatFirstName;
                    var Lis_AgeYear = response[PCHeader].Lis_AgeYear;
                    var Lis_Sex = response[PCHeader].Lis_Sex;
                    var HIS_PHONE = response[PCHeader].HIS_PHONE;
                    var LisAddress = response[PCHeader].LisAddress;
                    var LIS_RefDRNAME = response[PCHeader].LIS_RefDRNAME;
                    var LIS_Pattype = response[PCHeader].LIS_Pattype;
                    /*var LIS_Pattype = response[PCHeader].LIS_Pattype;*/
                    var ClinicID = response[PCHeader].ClinicID;
                    if (LIS_Pattype == "0") {
                        LIS_Pattype = "OP"
                    }
                    else if (LIS_Pattype == "1") {
                        LIS_Pattype = "IP"
                    }

                    var LIS_VisitDate = response[PCHeader].LIS_VisitDate;
                    var HIS_IsPatientResponsible = response[PCHeader].HIS_IsPatientResponsible;

                    var GenderImageUrl = '';
                    if (Lis_Sex == 'Male')
                        GenderImageUrl = "/images/MALE.png";
                    else if (Lis_Sex == 'Female')
                        GenderImageUrl = "/images/FEMALE.png";
                    else if (Lis_Sex != 'Male' && 'Female')
                        GenderImageUrl = "/images/OTHERS.png";

                    html += "<tr onclick='SelectPatRow(this)'><td>" + Sno + "</td>";
                    html += "<td>" + Lis_Patient_Id + "</td>";
                    html += "<td>" + Lis_PatFirstName + "</td>";
                    html += "<td id='genderCellsearch' data-gender='" + Lis_Sex + "'><img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + Lis_Sex + "' /></td>";

                    //html += "<td>" + Lis_Sex + "</td>";
                    html += "<td>" + Lis_AgeYear + "</td>";
                    html += "<td>" + LIS_RefDRNAME + "</td>";
                    html += "<td>" + HIS_PHONE + "</td>";
                    html += "<td>" + LisAddress + "</td>";
                    html += "<td>" + LIS_VisitDate + "</td>";
                    html += "<td>" + LIS_Pattype + "</td>";
                    html += "<td style='display:none;'>" + HIS_IsPatientResponsible + "</td>";
                    html += "<td style='display:none;'>" + ClinicID + "</td>";
                    html += "</tr>";
                }
                $("#tblHISPatient tbody").append(html);
            }

        },
        complete: function () {
            $("#loading").css("display", "none");
            $("#txtPatientSearch").prop("disabled", false);
            document.getElementById("txtPatientSearch").focus();
        }
    });
}

function OpenPatient() {
    GetSearchPatDeatils();
    $('#txtPatientSearch').val('');
    CurrentDate();
    $('#ModelPatient').modal('show');
    //$('#ModelPatient').find('input').val('');

    //$('#ModelPatient').find('select').prop('selectedIndex', 0);
    //$("#ModelPatient").dialog(
    //    {
    //        title: "Patient Details",
    //        width: 1103,
    //        height: 500,
    //        modal: true,
    //        buttons: {
    //            "Cancel": function () {
    //                $("#ModelPatient").dialog("close");
    //            }
    //        }
    //    });
}
function SelectPatRow(selectedrow) {
    var myrow = selectedrow.rowIndex;
    var PatientID = selectedrow.cells[1].innerHTML;
    var PatType = selectedrow.cells[9].innerHTML;
    var ClinicID = parseFloat(selectedrow.cells[11].innerHTML);

    document.getElementById("chkroundoff").checked = false;
    TotalCalculation();
    GetTreatmentHeaderByPatientID(PatientID);
    $.ajax({
        url: "/Pharma/Dispense/GetPatDeatilsByPatID",
        type: "GET",
        data: {
            PatientID: PatientID,
            PatType: PatType,
            ClinicID: ClinicID
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                if (response.length <= 1) {
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        var Lis_PatFirstName = response[PCHeader].Lis_PatFirstName;
                        var Lis_Sex = response[PCHeader].Lis_Sex;
                        var Lis_AgeDays = response[PCHeader].Lis_AgeDays;
                        var Lis_AgeMonth = response[PCHeader].Lis_AgeMonth;
                        var Lis_AgeYear = response[PCHeader].Lis_AgeYear;
                        var HIS_RELATION = response[PCHeader].HIS_RELATION;
                        var HIS_RELATIONNAME = response[PCHeader].HIS_RELATIONNAME;
                        var HIS_PHONE = response[PCHeader].HIS_PHONE;
                        var LisAddress = response[PCHeader].LisAddress;
                        var LIS_RefDRNAME = response[PCHeader].LIS_RefDRNAME;
                        var LIS_Pattype = response[PCHeader].LIS_Pattype;
                        var PH_CSH_CompanyId = response[PCHeader].PH_CSH_CompanyId;
                        var HIS_CompanyName = response[PCHeader].HIS_CompanyName;
                        var HIS_StaffID = response[PCHeader].HIS_StaffID;
                        var HIS_StaffDepartment = response[PCHeader].HIS_StaffDepartment;
                        var HIS_IsPatientResponsible = response[PCHeader].HIS_IsPatientResponsible;
                        var Lis_Salutation = response[PCHeader].Lis_Salutation;
                        var HIS_InsuranceCompanyID = response[PCHeader].HIS_InsuranceCompanyID;
                        var InsuranceName = response[PCHeader].InsuranceName;
                        var UserClinicID = response[0].ClinicID;
                        if (LIS_RefDRNAME === "")
                            LIS_RefDRNAME = "-";
                        if (HIS_PHONE === "")
                            HIS_PHONE = "-";

                        if (HIS_RELATION == null) {
                            HIS_RELATION = "";
                        }
                        if (HIS_RELATIONNAME == null) {
                            HIS_RELATIONNAME = "";
                        }
                        if (HIS_RELATIONNAME === "" && HIS_RELATION !== "") {
                            HIS_RELATIONNAME = "-";
                        }
                        if (Lis_Salutation == "" || Lis_Salutation == null) {
                            Lis_Salutation = "";
                        }
                        if (HIS_CompanyName == null)
                            HIS_CompanyName = "";

                        if (PH_CSH_CompanyId == null)
                            PH_CSH_CompanyId = 0;

                        if (HIS_InsuranceCompanyID == null)
                            HIS_InsuranceCompanyID = 0;

                        if (InsuranceName == null)
                            InsuranceName = "";

                        var LIS_Pattype_text = "";

                        $("#tblDispCashPayment").prop('hidden', false);
                        $("#borderPaymentScreen").prop('hidden', false);
                        $("#drpPayment").prop('hidden', false);
                        if (ClinicID === UserClinicID) {
                            if (LIS_Pattype === "0") {
                                LIS_Pattype_text = "OP";
                                $("#ddlPaymentMode").empty();
                                if (HIS_CompanyName != "") {
                                    $("#ddlPaymentMode").append($("<option></option>").val('Company Payment').html('Company Payment'));
                                    $("#ddlPaymentMode").append($("<option></option>").val('Self Payment').html('Self Payment'));

                                }
                                else {
                                    $("#ddlPaymentMode").append($("<option></option>").val('Self Payment').html('Self Payment'));

                                    if (BillRoundOffGlobal === true) {
                                        $("#round").prop('hidden', true);
                                        $("#chkroundoff").prop('hidden', true);
                                    } else {
                                        $("#round").prop('hidden', false);
                                        $("#chkroundoff").prop('hidden', false);
                                    }

                                }
                                OnPaymentModeChange();
                            }
                            else if (LIS_Pattype === "1") {
                                LIS_Pattype_text = "IP";
                                $("#ddlPaymentMode").empty();
                                if (HIS_CompanyName != "") {
                                    $("#ddlPaymentMode").append($("<option></option>").val('Company Payment').html('Company Payment'));
                                    $("#ddlPaymentMode").append($("<option></option>").val('Self Payment').html('Self Payment'));

                                }
                                else if (HIS_InsuranceCompanyID > 0) {
                                    $("#ddlPaymentMode").append($("<option></option>").val('Insurance Payment').html('Insurance Payment'));
                                    $("#ddlPaymentMode").append($("<option></option>").val('Self Payment').html('Self Payment'));
                                }
                                else {
                                    $("#ddlPaymentMode").append($("<option></option>").val('IP Payment').html('IP Payment'));
                                    $("#ddlPaymentMode").append($("<option></option>").val('Self Payment').html('Self Payment'));
                                }
                                OnPaymentModeChange();
                            }
                            else {

                                $("#ddlPaymentMode").append($("<option selected ></option>").val('Self Payment').html('Self Payment'));

                                if (BillRoundOffGlobal === true) {
                                    $("#round").prop('hidden', true);
                                    $("#chkroundoff").prop('hidden', true);
                                } else {
                                    $("#round").prop('hidden', false);
                                    $("#chkroundoff").prop('hidden', false);
                                }

                                OnPaymentModeChange();

                            }
                        }
                        else {
                            LIS_Pattype_text = "OTC";
                            $("#ddlPaymentMode").empty();
                            $("#ddlPaymentMode").append($("<option></option>").val('Self Payment').html('Self Payment'));

                            if (BillRoundOffGlobal === true) {
                                $("#round").prop('hidden', true);
                                $("#chkroundoff").prop('hidden', true);
                            } else {
                                $("#round").prop('hidden', false);
                                $("#chkroundoff").prop('hidden', false);
                            }
                        }

                        $("#txtPatName").val(Lis_PatFirstName);
                        $("#txthidPatientName").val(Lis_PatFirstName);
                        $("#txtSex").val(Lis_Sex);
                        $("#txtYear").val(Lis_AgeYear);
                        $("#txtMonth").val(Lis_AgeMonth);
                        $("#txtDay").val(Lis_AgeDays);
                        $("#txtReleation").val(HIS_RELATION + ' ' + HIS_RELATIONNAME);
                        $("#txtPhoneNumber").val(HIS_PHONE);
                        $("#txtRefDoctor").val(LIS_RefDRNAME);
                        $("#txtSearchPatID").val(PatientID);

                        $("#lblPatientID").text(PatientID);
                        $('#lblPatientID').prop("hidden", false);
                        $("#hidReleation").text(HIS_RELATIONNAME);
                        var relation = $("#hidReleation").text().trim();
                        var patientName = "";
                        if (Lis_Salutation != "") {
                            patientName = Lis_Salutation + " . " + Lis_PatFirstName;
                        }
                        else {
                            patientName = Lis_PatFirstName;
                        }

                        if (relation != "") {
                            $("#lblPatinetName").text(patientName + " / " + relation);
                        }
                        else {
                            $("#lblPatinetName").text(patientName);
                        }
                        var GenderImageUrl = '';
                        if (Lis_Sex == 'Male')
                            GenderImageUrl = "/images/MALE.png";
                        else if (Lis_Sex == 'Female')
                            GenderImageUrl = "/images/FEMALE.png";
                        else if (Lis_Sex != 'Male' && 'Female')
                            GenderImageUrl = "/images/OTHERS.png";

                        $("#lblGender").html("<img src='" + GenderImageUrl + "' alt='Gender Image' class='deleteicon' title='" + Lis_Sex + "'>");
                        var Age = '';
                        if (Lis_AgeYear == 0 || Lis_AgeYear == null) {
                            Lis_AgeYear = 0;
                            Age += Lis_AgeYear + "Y/";
                        }
                        else
                            Age = Lis_AgeYear + "Y/";

                        if (Lis_AgeMonth == 0 || Lis_AgeMonth == null) {
                            Lis_AgeMonth = 0;
                            Age += Lis_AgeMonth + "M/";
                        }
                        else
                            Age += Lis_AgeMonth + "M/";
                        if (Lis_AgeDays == 0 || Lis_AgeDays == null) {
                            Lis_AgeDays = 0;
                            Age += Lis_AgeDays + "D";
                        }
                        else
                            Age += Lis_AgeDays + "D";


                        $("#lblAge").text(Age);
                        $("#lblMobileNo").text(HIS_PHONE);

                        $("#lblDoctor").text(LIS_RefDRNAME);

                        $("#lblPatType").text(LIS_Pattype_text);
                        $("#lblPatInsurance").prop('hidden', true);
                        $("#lblPatCompany").prop('hidden', true);

                        if (HIS_CompanyName != "") {
                            $("#lblPatCompanyId").text(PH_CSH_CompanyId);
                            $("#lblPatCompany").text(HIS_CompanyName);
                            $("#lblStaffCode").text(HIS_StaffID);
                            $("#lblStaffDept").text(HIS_StaffDepartment);
                            $("#lblIsResponse").text(HIS_IsPatientResponsible);
                            $("#lblPatCompany").prop('hidden', false);
                        }
                        else if (HIS_InsuranceCompanyID > 0) {
                            $("#lblPatInsuranceId").text(HIS_InsuranceCompanyID);
                            $("#lblPatInsurance").text(InsuranceName);
                            $("#lblPatInsurance").prop('hidden', false);
                        }
                        $("#hidSex").val(Lis_Sex);
                        $("#divPatientDetail").prop("hidden", false);
                        $("#hidAge").val(Lis_AgeYear);

                    }
                }
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    //$("#ModelPatient").dialog("close");
    $('#ModelPatient').modal('hide');
    return false;
}


function OnPaymentModeChange() {
    try {
        var PayMode = $("#ddlPaymentMode option:selected").text();
        var Cash = $("#txtCashAmt");
        var Credit = $("#txtCreditCardAmt");
        var Debit = $("#txtDebitCardAmt");
        var Bank = $("#txtBankAmt");
        var Cheque = $("#txtChequeAmt");

        if (PayMode !== "Self Payment") {

            $("#tblDispCashPayment").prop('hidden', true);
            $("#borderPaymentScreen").prop('hidden', true);
            $("#round").prop('hidden', true);
            $("#chkroundoff").prop('hidden', true);

            Cash.val("");
            Credit.val("");
            Debit.val("");
            Bank.val("");
            Cheque.val("");
        } else {

            if (BillRoundOffGlobal === true) {
                $("#round").prop('hidden', true);
                $("#chkroundoff").prop('hidden', true);
            } else {
                $("#round").prop('hidden', false);
                $("#chkroundoff").prop('hidden', false);
            }
            $("#tblDispCashPayment").prop('hidden', false);
            $("#borderPaymentScreen").prop('hidden', false);
        }
        TotalCalculation();
    } catch (e) {
        console.log(e);
    }
}


function BillHoldSave() {
    if (HoldValidation()) {
        var DrugInfo = new Array();
        var tblDrugSales = document.getElementById("tblDrugSales");
        var rowtblDrugSales = tblDrugSales.rows.length;
        for (M = 1; M < rowtblDrugSales; M++) {
            var rowDrug = tblDrugSales.rows[M];
            var ObjectDetails = new Object();
            ObjectDetails.PH_CUR_DRUGBRANDNAME = rowDrug.cells[18].innerHTML;
            ObjectDetails.PH_CUR_STOCK_EXPIRYDT = rowDrug.cells[4].innerHTML;
            ObjectDetails.PH_CUR_STOCK_BILLINGPRICE = parseFloat(rowDrug.cells[5].innerHTML);
            ObjectDetails.PH_CUR_STOCK_BATCHNO = rowDrug.cells[3].innerHTML;
            ObjectDetails.DiscountPre = rowDrug.cells[6].getElementsByTagName("input")[0].value;   //SR ticket no 497
            var QtyVlaue = rowDrug.cells[7].getElementsByTagName("input")[0].value;
            if (QtyVlaue !== "")
                ObjectDetails.Qty = parseInt(rowDrug.cells[7].getElementsByTagName("input")[0].value);
            else
                ObjectDetails.Qty = 0;
            ObjectDetails.PH_CUR_STOCK = parseInt(rowDrug.cells[13].innerHTML);
            ObjectDetails.PH_CUR_DRUGCODE = parseInt(rowDrug.cells[1].innerHTML);
            ObjectDetails.PH_ITEM_DRUG_VAT = parseFloat(rowDrug.cells[11].innerHTML);
            ObjectDetails.PH_CUR_STOCK_PURCHCOST = parseFloat(rowDrug.cells[14].innerHTML);
            var Amt = rowDrug.cells[8].innerHTML;
            if (Amt !== "")
                ObjectDetails.Amount = parseFloat(rowDrug.cells[8].innerHTML);
            else
                ObjectDetails.Amount = 0;
            var TaxValue = rowDrug.cells[9].innerHTML;
            if (TaxValue !== "")
                ObjectDetails.Tax = parseFloat(rowDrug.cells[9].innerHTML);
            else
                ObjectDetails.Tax = 0;
            var TotalAmtValue = rowDrug.cells[10].innerHTML;
            if (TotalAmtValue !== "")
                ObjectDetails.TotalAmount = parseFloat(rowDrug.cells[10].innerHTML);
            else
                ObjectDetails.TotalAmount = 0;
            ObjectDetails.ExpiryDt = rowDrug.cells[15].innerHTML;
            DrugInfo.push(ObjectDetails);
        }
        var Amount = $("#txtTotalamt").val();
        if (Amount == "" || Amount == null || Amount == '')
            Amount = 0;
        else
            Amount = parseFloat(Amount);

        var Tax = $("#txtTotalVatmat").val();
        if (Tax == "" || Tax == null || Tax == '')
            Tax = 0;
        else
            Tax = parseFloat(Tax);

        var TotalAmount = $("#txtGrandTotal").val();
        if (TotalAmount == "" || TotalAmount == null || TotalAmount == '')
            TotalAmount = 0;
        else
            TotalAmount = parseFloat(TotalAmount);

        var DiscountType = $("#ddlDiscountType").val();

        var DiscountRate = $("#txtDiscountAmt").val();
        if (DiscountRate == "" || DiscountRate == null || DiscountRate == '')
            DiscountRate = 0;
        else
            DiscountRate = parseFloat(DiscountRate);

        var DueCollected = $("#txtCurrentDue").val();
        if (DueCollected == "" || DueCollected == null || DueCollected == '')
            DueCollected = 0;
        else
            DueCollected = parseFloat(DueCollected);

        var NetCollected = $("#txtNetTotal").val();
        if (NetCollected == "" || NetCollected == null || NetCollected == '')
            NetCollected = 0;
        else
            NetCollected = parseFloat(NetCollected);

        var Roundoff = $("#txtRoundoff").val();
        if (Roundoff == "" || Roundoff == null || Roundoff == '')
            Roundoff = 0;
        else
            Roundoff = parseFloat(Roundoff);

        var Consession = $("#txtDiscountAmt").val();
        if (Consession == "" || Consession == null || Consession == '')
            Consession = 0;
        else
            Consession = parseFloat(Consession);

        var CashReceivedAmt = 0;
        var DebitCardAmt = 0;
        var CreditCardAmt = 0;
        var ThroughBankAmt = 0;
        var ChequeAmt = 0;

        if ($("#txtCashAmt").val().length > 0)
            CashReceivedAmt = parseFloat($("#txtCashAmt").val());
        if ($("#txtDebitCardAmt").val().length > 0)
            DebitCardAmt = parseFloat($("#txtDebitCardAmt").val());
        if ($("#txtCreditCardAmt").val().length > 0)
            CreditCardAmt = parseFloat($("#txtCreditCardAmt").val());
        if ($("#txtBankAmt").val().length > 0)
            ThroughBankAmt = parseFloat($("#txtBankAmt").val());
        if ($("#txtChequeAmt").val().length > 0)
            ChequeAmt = parseFloat($("#txtChequeAmt").val());

        var CreditCardNumber = $("#txtCreditCardNum").val();
        var DebitCardNumber = $("#txtDebitCardNumber").val();
        var ChequeNo = $("#txtChequeNumber").val();
        var BankRefNo = $("#txtBankRefNum").val();
        var month = "0";
        var day = "0";
        var IsIntent = false;
        var chkIntent = document.getElementById("chkIntent").checked;
        if (chkIntent == true) {
            $("#txtPatName").val();
            var patTypes = "Intent";
            IsIntent = true;
            var lblIntentGroup = $('#lblintentGroupSearch').text();
            $("#txtPatName").val(lblIntentGroup);
            $("#txthidPatientName").val(lblIntentGroup);
            $("#lblPatType").text(patTypes);
            group = "Intent";
        }
        else {
            IsIntent = false;
        }

        var sendJsonData = {
            PatinetID: $("#txtSearchPatID").val(),
            Lis_PatFirstName: $("#txtPatName").val(),
            Lis_Sex: $("#txtSex").val(),
            Lis_AgeDays: day,
            Lis_AgeMonth: month,
            Lis_AgeYear: $("#txtYear").val(),
            HIS_RELATION: $("#hidReleation").text(),
            HIS_PHONE: $("#txtPhoneNumber").val(),
            LisAddress: '',
            LIS_RefDRNAME: $("#txtRefDoctor").val(),
            DrugInfos: DrugInfo,
            Amount: Amount,
            Tax: Tax,
            TotalAmount: TotalAmount,
            Roundoff: Roundoff,
            Consession: Consession,
            DiscountType: DiscountType,
            DiscountRate: DiscountRate,
            PendingtoPay: DueCollected,
            NetTotlaAmount: NetCollected,
            CashReceivedAmt: CashReceivedAmt,
            CreditCardAmt: CreditCardAmt,
            DebitCardAmt: DebitCardAmt,
            ThroughBankAmt: ThroughBankAmt,
            ChequeAmt: ChequeAmt,
            CreditCardNumber: CreditCardNumber,
            DebitCardNumber: DebitCardNumber,
            ChequeNo: ChequeNo,
            BankRefNo: BankRefNo,
            IsIntent: IsIntent,
            StoreName: $('#ddlStoreName :selected').text()
        };
        $.ajax({
            url: "/Pharma/Dispense/BillHoldSave",
            type: 'post',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (data) {
                ClearAll();
                window.location.reload(true);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
}
function HoldValidation() {
    var PatientName = document.getElementById('lblPatinetName').value;
    var errors = "";
    if (PatientName == "") {
        errors += "* Please Fill Patient Name.\n";
    }
    var table = document.getElementById("tblDrugSales");
    var tbodyRowCount = table.tBodies[0].rows.length;
    if (tbodyRowCount <= 0) {
        errors += "* Please Select Drugs.\n";
    }
    if (errors.length > 0) {
        alert('One or more errors occurred:\n\n' + errors);
        return false;
    }
    else {
        return true;
    }
}
function GetHoldBillHeader() {
    var StoreName = $("#ddlStoreName option:selected").text();
    $.ajax({
        url: "/Pharma/Dispense/GetHoldBillHeader",
        type: "GET",
        dataType: "json",
        data: {
            StoreName: StoreName
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            $("#tblBillHold tbody").empty();
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var SeqID = response[PCHeader].SeqID;
                    var HoldNumber = response[PCHeader].HoldNumber;
                    var PatientID = response[PCHeader].PatientID;
                    var Name = response[PCHeader].Name;
                    var Gender = response[PCHeader].Gender;
                    var Age = response[PCHeader].Age;
                    var MobileNo = response[PCHeader].MobileNo;
                    var Doctor = response[PCHeader].Doctor;
                    var Realtion = response[PCHeader].Realtion;
                    var CreateDatetime = response[PCHeader].CreateDatetime;
                    var StoreName = response[PCHeader].StoreName;
                    var IsIntent = response[PCHeader].IsIntent;
                    var ClinicID = response[PCHeader].ClinicID;
                    var Pattype = response[PCHeader].Pattype;


                    var GenderImageUrl = '';
                    if (Gender == 'Male')
                        GenderImageUrl = "/images/MALE.png";
                    else if (Gender == 'Female')
                        GenderImageUrl = "/images/FEMALE.png";
                    else if (Gender != 'Male' && 'Female')
                        GenderImageUrl = "/images/OTHERS.png";

                    var Pattype = response[PCHeader].HIS_PatType;
                    var LISPattype = response[PCHeader].LIS_Pattype;
                    var HISCompanyName = response[PCHeader].HIS_CompanyName;
                    if (LISPattype == "0") {
                        LISPattype = "OP"
                    }
                    else if (LISPattype == "1") {
                        LISPattype = "IP"
                    }
                    html += "<tr ><td>" + Sno + "</td>";//0
                    html += "<td style='display:none;'>" + SeqID + "</td>";//1
                    html += "<td>" + PatientID + "</td>";//2
                    html += "<td>" + Name + "</td>";//3
                    html += "<td id='genderCellbillhold' data-gender='" + Gender + "'><img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + Gender + "' /></td>";

                    //html += "<td>" + Gender + "</td>";//4
                    html += "<td>" + Age + "</td>";//5
                    html += "<td>" + Doctor + "</td>";//6
                    html += "<td>" + MobileNo + "</td>";//7
                    html += "<td>" + CreateDatetime + "</td>";//8                   
                    html += "<td style='display:none;'>" + Realtion + "</td>";//9
                    html += "<td style='display:none;'>" + StoreName + "</td>";//10
                    html += "<td style='text-align:center;' ><img src='/images/DELETE-32.png' class='img1' title='Delete' onclick='DeleteDispenseHoldBill(this);'/></td>";//11
                    html += "<td style='display:none;'>" + IsIntent + "</td>";//12
                    html += "<td style='display:none;'>" + ClinicID + "</td>";//13
                    html += "<td style='display:none;'>" + Pattype + "</td>";//14
                    html += "<td style='display:none;'>" + LISPattype + "</td>";//15
                    html += "<td style='display:none;'>" + HISCompanyName + "</td>";//16

                    html += "</tr>";
                }
                $("#tblBillHold tbody").append(html);
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function DeleteDispenseHoldBill(selectedtd) {
    var row = selectedtd.parentNode.parentNode;
    var SeqID = row.cells[1].innerHTML;
    try {
        $.ajax({
            url: "/Pharma/Dispense/DeleteHoldBillHeader",
            type: 'GET',
            dataType: "json",
            data: {
                SeqID: SeqID
            },
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                GetHoldBillHeader();
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    catch (e) { console.log(e); }
}
function OpenHoldBills() {
    GetHoldBillHeader();
    $('#ModelBillHold').modal('show');
    $('#ModelBillHold').find('input').val('');

}
function SelectHoldBillRow(selectedtd) {
    var ClinicId = "";
    var PAttype = "";
    var IPOPtype = "";
    var HISCompanyName = "";
    var selectedrow = selectedtd.context.parentNode;
    var HoldBill = parseFloat(selectedrow.cells[1].innerHTML);
    var IsIntent = selectedrow.cells[12].innerHTML;
    if (selectedrow.cells[3].innerHTML.trim != "") {
        ClinicId = parseFloat(selectedrow.cells[13].innerHTML);
        PAttype = selectedrow.cells[15].innerHTML;
        IPOPtype = selectedrow.cells[14].innerHTML;
        HISCompanyName = selectedrow.cells[16].innerHTML;
    }

    if (IsIntent == "true") {
        document.getElementById("chkIntent").checked = true;
        $('#lblPatientID').text('');
        $('#lblPatinetName').text('');
        $('#lblGender').text('');
        $('#lblMobileNo').text('');
        $('#lblDoctor').text('');
        $('#lblGroupName').attr("hidden", true);
        $('#intentGroupName').attr("hidden", false);
        $('#intentSearch').attr("hidden", false);
        $('#intentGroupNameAdd').attr("hidden", false);
        $('#divPatId').attr("hidden", true);
        $('#divotc').attr("hidden", true);
        $('#intentGroupSearch').val(name);
        $('#lblintentGroupSearch').text(name);
        $('#divPatientDetail').prop("hidden", true);
        $('#trDiscount').prop("hidden", true);
        $('#lblPatientID').prop("hidden", false);

        $("#lblPatType").text('');
        $("#lblPatCompanyId").text('');
        $("#lblPatCompany").text('');
        $("#lblPatInsuranceId").text('');
        $("#lblPatInsurance").text('');
        $("#lblStaffCode").text('');
        $("#lblStaffDept").text('');
        $("#lblIsResponse").text('');
        $("#hidSex").val('');

        $("#hidAge").val('');
        $("#drpPayment").prop("hidden", true);




        $.ajax({
            url: "/Pharma/Dispense/GetHoldBillDetailsBySeqID",
            type: "GET",
            data: {
                SeqID: HoldBill
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response.length > 0) {
                    $("#hidHoldBillId").val(HoldBill);
                    $("#tblDrugSales tbody").empty();
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        var HoldSeqID = response[PCHeader].HoldSeqID;
                        var DrugCode = response[PCHeader].DrugCode;
                        var Batch = response[PCHeader].Batch;
                        var Qty = response[PCHeader].Qty;
                        var DiscountPre = response[PCHeader].DiscountPre;
                        var StoreName = $('#ddlStoreName :selected').text();
                        var chkIntent = document.getElementById("chkIntent").checked;
                        var gstType = $('#lblGst').html();
                        GetCurrentStockByDrugCodeAndBatch(DrugCode, StoreName, Batch, Qty, gstType);
                    }
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
        //$("#ModelBillHold").dialog("close");
        $('#ModelBillHold').modal('hide');
        return false;
    }
    else {
        document.getElementById("chkIntent").checked = false;
        $('#lblGroupName').attr("hidden", true);
        $('#intentGroupName').attr("hidden", true);
        $('#intentSearch').attr("hidden", true);
        $('#intentGroupNameAdd').attr("hidden", true);
        $('#divPatId').attr("hidden", false);
        $('#divotc').attr("hidden", false);
        $('#intentGroupSearch').val('');
        $('#lblintentGroupSearch').text('');
        $("#lblPatientID").text(selectedrow.cells[2].innerHTML);
        var PatientId = $("#lblPatientID").text();
        if (PatientId == "") {
            $.ajax({
                url: "/Pharma/Dispense/GetMaxBillNoForOTC",
                type: "GET",
                data: {
                },
                dataType: "json",
                beforeSend: function () { $("#loading").css("display", "block"); },
                success: function (response) {
                    var billNo = response;
                    var BillNo = 1 + billNo;
                    $('#lblPatientID').text(BillNo);
                    $('#lblPatientID').prop("hidden", true);
                    $("#lblPatType").text("OTC");

                },
                complete: function () { $("#loading").css("display", "none"); }
            });
        }
        var StoreName = selectedrow.cells[10].innerHTML;

        $("#divPatientDetail").prop("hidden", false);
        $("#lblPatientID").text(selectedrow.cells[2].innerHTML);
        $("#hidReleation").text(selectedrow.cells[9].innerHTML);
        $("#lblPatinetName").text(selectedrow.cells[3].innerHTML);
        var relation = $("#hidReleation").text().trim();
        var patientName = "";
        patientName = selectedrow.cells[3].innerHTML;
        if (relation != "") {
            $("#lblPatinetName").text(patientName + " / " + relation);
        }
        else {
            $("#lblPatinetName").text(patientName);
        }
        $("#txtPatName").val(selectedrow.cells[3].innerHTML);
        $("#txthidPatientName").val(selectedrow.cells[3].innerHTML);

        var genderCellbillhold = selectedrow.cells[4];  // Get the cell containing the gender image
        var gender = genderCellbillhold ? genderCellbillhold.getAttribute('data-gender') : null;
        var GenderImageUrl = '';
        if (gender == 'Male')
            GenderImageUrl = "/images/MALE.png";
        else if (gender == 'Female')
            GenderImageUrl = "/images/FEMALE.png";
        else if (gender != 'Male' && 'Female')
            GenderImageUrl = "/images/OTHERS.png";

        $("#lblGender").html("<img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + gender + "' /> ");
        $("#hidSex").val(gender);
        $("#txtSex").val(gender);
        $("#txtYear").val(selectedrow.cells[5].innerHTML);
        $("#lblMobileNo").text(selectedrow.cells[7].innerHTML);
        $("#txtPhoneNumber").val(selectedrow.cells[7].innerHTML);

        $("#lblDoctor").text(selectedrow.cells[6].innerHTML);
        $("#txtRefDoctor").val(selectedrow.cells[6].innerHTML);
        $("#txtSearchPatID").val(selectedrow.cells[2].innerHTML);
        GetPatDeatilsByPatID(ClinicId, PAttype, IPOPtype, HISCompanyName);
        var DiscountPre = $("#txtDisc").val();
        if (DiscountPre !== "")
            DiscountPre = parseFloat($("#txtDisc").val());
        else
            DiscountPre = 0;
        StoreName = $('#ddlStoreName :selected').text();
        $.ajax({
            url: "/Pharma/Dispense/GetBillHoldDeatilsBySeqID",
            type: "GET",
            data: {
                SeqID: HoldBill,
                DiscountPre: DiscountPre,
                StoreName: StoreName
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response.DrugDeatils.length > 0) {
                    $("#hidHoldBillId").val(HoldBill);
                    $("#tblDrugSales tbody").empty();
                    var html = "";
                    for (PCHeader = 0; PCHeader < response.DrugDeatils.length; PCHeader++) {
                        var PH_CUR_DRUGCODE = response.DrugDeatils[PCHeader].PH_CUR_DRUGCODE;
                        var PH_CUR_DRUGBRANDNAME = response.DrugDeatils[PCHeader].PH_CUR_DRUGBRANDNAME;
                        var PH_CUR_STOCK_EXPIRYDT = response.DrugDeatils[PCHeader].PH_CUR_STOCK_EXPIRYDT;
                        var DISPENSE_EXPIRYDT = response.DrugDeatils[PCHeader].DispenseExpiry;
                        var PH_CUR_STOCK_BILLINGPRICE = response.DrugDeatils[PCHeader].PH_CUR_STOCK_BILLINGPRICE;
                        var PH_CUR_STOCK_BATCHNO = response.DrugDeatils[PCHeader].PH_CUR_STOCK_BATCHNO;
                        var PH_CUR_STOCK = response.DrugDeatils[PCHeader].PH_CUR_STOCK;
                        var PH_ITEM_DRUG_VAT = response.DrugDeatils[PCHeader].PH_ITEM_DRUG_VAT;
                        var PH_CUR_STOCKUOM = response.DrugDeatils[PCHeader].PH_CUR_STOCKUOM;
                        var PH_ITEM_HSNCODE = response.DrugDeatils[PCHeader].PH_ITEM_HSNCODE;
                        var PH_CUR_STOCK_PURCHCOST = response.DrugDeatils[PCHeader].PH_CUR_STOCK_PURCHCOST;
                        var ExpiryDt = response.DrugDeatils[PCHeader].ExpiryDt;
                        var PH_ITEM_RACK = response.DrugDeatils[PCHeader].PH_ITEM_RACK;
                        var DiscountAmt = response.DrugDeatils[PCHeader].DiscountAmt;
                        var DiscoutRowAmt = response.DrugDeatils[PCHeader].DiscoutRowAmt;
                        var DiscountTax = parseFloat(response.DrugDeatils[PCHeader].DiscountTax).toFixed(2);

                        var DicountRowTatal = parseFloat(response.DrugDeatils[PCHeader].DicountRowTatal).toFixed(2);

                        var Qty = response.DrugDeatils[PCHeader].Qty;

                        var DiscountPre = response.DrugDeatils[PCHeader].DiscountPre;

                        var Sno = PCHeader + 1;


                        var gstType = $('#lblGst').html();
                        if (gstType == "UnRegistered") {
                            DiscoutRowAmt = DiscoutRowAmt + DiscountTax;
                            DiscountTax = 0;
                        }
                        html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\" data-Batch=\"" + PH_CUR_STOCK_BATCHNO + "\"><td>" + Sno + "</td>";
                        html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";
                        if (PH_ITEM_RACK !== "")
                            html += "<td>" + PH_CUR_DRUGBRANDNAME + " / <span style='color:Red;'>" + PH_ITEM_RACK + "</span></td>";
                        else
                            html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                        html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";
                        html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";
                        html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";
                        if (hasDiscountFeature) {
                            html += "<td><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/>" + DiscountAmt + "</td>";
                        }
                        else {
                            //html += "<td style='display:none;'></td>";
                            html += "<td style='display:none;'><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type='hidden' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/>" + DiscountAmt + "</td>";
                        }
                        html += "<td><input value=" + Qty + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/> " + PH_CUR_STOCK + "</td>";
                        html += "<td  class='AmountCell'>" + DiscoutRowAmt + "</td>";
                        html += "<td class='TaxCell'>" + DiscountTax + "</td>";
                        html += "<td class='TotalAmountCell'>" + DicountRowTatal + "</td>";
                        html += "<td style='display:none;'>" + PH_ITEM_DRUG_VAT + "</td>";
                        html += "<td>";
                        html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' class='img1'>";
                        html += "</td><td style='display:none;'>" + PH_CUR_STOCK + "</td>";
                        html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                        html += "<td style='display:none;'>" + ExpiryDt + "</td>";
                        html += "<td style='display:none;'>" + PH_CUR_STOCKUOM + "</td>";
                        html += "<td style='display:none;'>" + PH_ITEM_HSNCODE + "</td>";
                        html += "<td style='display:none;'>" + PH_CUR_DRUGBRANDNAME + "</td></tr>";
                        $("#tblDrugSales tbody").append(html);
                        $("#txtDrugSearch").val('');
                        html = "";
                    }
                    var DiscountAmt = response.DiscAmt;
                    $("#txtDiscountAmt").val(DiscountAmt);
                    TotalCalculation();

                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
        //$("#ModelBillHold").dialog("close");
        $('#ModelBillHold').modal('hide');
        return false;
    }
}
function onclickUserPin() {
    var StoreName = $('#ddlStoreName :selected').text();

    var StoreCode = $('#ddlStoreName').val();





    $.ajax({
        url: "/Pharma/Dispense/CreateStorePinDeatils?StoreName=" + StoreName + "&StoreCode=" + StoreCode,
        type: 'post',
        contentType: "application/json; charset=utf-8",

        dataType: "json",
        success: function (data) {
            alert('Store Name Pinned Successfully!!');
        },
    });
}

function GetStoreName() {
    $.ajax({
        url: "/Pharma/Invoice/GetStoreName",
        type: "GET",
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    var HIS_PH_STOREMASTER = response[PCHeader].HIS_PH_STOREMASTER;
                    var HIS_PH_STORENAME = response[PCHeader].HIS_PH_STORENAME;
                    $('#ddlStoreName')
                        .append($("<option></option>").val(HIS_PH_STOREMASTER).text(HIS_PH_STORENAME));
                }
                GetClientGstDetailsByStoreName();
                GetDeatilsByUserId();
            }
        }
    });
}
function GetDeatilsByUserId() {
    $.ajax({
        url: "/Pharma/Dispense/GetStorePinDeatilsByUserId",
        type: 'Get',
        contentType: "application/json; charset=utf-8",

        dataType: "json",
        success: function (response) {

            if (response.length > 0) {
                var StoreName = response[0].StoreName;
                var StoreCode = response[0].StoreCode;
                document.getElementById('ddlStoreName').value = StoreCode;
                GetClientGstDetailsByStoreName();
                GetExpiryNotification();
            }
            else {
                GetClientGstDetailsByStoreName();
                GetExpiryNotification();
            }

        },
    });
}
function OnChangeSearchPhone() {
    var search = $("#txtSearch").val();
    var StoreName = $('#ddlStoreName :selected').text();
    GetPatDeatilsBySearch(search, StoreName);
}
function GetPatDeatilsBySearch(search, StoreName) {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    $.ajax({
        url: "/Pharma/Dispense/GetPatDeatilsBySearch",
        type: "GET",
        data: {
            search: search,
            StoreName: StoreName,
        },
        dataType: "json",
        success: function (response) {

            $("#tblOtcDetail tbody").empty();
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                for (i = 0; i < response.length; i++) {
                    Sno = PCHeader + 1;
                    var PH_CSH_BILLNO = response[i].PH_CSH_BILLNO;
                    var PH_CSH_PATID = response[i].PH_CSH_PATID;
                    var PH_CSH_PATNAME = response[i].PH_CSH_PATNAME;
                    var PH_CSH_PATSEX = response[i].PH_CSH_PATSEX;
                    var PH_CSH_PHONE = response[i].PH_CSH_PHONE;
                    var PH_CSH_PATTYPE = response[i].PH_CSH_PATTYPE;
                    var StoreName = response[i].StoreName;
                    var PH_REF_DOCTOR = response[i].PH_REF_DOCTOR;
                    var PH_CSH_Relation = response[i].PH_CSH_Relation;
                    var Age = response[i].Age;

                    var GenderImageUrl = '';
                    if (PH_CSH_PATSEX == 'Male')
                        GenderImageUrl = "/images/MALE.png";
                    else if (PH_CSH_PATSEX == 'Female')
                        GenderImageUrl = "/images/FEMALE.png";
                    else if (PH_CSH_PATSEX != 'Male' && 'Female')
                        GenderImageUrl = "/images/OTHERS.png";



                    html += "<tr onCLick='GetOtcPatientDetail(this);' ><><td style='display:none;'>" + PH_CSH_BILLNO + "</td>";
                    html += "<td style='display:none;' >" + PH_CSH_PATID + "</td>";
                    html += "<td >" + PH_CSH_PATNAME + "</td>";
                    html += "<td id='genderCell' data-gender='" + PH_CSH_PATSEX + "'><img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + PH_CSH_PATSEX + "' /></td>";
                    html += "<td>" + Age + "</td>";
                    html += "<td>" + PH_CSH_PHONE + "</td>";
                    html += "<td>" + PH_REF_DOCTOR + "</td>";
                    html += "<td>" + StoreName + "</td>";
                    html += "<td>" + PH_CSH_PATTYPE + "</td>";
                    html += "<td style='display:none;' >" + PH_CSH_Relation + "</td>";
                    html += "</tr>";
                }
                $("#tblOtcDetail tbody").append(html);
            }
        },
    });
    return false;
}
function GotoLogin() {
    try {
        window.location.href = "/Login/Login";
    }
    catch (e) {
    }
}
function GetTreatmentHeaderByPatientID(PatientID) {

    $.ajax({
        url: "/Pharma/Dispense/GetTreatmentHeaderByPatientID",
        type: "GET",
        data: {
            PatientID: PatientID
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                var html = "";
                $("#tblTreatment tbody").empty();
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    var SeqID = response[PCHeader].SeqID;
                    var PatientID = response[PCHeader].PatientID;
                    var CreateDate = response[PCHeader].CreateDate;
                    var DoctorName = response[PCHeader].DoctorName;
                    html += "<tr>";
                    html += "<td><input type='image' class='img' style='width:32px' src='" + rootUrl + "/Images/Details_Open.png' onclick='javascript:return CheckTreatmentClick(this)'></td>";
                    html += "<td style='display:none;'>" + SeqID + "</td>";
                    html += "<td>" + PatientID + "</td>";
                    html += "<td>" + CreateDate + "</td>";
                    html += "<td>" + DoctorName + "</td>";
                    html += "<td><button type='button' class='btn btn-outline-primary' onclick='return OnSelectPrescription(this)'>Select</button></td>";
                    $("#tblTreatment tbody").append(html);
                    html = "";
                }
                $("#ModalTreatment").modal('show');
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function CheckTreatmentClick(SelectedRow) {
    var row = SelectedRow.parentNode.parentNode;
    var myrow = SelectedRow.parentNode.parentNode;
    var rowIndex = row.rowIndex - 1;
    var PSeqID = row.cells[1].innerHTML;

    var className = myrow.cells[0].getElementsByTagName("input")[0].className;
    if (className === "img_close") {
        var imgUrl = rootUrl + "/Images/Details_Open.png";
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('src', imgUrl);
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('class', 'img_open');
        $('#tblTreatment > tbody > tr').eq(rowIndex).next().remove();
    }
    else {
        var imgUrl = rootUrl + "/Images/Details_Close.png";
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('src', imgUrl);
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('class', 'img_close');

        var arg = parseFloat(PSeqID);
        $.ajax({
            url: "/Pharma/Dispense/GetPatientDrugDeatilsBySeqID/?PHSeqID=" + arg + "",
            type: 'Get',
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                var html = "<table id='myTable1' class='table'>";
                html += "<tr>";
                html += "<thead><th>Brand Name</th><th>Frequency</th><th>Duration</th><th>Remarks</th>";
                html += "</thead>";
                html += "</tr>";
                for (SymCount = 0; SymCount < response.length; SymCount++) {
                    var DrugCode = response[SymCount].DrugCode;
                    var DrugName = response[SymCount].DrugName;
                    var Frequency = response[SymCount].Frequency;
                    var Duration = response[SymCount].Duration;
                    var Remarks = response[SymCount].Remarks;
                    html += "<tr>";
                    html += "<td>" + DrugName + "</td>";
                    html += "<td>" + Frequency + "</td>";
                    html += "<td>" + Duration + "</td>";
                    html += "<td>" + Remarks + "</td>";
                    html += "</tr>";
                }
                html += "</table></br>";
                var newRow = $('<tr><td></td><td colspan="5">' + html + '</td></tr>');
                $('#tblTreatment > tbody > tr').eq(rowIndex).after(newRow);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    return false;
}
function OnSelectPrescription(selectedrow) {
    var row = selectedrow.parentNode.parentNode;
    var dtlSeqID = parseFloat(row.cells[1].innerHTML);
    var arg = parseFloat(dtlSeqID);
    $.ajax({
        url: "/Pharma/Dispense/GetPatientDrugDeatilsBySeqID/?PHSeqID=" + arg + "",
        type: 'Get',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            for (SymCount = 0; SymCount < response.length; SymCount++) {
                var DrugCode = parseInt(response[SymCount].DrugCode);
                var StoreName = $('#ddlStoreName :selected').text();
                var gst = $('#lblGst').html();
                GetTreatmentDrugCode(DrugCode, StoreName, gst);
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
}
function GetTreatmentDrugCode(DrugCode, StoreName, gst) {
    var isSalesRetrun = false;
    if ($("#chkSalesRetun").is(':checked')) {
        isSalesRetrun = true;
    }
    $.ajax({
        url: "/Pharma/Dispense/GetCurrentStockByDrugCode",
        type: "GET",
        data: {
            DrugCode: DrugCode,
            StoreName: StoreName,
            GstType: gst,
            isSalesRetrun: isSalesRetrun
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                var html = "";
                var table = document.getElementById("tblDrugSales");
                var tbodyRowCount = table.tBodies[0].rows.length;
                if (response.length <= 1) {
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        var PH_CUR_DRUGCODE = response[PCHeader].PH_CUR_DRUGCODE;
                        var PH_CUR_DRUGBRANDNAME = response[PCHeader].PH_CUR_DRUGBRANDNAME;
                        var PH_CUR_STOCK_EXPIRYDT = response[PCHeader].PH_CUR_STOCK_EXPIRYDT;
                        var DISPENSE_EXPIRYDT = response[PCHeader].DispenseExpiry;
                        //Date checked in Store Procedure -Habib 07/07/21
                        //if (PH_CUR_STOCK_EXPIRYDT != "") {
                        //    var getpurchase = GetDispnesePurchaseExpiry(DISPENSE_EXPIRYDT);
                        //    if (getpurchase == false) {
                        //        alert("Cannot Dispense Expired Drug");
                        //        $('#txtDrugSearch').val('');
                        //        return false;
                        //    }
                        //}
                        var PH_CUR_STOCK_BILLINGPRICE = response[PCHeader].PH_CUR_STOCK_BILLINGPRICE;
                        var PH_CUR_STOCK_BATCHNO = response[PCHeader].PH_CUR_STOCK_BATCHNO;
                        var PH_CUR_STOCK = response[PCHeader].PH_CUR_STOCK;

                        var PH_ITEM_DRUG_VAT = response[PCHeader].PH_ITEM_DRUG_VAT;
                        var PH_CUR_STOCKUOM = response[PCHeader].PH_CUR_STOCKUOM;
                        var PH_ITEM_HSNCODE = response[PCHeader].PH_ITEM_HSNCODE;
                        var PH_CUR_STOCK_PURCHCOST = response[PCHeader].PH_CUR_STOCK_PURCHCOST;
                        var ExpiryDt = response[PCHeader].ExpiryDt;
                        var PH_ITEM_RACK = response[PCHeader].PH_ITEM_RACK;
                        var Sno = tbodyRowCount + 1;
                        var $tr = $('#tblDrugSales tr[data-id="' + PH_CUR_DRUGCODE + '"]');
                        var chkIntent = document.getElementById("chkIntent").checked;
                        if ($tr.length === 0) {
                            var DiscountPre = $("#txtDisc").val();
                            if (DiscountPre !== "")
                                DiscountPre = parseFloat($("#txtDisc").val());
                            else
                                DiscountPre = 0;
                            if (chkIntent == true) {
                                html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\" data-Batch=\"" + PH_CUR_STOCK_BATCHNO + "\"><td>" + Sno + "</td>"; //0
                                html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>"; //1
                                if (PH_ITEM_RACK !== "")
                                    html += "<td>" + PH_CUR_DRUGBRANDNAME + " / <span style='color:Red;'>" + PH_ITEM_RACK + "</span></td>"; //2
                                else
                                    html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>"; //2
                                html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>"; //3
                                html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>"; //4
                                //html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td>"; //5
                                html += "<td>" + PH_CUR_STOCK_PURCHCOST + "</td>"; //5
                                html += "<td><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>"; //6
                                html += "<td><input value=''style='height:28px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/> " + PH_CUR_STOCK + "</td>"; //7
                                html += "<td  class='AmountCell'></td>"; //8
                                html += "<td class='TaxCell'></td>"; //9
                                html += "<td class='TotalAmountCell'></td>"; //10
                                html += "<td style='display:none;'>" + PH_ITEM_DRUG_VAT + "</td>"; //11
                                html += "<td>";
                                html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' class='img1'>";
                                html += "</td>";//12
                                html += "<td style='display:none;'>" + PH_CUR_STOCK + "</td>";//13
                                html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";//14
                                html += "<td style='display:none;'>" + ExpiryDt + "</td>";//15
                                html += "<td style='display:none;'>" + PH_CUR_STOCKUOM + "</td>";//16
                                html += "<td style='display:none;'>" + PH_ITEM_HSNCODE + "</td>";//17
                                html += "<td style='display:none;'>" + PH_CUR_DRUGBRANDNAME + "</td></tr>";//18
                            }
                            else {
                                html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\" data-Batch=\"" + PH_CUR_STOCK_BATCHNO + "\"><td>" + Sno + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";
                                if (PH_ITEM_RACK !== "")
                                    html += "<td>" + PH_CUR_DRUGBRANDNAME + " / <span style='color:Red;'>" + PH_ITEM_RACK + "</span></td>";
                                else
                                    html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                                html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";
                                html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";
                                html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";
                                html += "<td><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";
                                html += "<td><input value='' style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/> " + PH_CUR_STOCK + "</td>";
                                html += "<td  class='AmountCell'></td>";
                                html += "<td class='TaxCell'></td>";
                                html += "<td class='TotalAmountCell'></td>";
                                html += "<td style='display:none;'>" + PH_ITEM_DRUG_VAT + "</td>";
                                html += "<td style='text-align: center;'>";
                                html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' class='img1'>";
                                html += "</td><td style='display:none;'>" + PH_CUR_STOCK + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                                html += "<td style='display:none;'>" + ExpiryDt + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_STOCKUOM + "</td>";
                                html += "<td style='display:none;'>" + PH_ITEM_HSNCODE + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_DRUGBRANDNAME + "</td></tr>";
                            }
                            $("#tblDrugSales tbody").append(html);
                            $("#tblDrugSales").find("input[type='text']").last().focus();
                            $("#txtDrugSearch").val('');
                            html = "";
                        }
                    }
                }
                else {
                    var BatchNoDropdown = "";
                    ($.map(response, function (item) {
                        BatchNoDropdown += ("<option value=" + item.PH_CUR_STOCK_BATCHNO + "> Batch-" + item.PH_CUR_STOCK_BATCHNO + "- EXP-" + item.PH_CUR_STOCK_EXPIRYDT + " -QTY-" + item.PH_CUR_STOCK + "</option>");//.val(item.Batchno).html(item.Batchno)
                    }));
                    var table = document.getElementById("tblDrugSales");
                    var tbodyRowCount = table.tBodies[0].rows.length;
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        var Sno = tbodyRowCount + 1;
                        if (PCHeader == 0) {
                            var PH_CUR_DRUGCODE = response[PCHeader].PH_CUR_DRUGCODE;
                            var PH_CUR_DRUGBRANDNAME = response[PCHeader].PH_CUR_DRUGBRANDNAME;
                            var PH_ITEM_DRUG_VAT = response[PCHeader].PH_ITEM_DRUG_VAT;
                            var PH_CUR_STOCK_BATCHNO = response[PCHeader].PH_CUR_STOCK_BATCHNO;
                            var PH_CUR_STOCK_EXPIRYDT = response[PCHeader].PH_CUR_STOCK_EXPIRYDT;
                            var PH_CUR_STOCK_BILLINGPRICE = response[PCHeader].PH_CUR_STOCK_BILLINGPRICE;
                            var PH_CUR_STOCK = response[PCHeader].PH_CUR_STOCK;
                            var PH_ITEM_DRUG_VAT = response[PCHeader].PH_ITEM_DRUG_VAT;
                            var PH_CUR_STOCKUOM = response[PCHeader].PH_CUR_STOCKUOM;
                            var PH_ITEM_HSNCODE = response[PCHeader].PH_ITEM_HSNCODE;
                            var PH_CUR_STOCK_PURCHCOST = response[PCHeader].PH_CUR_STOCK_PURCHCOST;
                            var ExpiryDt = response[PCHeader].ExpiryDt;
                            var PH_ITEM_RACK = response[PCHeader].PH_ITEM_RACK;
                            var Sno = tbodyRowCount + 1;
                            var $tr = $('#tblDrugSales tr[data-id="' + PH_CUR_DRUGCODE + '"]');

                            var DiscountPre = $("#txtDisc").val();
                            if (DiscountPre !== "")
                                DiscountPre = parseFloat($("#txtDisc").val());
                            else
                                DiscountPre = 0;

                            html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\" ><td>" + Sno + "</td>";//0
                            html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";//1
                            if (PH_ITEM_RACK !== "")
                                html += "<td>" + PH_CUR_DRUGBRANDNAME + " / <span style='color:Red;'>" + PH_ITEM_RACK + "</span></td>";
                            else
                                html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                            //html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";//2
                            html += "<td><select id='ddlbatch" + Sno + "' class='m-wrap large' multiple='multiple' style='font-size:14px;width: 250px !important'  onchange='return getBatchValue(this)'>" + BatchNoDropdown + "</select></td>";//3

                            html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";
                            html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";
                            html += "<td><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";
                            html += "<td><input value='' style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/> " + PH_CUR_STOCK + "</td>";
                            html += "<td  class='AmountCell'></td>";
                            html += "<td class='TaxCell'></td>";
                            html += "<td class='TotalAmountCell'></td>";
                            html += "<td style='display:none;'>" + PH_ITEM_DRUG_VAT + "</td>";
                            html += "<td>";
                            html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' class='img1'>";
                            html += "</td><td style='display:none;'>" + PH_CUR_STOCK + "</td>";
                            html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                            html += "<td style='display:none;'>" + ExpiryDt + "</td>";
                            html += "<td style='display:none;'>" + PH_CUR_STOCKUOM + "</td>";
                            html += "<td style='display:none;'>" + PH_ITEM_HSNCODE + "</td>";
                            html += "<td style='display:none;'>" + PH_CUR_DRUGBRANDNAME + "</td></tr>";

                            //html += "<td></td>";//4
                            //html += "<td></td>";//5
                            //html += "<td><input value='' style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";//6
                            //html += "<td  class='AmountCell'></td>";//7
                            //html += "<td class='TaxCell'></td>";//8
                            //html += "<td class='TotalAmountCell'></td>";//9
                            //html += "<td style='display:none;'>" + PH_ITEM_DRUG_VAT + "</td>";//10
                            //html += "<td style='text-align: center;'>";//11
                            //html += "<img src='" + rootUrl + "/Images/Delete(2).png'  onclick='return DeleteOrdersRow(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";
                            //html += "<td style='display:none;'></td>";//12
                            //html += "<td style='display:none;'></td>";//13
                            //html += "<td style='display:none;'></td>";//14
                            //html += "<td style='display:none;'></td>";//15
                            //html += "<td style='display:none;'></td>";//16
                            //html += "<td style='display:none;'></td>";//17
                            //html += "</tr>";
                            $("#tblDrugSales tbody").append(html);
                            html = "";
                        }
                    }
                }
                $("#ModalTreatment").modal('hide');
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
}
function getBatchValue(selectedrow) {
    var myrow = selectedrow.parentNode.parentNode;
    var DrugCode = parseInt(myrow.cells[1].innerHTML);
    var batchno = myrow.cells[3].getElementsByTagName("select")[0].value;
    var StoreName = $('#ddlStoreName :selected').text();
    var gstType = $('#lblGst').html();

    $.ajax({
        url: "/Pharma/Dispense/GetCurrentStockByDrugCodeAndBatch",
        type: "GET",
        data: {
            DrugCode: DrugCode,
            StoreName: StoreName,
            Batch: batchno,
            GstType: gstType,
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                var html = "";
                var table = document.getElementById("tblDrugSales");
                var tbodyRowCount = table.tBodies[0].rows.length;
                if (response.length <= 1) {
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        var PH_CUR_DRUGCODE = response[PCHeader].PH_CUR_DRUGCODE;
                        var PH_CUR_DRUGBRANDNAME = response[PCHeader].PH_CUR_DRUGBRANDNAME;
                        var PH_CUR_STOCK_EXPIRYDT = response[PCHeader].PH_CUR_STOCK_EXPIRYDT;
                        var PH_CUR_STOCK_BILLINGPRICE = response[PCHeader].PH_CUR_STOCK_BILLINGPRICE;
                        var PH_CUR_STOCK_BATCHNO = response[PCHeader].PH_CUR_STOCK_BATCHNO;
                        var PH_CUR_STOCK = response[PCHeader].PH_CUR_STOCK;
                        var PH_ITEM_DRUG_VAT = response[PCHeader].PH_ITEM_DRUG_VAT;
                        var PH_CUR_STOCKUOM = response[PCHeader].PH_CUR_STOCKUOM;
                        var PH_ITEM_HSNCODE = response[PCHeader].PH_ITEM_HSNCODE;
                        var PH_CUR_STOCK_PURCHCOST = response[PCHeader].PH_CUR_STOCK_PURCHCOST;
                        var ExpiryDt = response[PCHeader].ExpiryDt;
                        var DISPENSE_EXPIRYDT = response[PCHeader].DispenseExpiry;
                        //Date checked in Store Procedure -Habib 07/07/21
                        //if (PH_CUR_STOCK_EXPIRYDT != "") {
                        //    var getpurchase = GetDispnesePurchaseExpiry(DISPENSE_EXPIRYDT);
                        //    if (getpurchase == false) {
                        //        alert("Cannot Dispense Expired Drug");
                        //        $('#txtDrugSearch').val('');
                        //        return false;
                        //    }
                        //}
                        var PH_ITEM_RACK = response[PCHeader].PH_ITEM_RACK;
                        var DiscountPre = $("#txtDisc").val();
                        if (DiscountPre !== "")
                            DiscountPre = parseFloat($("#txtDisc").val());
                        else
                            DiscountPre = 0;

                        var Sno = tbodyRowCount + 1;
                        myrow.cells[3].innerHTML = "";
                        myrow.cells[3].innerHTML = "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";
                        myrow.cells[4].innerHTML = "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";
                        myrow.cells[5].innerHTML = "<td>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                        myrow.cells[6].innerHTML = "";
                        myrow.cells[6].innerHTML = "<td><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";
                        //myrow.cells[6].innerHTML = "<td><input value='' style='height:28px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/> " + PH_CUR_STOCK + "</td>";
                        myrow.cells[13].innerHTML = "<td style='display:none;'>" + PH_CUR_STOCK + "</td>";
                        myrow.cells[14].innerHTML = "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                        myrow.cells[15].innerHTML = "<td style='display:none;'>" + ExpiryDt + "</td>";
                        myrow.cells[16].innerHTML = "<td style='display:none;'>" + PH_CUR_STOCKUOM + "</td>";
                        myrow.cells[17].innerHTML = "<td style='display:none;'>" + PH_ITEM_HSNCODE + "</td>";
                        myrow.cells[18].innerHTML = "<td style='display:none;'>" + PH_CUR_DRUGBRANDNAME + "</td>";

                        //html += "<td><input value=''style='height:28px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/> " + PH_CUR_STOCK + "</td>"; //7
                        //html += "<td  class='AmountCell'></td>"; //8
                        //html += "<td class='TaxCell'></td>"; //9
                        //html += "<td class='TotalAmountCell'></td>"; //10
                        //html += "<td style='display:none;'>" + PH_ITEM_DRUG_VAT + "</td>"; //11
                        //html += "<td style='text-align: center;'>";
                        //html += "<img src='" + rootUrl + "/Images/Delete(2).png'  onclick='return DeleteOrdersRow(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'>";
                        //html += "</td>";//12
                        //html += "<td style='display:none;'>" + PH_CUR_STOCK + "</td>";//13
                        //html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";//14
                        //html += "<td style='display:none;'>" + ExpiryDt + "</td>";//15
                        //html += "<td style='display:none;'>" + PH_CUR_STOCKUOM + "</td>";//16
                        //html += "<td style='display:none;'>" + PH_ITEM_HSNCODE + "</td>";//17
                        //html += "<td style='display:none;'>" + PH_CUR_DRUGBRANDNAME + "</td></tr>";//18
                    }
                }
            }
            else {
                alert("Cannot Dispense Expired Drug");
                $('#txtDrugSearch').val('');
                return false;
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function GetClientGstDetails() {
    $.ajax({
        url: rootUrl + "/api/ClientMaster/GetClientDetailsByHospitalId",
        type: 'Get',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            if (response.length > 0) {
                var gst = response[0].GstRequired;
                var DiscountPre = response[0].DiscountPre;
                $('#lblGst').html(gst);
                $('#txtDisc').val(DiscountPre);
            }
        }
    })
}




// Declare a global variable to store the BillRoundOff value
var BillRoundOffGlobal = false;

function GetClientGstDetailsByStoreName() {
    var StoreName = $("#ddlStoreName option:selected").text();
    $.ajax({
        url: rootUrl + "/api/ClientMaster/GetWarehouseDeatilsByStoreName",
        type: 'GET',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: {
            StoreName: StoreName,
        },
        async: false,
        success: function (response) {
            if (response.length > 0) {
                var gst = response[0].GstRequired;
                var DiscountPre = response[0].DiscountPre;
                BillRoundOffGlobal = response[0].BillRoundOff;

                $('#lblGst').html(gst);
                $('#txtDisc').val(DiscountPre);

            }

            OnPaymentModeChange();
        }
    });
}

function GetCurrentStockBatchByDrugCodeAndBatch(DrugCode, StoreName, Btach, Qty, GstType) {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    var isSalesRetrun = false;
    if ($("#chkSalesRetun").is(':checked')) {
        isSalesRetrun = true;
    }
    $.ajax({
        url: "/Pharma/Dispense/GetCurrentStockByDrugCodeAndBatch",
        type: "GET",
        data: {
            DrugCode: DrugCode,
            StoreName: StoreName,
            Batch: Btach,
            GstType: GstType,
            isSalesRetrun: isSalesRetrun
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            var gst = $('#lblGst').html();
            if (response.length > 0) {
                var html = "";
                var table = document.getElementById("tblDrugSales");
                var tbodyRowCount = table.tBodies[0].rows.length;
                var DiscountPre = $("#txtDisc").val();
                if (DiscountPre !== "")
                    DiscountPre = parseFloat($("#txtDisc").val());
                else
                    DiscountPre = 0;
                if (response.length <= 1) {
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        var PH_CUR_DRUGCODE = response[PCHeader].PH_CUR_DRUGCODE;
                        var PH_CUR_DRUGBRANDNAME = response[PCHeader].PH_CUR_DRUGBRANDNAME;
                        var PH_CUR_STOCK_EXPIRYDT = response[PCHeader].PH_CUR_STOCK_EXPIRYDT;
                        var PH_CUR_STOCK_BILLINGPRICE = response[PCHeader].PH_CUR_STOCK_BILLINGPRICE;
                        var PH_CUR_STOCK_BATCHNO = response[PCHeader].PH_CUR_STOCK_BATCHNO;
                        var PH_CUR_STOCK = response[PCHeader].PH_CUR_STOCK;
                        var PH_ITEM_DRUG_VAT = response[PCHeader].PH_ITEM_DRUG_VAT;
                        var PH_CUR_STOCKUOM = response[PCHeader].PH_CUR_STOCKUOM;
                        var PH_ITEM_HSNCODE = response[PCHeader].PH_ITEM_HSNCODE;
                        var PH_CUR_STOCK_PURCHCOST = response[PCHeader].PH_CUR_STOCK_PURCHCOST;
                        var ExpiryDt = response[PCHeader].ExpiryDt;
                        var DISPENSE_EXPIRYDT = response[PCHeader].DispenseExpiry;
                        var PH_ITEM_RACK = response[PCHeader].PH_ITEM_RACK;
                        //Date checked in Store Procedure - Habib 07/07/21
                        //if (PH_CUR_STOCK_EXPIRYDT != "") {
                        //    var getpurchase = GetDispnesePurchaseExpiry(DISPENSE_EXPIRYDT);
                        //    if (getpurchase == false) {
                        //        alert("Cannot Dispense Expired Drug");
                        //        $('#txtDrugSearch').val('');
                        //        return false;
                        //    }
                        //}
                        var Qty = "";
                        //if (gst == "Registered") {
                        //    var amount = parseFloat(Qty * PH_CUR_STOCK_BILLINGPRICE).toFixed(2);
                        //    var Tax = parseFloat(PH_ITEM_DRUG_VAT).toFixed(2);
                        //    var vatamt = parseFloat((amount * Tax) / 100).toFixed(2);
                        //    var total = parseFloat(amount) + parseFloat(vatamt);
                        //    total = total.toFixed(2);
                        //}

                        //else {
                        //    var amount = parseFloat(Qty * PH_CUR_STOCK_BILLINGPRICE).toFixed(2);
                        //    var Tax = "";
                        //    var vatamt = 0;
                        //    var total = parseFloat(amount);
                        //    total = total.toFixed(2);
                        //}

                        var Sno = tbodyRowCount + 1;
                        var chkIntent = document.getElementById("chkIntent").checked;
                        var $tr = $('#tblDrugSales tr[data-id="' + PH_CUR_DRUGCODE + '"]');
                        if ($tr.length === 0) {
                            if (chkIntent == true) {
                                html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\" data-Batch=\"" + PH_CUR_STOCK_BATCHNO + "\"><td>" + Sno + "</td>";//0
                                html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";//1
                                if (PH_ITEM_RACK !== "")
                                    html += "<td>" + PH_CUR_DRUGBRANDNAME + " / <span style='color:Red;'>" + PH_ITEM_RACK + "</span></td>";
                                else
                                    html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";//2
                                html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";//3
                                html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";//4
                                //html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";
                                html += "<td>" + PH_CUR_STOCK_PURCHCOST + "</td>";//5
                                if (hasDiscountFeature) {
                                    html += "<td><input value=" + 0 + " disabled style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";
                                }
                                else {
                                    html += `<td style="display: none;"><input type="hidden" value="${0}" /></td>`;
                                }
                                
                                html += "<td><input value=''style='height:28px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/> " + PH_CUR_STOCK + "</td>";//6
                                html += "<td  class='AmountCell'></td>";//7
                                html += "<td class='TaxCell'></td>";//8
                                html += "<td class='TotalAmountCell'></td>";//9
                                html += "<td style='display:none;'>" + PH_ITEM_DRUG_VAT + "</td>";//10
                                html += "<td>";//11
                                html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' class='img1'>";
                                html += "</td><td style='display:none;'>" + PH_CUR_STOCK + "</td>";//12
                                html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                                html += "<td style='display:none;'>" + ExpiryDt + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_STOCKUOM + "</td>";
                                html += "<td style='display:none;'>" + PH_ITEM_HSNCODE + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_DRUGBRANDNAME + "</td></tr>";
                                $("#tblDrugSales tbody").append(html);
                                $("#tblDrugSales").find("input[type='text']").last().focus();
                                $("#txtDrugSearch").val('');
                                html = "";
                            }
                            else {
                                html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\" data-Batch=\"" + PH_CUR_STOCK_BATCHNO + "\"><td>" + Sno + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";
                                if (PH_ITEM_RACK !== "")
                                    html += "<td>" + PH_CUR_DRUGBRANDNAME + " / <span style='color:Red;'>" + PH_ITEM_RACK + "</span></td>";
                                else
                                    html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                                html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";
                                html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";
                                html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";
                                //html += "<td><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";
                                if (hasDiscountFeature) {
                                    html += "<td><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";
                                } else {
                                    html += `<td style="display: none;">
                                       <input type="hidden" value="${DiscountPre}" /></td>`;
                                }
                                html += "<td><input style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' value='" + Qty + "' onkeypress='return isNumberKey(event)'> " + PH_CUR_STOCK + "</td></td>";
                                html += "<td  class='AmountCell'></td>";
                                html += "<td class='TaxCell'></td>";
                                html += "<td class='TotalAmountCell'></td>";
                                html += "<td style='display:none;'>" + PH_ITEM_DRUG_VAT + "</td>";
                                html += "<td>";
                                html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' class='img1'>";
                                html += "</td><td style='display:none;'>" + PH_CUR_STOCK + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                                html += "<td style='display:none;'>" + ExpiryDt + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_STOCKUOM + "</td>";
                                html += "<td style='display:none;'>" + PH_ITEM_HSNCODE + "</td>";
                                html += "<td style='display:none;'>" + PH_CUR_DRUGBRANDNAME + "</td></tr>";
                                $("#tblDrugSales tbody").append(html);
                                $("#tblDrugSales").find("input[type='text']").last().focus();
                                $("#txtDrugSearch").val('');
                                html = "";
                            }


                        }
                        else {
                            var $tr = $('#tblDrugSales tr[data-Batch="' + PH_CUR_STOCK_BATCHNO + '"]');
                            if ($tr.length === 0) {
                                if (chkIntent == true) {
                                    html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\" data-Batch=\"" + PH_CUR_STOCK_BATCHNO + "\"><td>" + Sno + "</td>";
                                    html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";
                                    if (PH_ITEM_RACK !== "")
                                        html += "<td>" + PH_CUR_DRUGBRANDNAME + " / <span style='color:Red;'>" + PH_ITEM_RACK + "</span></td>";
                                    else
                                        html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                                    html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";
                                    html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";
                                    //html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";
                                    html += "<td>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                                    //html += "<td><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";
                                    if (hasDiscountFeature) {
                                        html += "<td><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";
                                    } else {
                                        html += `<td style="display: none;">
                                       <input type="hidden" value="${DiscountPre}" /></td>`;
                                    }
                                    html += "<td><input value=''style='height:28px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/> " + PH_CUR_STOCK + "</td>";
                                    html += "<td  class='AmountCell'></td>";
                                    html += "<td class='TaxCell'></td>";
                                    html += "<td class='TotalAmountCell'></td>";
                                    html += "<td style='display:none;'>" + PH_ITEM_DRUG_VAT + "</td>";
                                    html += "<td>";
                                    html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' class='img1'>";
                                    html += "</td><td style='display:none;'>" + PH_CUR_STOCK + "</td>";
                                    html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                                    html += "<td style='display:none;'>" + ExpiryDt + "</td>";
                                    html += "<td style='display:none;'>" + PH_CUR_STOCKUOM + "</td>";
                                    html += "<td style='display:none;'>" + PH_ITEM_HSNCODE + "</td>";
                                    html += "<td style='display:none;'>" + PH_CUR_DRUGBRANDNAME + "</td></tr>";
                                    $("#tblDrugSales tbody").append(html);
                                    $("#tblDrugSales").find("input[type='text']").last().focus();
                                    $("#txtDrugSearch").val('');
                                    html = "";
                                }
                                else {
                                    html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\" data-Batch=\"" + PH_CUR_STOCK_BATCHNO + "\"><td>" + Sno + "</td>";
                                    html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";
                                    if (PH_ITEM_RACK !== "")
                                        html += "<td>" + PH_CUR_DRUGBRANDNAME + " / <span style='color:Red;'>" + PH_ITEM_RACK + "</span></td>";
                                    else
                                        html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                                    html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";
                                    html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";
                                    html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";
                                    //html += "<td><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";
                                    if (hasDiscountFeature) {
                                        html += "<td><input value=" + DiscountPre + " style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'/></td>";
                                    } else {
                                        html += `<td style="display: none;">
                                       <input type="hidden" value="${DiscountPre}" /></td>`;
                                    }
                                    html += "<td><input style='height:25px;width:50px;text-align: right;margin-top:5px;' type=\"Text\" onchange='QtyValu(this)' value='" + Qty + "' onkeypress='return isNumberKey(event)'> " + PH_CUR_STOCK + "</td></td>";
                                    html += "<td  class='AmountCell'></td>";
                                    html += "<td class='TaxCell'></td>";
                                    html += "<td class='TotalAmountCell'></td>";
                                    html += "<td style='display:none;'>" + PH_ITEM_DRUG_VAT + "</td>";
                                    html += "<td>";
                                    html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' class='img1'>";
                                    html += "</td><td style='display:none;'>" + PH_CUR_STOCK + "</td>";
                                    html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                                    html += "<td style='display:none;'>" + ExpiryDt + "</td>";
                                    html += "<td style='display:none;'>" + PH_CUR_STOCKUOM + "</td>";
                                    html += "<td style='display:none;'>" + PH_ITEM_HSNCODE + "</td>";
                                    html += "<td style='display:none;'>" + PH_CUR_DRUGBRANDNAME + "</td></tr>";
                                    $("#tblDrugSales tbody").append(html);
                                    $("#tblDrugSales").find("input[type='text']").last().focus();
                                    $("#txtDrugSearch").val('');
                                    html = "";
                                }

                            }
                            else {
                                alert("Already Drug and Batch Added");
                            }
                        }
                        TotalCalculation();
                        // TotalDiscountCalculation();
                        //$("#txtDrugSearch").focus();
                    }
                }
            }
            else {
                alert("Cannot Dispense Expired Drug");
                $('#txtDrugSearch').val('');
                return false;
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function GetDispnesePurchaseExpiry(DISPENSE_EXPIRYDT) {
    var wareHouse = parseFloat($('#ddlStoreName :selected').val());
    var returnbool;
    $.ajax({
        url: "/Pharma/Dispense/GetDispnesePurchaseExpiry",
        type: "GET",
        data: {
            wareHouse: wareHouse
        },
        dataType: "json",
        async: false,
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            var res = response;
            var arr2 = res.split('-');
            var Disyear = arr2[0];
            var Dismonth = arr2[1];
            var Disday = arr2[2];
            var dispenseExpiry = new Date(Disyear, Dismonth - 1, Disday);
            var expiryDate = DISPENSE_EXPIRYDT;
            var d = expiryDate.split(' ')[0];
            var drugEx = d.split('/');
            var Dday = drugEx[0];
            var Dmonth = drugEx[1];
            var Dyear = drugEx[2];
            var drugExpiry = new Date(Dyear, Dmonth - 1, Dday);
            if (drugExpiry > dispenseExpiry) {
                returnbool = true
            }
            else {
                returnbool = false
            }
        }

    });
    return returnbool;
}
//selvendiran
function GetDispenseBillBySearchAllCondtion() {
    var Billno = $("#txtBillNo").val();
    if (Billno != "") {
        $("#txtBillNo").val('');
    }
    if ($("#txtDisReprintBillSearch").val().length > 0) {
        var Search = $("#txtDisReprintBillSearch").val();
        $.ajax({
            url: "/Pharma/Dispense/GetDispenseBillBySearchAllCondtion",
            type: "GET",
            data: {
                SearchTearm: Search
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                BindLast100BillHeader(response);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
        return false;
    }
}
function GetDispenseBillBySearchAllBillCancel() {
    if ($("#txtDisCancelBillSearch").val().length > 0) {
        var Search = $("#txtDisCancelBillSearch").val();
        $.ajax({
            url: "/Pharma/Dispense/GetDispenseBillBySearchAllCondtion",
            type: "GET",
            data: {
                SearchTearm: Search
            },
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                if (response.length > 0) {
                    var html = "";
                    var Sno = 0;
                    $("#tblBillCancel tbody").empty();
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        Sno = PCHeader + 1;
                        var PH_CSH_BILLNO = response[PCHeader].PH_CSH_BILLNO;
                        var BillDt = response[PCHeader].BillDt;
                        var PH_CSH_PATNAME = response[PCHeader].PH_CSH_PATNAME;
                        var PH_CSH_PATSEX = response[PCHeader].PH_CSH_PATSEX;
                        var PH_CSH_PROCESSKEY = response[PCHeader].PH_CSH_PROCESSKEY;
                        var PH_CSH_NETTAMOUNT = response[PCHeader].PH_CSH_NETTAMOUNT;
                        var PH_CSH_ROUNDOFF = response[PCHeader].PH_CSH_ROUNDOFF;
                        var PH_CSH_TAXAMOUNT = response[PCHeader].PH_CSH_TAXAMOUNT;
                        var PH_CSH_CONCESSION = response[PCHeader].PH_CSH_CONCESSION;
                        var PH_CSH_TOTAMOUNT = response[PCHeader].PH_CSH_TOTAMOUNT;
                        var PH_CSH_CASHRECIVEDAMT = response[PCHeader].PH_CSH_CASHRECIVEDAMT;
                        var HIS_Active = response[PCHeader].HIS_Active;

                        var GenderImageUrl = '';
                        if (PH_CSH_PATSEX == 'Male')
                            GenderImageUrl = "/images/MALE.png";
                        else if (PH_CSH_PATSEX == 'Female')
                            GenderImageUrl = "/images/FEMALE.png";
                        else if (PH_CSH_PATSEX != 'Male' && 'Female')
                            GenderImageUrl = "/images/OTHERS.png";

                        html += "<tr ><td>" + Sno + "</td>";
                        html += "<td>" + PH_CSH_BILLNO + "</td>";
                        html += "<td>" + PH_CSH_PATNAME + "</td>";
                        html += "<td>" + BillDt + "</td>";
                        html += "<td id='genderCell1' data-gender='" + PH_CSH_PATSEX + "'><img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + PH_CSH_PATSEX + "' /></td>";
                        html += "<td>" + PH_CSH_TOTAMOUNT + "</td>";
                        html += "<td>" + PH_CSH_TAXAMOUNT + "</td>";
                        html += "<td>" + PH_CSH_ROUNDOFF + "</td>";
                        html += "<td>" + PH_CSH_CASHRECIVEDAMT + "</td>";
                        html += "<td style='text-align: center;'>";
                        html += "<button class='btn btn-outline-primary' onclick='SelectBillCancel(this)'>Cancel</button></td>";
                        html += "<td style='display:none;'>" + PH_CSH_PROCESSKEY + "</td>";
                        html += "<td style='display:none;'>" + HIS_Active + "</td></tr>";

                    }
                    $("#tblBillCancel tbody").append(html);
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
        return false;
    }
}
function GetHoldBillHeaderSearch() {
    var StoreName = $("#ddlStoreName option:selected").text();
    var Search = $("#txtBillHoldSearch").val();
    $.ajax({
        url: "/Pharma/Dispense/GetHoldBillHeaderSearch",
        type: "GET",
        dataType: "json",
        data: {
            StoreName: StoreName,
            SearchTearm: Search
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            $("#tblBillHold tbody").empty();
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var SeqID = response[PCHeader].SeqID;
                    var HoldNumber = response[PCHeader].HoldNumber;
                    var PatientID = response[PCHeader].PatientID;
                    var Name = response[PCHeader].Name;
                    var Gender = response[PCHeader].Gender;
                    var Age = response[PCHeader].Age;
                    var MobileNo = response[PCHeader].MobileNo;
                    var Doctor = response[PCHeader].Doctor;
                    var Realtion = response[PCHeader].Realtion;
                    var CreateDatetime = response[PCHeader].CreateDatetime;
                    var StoreName = response[PCHeader].StoreName;
                    var ClinicID = response[PCHeader].ClinicID;
                    var IsIntent = response[PCHeader].IsIntent;

                    var GenderImageUrl = '';
                    if (Gender == 'Male')
                        GenderImageUrl = "/images/MALE.png";
                    else if (Gender == 'Female')
                        GenderImageUrl = "/images/FEMALE.png";
                    else if (Gender != 'Male' && 'Female')
                        GenderImageUrl = "/images/OTHERS.png";

                    var Pattype = response[PCHeader].HIS_PatType;
                    var LISPattype = response[PCHeader].LIS_Pattype;
                    var HISCompanyName = response[PCHeader].HIS_CompanyName;
                    if (LISPattype == "0") {
                        LISPattype = "OP"
                    }
                    else if (LISPattype == "1") {
                        LISPattype = "IP"
                    }
                    html += "<tr ><td>" + Sno + "</td>";
                    html += "<td style='display:none;'>" + SeqID + "</td>";
                    html += "<td>" + PatientID + "</td>";
                    html += "<td>" + Name + "</td>";
                    html += "<td id='genderCellbillhold' data-gender='" + Gender + "'><img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + Gender + "' /></td>";
                    html += "<td>" + Age + "</td>";
                    html += "<td>" + Doctor + "</td>";
                    html += "<td>" + MobileNo + "</td>";
                    html += "<td>" + CreateDatetime + "</td>";
                    html += "<td style='display:none;'>" + Realtion + "</td>";
                    html += "<td style='display:none;'>" + StoreName + "</td>";
                    html += "<td><img src='/images/DELETE-32.png' class='img1' title='Delete' onclick='DeleteDispenseHoldBill(this);'/></td>";
                    html += "<td style='display:none;'>" + IsIntent + "</td>";
                    html += "<td style='display:none;'>" + ClinicID + "</td>";//13
                    html += "<td style='display:none;'>" + Pattype + "</td>";//14
                    html += "<td style='display:none;'>" + LISPattype + "</td>";//15
                    html += "<td style='display:none;'>" + HISCompanyName + "</td>";//16
                    html += "</tr>";
                }
                $("#tblBillHold tbody").append(html);
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function GetExpiredDrugByStore() {
    var StoreName = $("#ddlStoreName option:selected").text();
    $.ajax({
        url: "/Pharma/Dispense/GetExpiredDrugByStore",
        type: "GET",
        dataType: "json",
        data: {
            StoreName: StoreName
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            $("#tblExpiredReprot tbody").empty();
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var PH_CUR_DRUGCODE = response[PCHeader].PH_CUR_DRUGCODE;
                    var PH_ITEM_DRUGNAME_BRAND = response[PCHeader].PH_CUR_DRUGBRANDNAME;
                    var PH_CUR_STOCK_EXPIRYDT = response[PCHeader].PH_CUR_STOCK_EXPIRYDT;
                    var PH_CUR_STOCK_BATCHNO = response[PCHeader].PH_CUR_STOCK_BATCHNO;
                    var PH_CUR_STOCK_PURCHCOST = response[PCHeader].PH_CUR_STOCK_PURCHCOST;
                    var PH_CUR_STOCK_BILLINGPRICE = response[PCHeader].PH_CUR_STOCK_BILLINGPRICE;
                    var PH_CUR_STOCK = response[PCHeader].PH_CUR_STOCK;
                    var PH_CUR_STOCK_STORENAME = response[PCHeader].PH_CUR_STOCK_STORENAME;

                    html += "<tr ><td>" + Sno + "</td>";
                    html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";
                    html += "<td>" + PH_ITEM_DRUGNAME_BRAND + "</td>";
                    html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";
                    html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";
                    html += "<td>" + PH_CUR_STOCK + "</td>";
                    html += "<td>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                    html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";
                    html += "<td>" + PH_CUR_STOCK_STORENAME + "</td>";
                    html += "</tr>";
                }
                $("#tblExpiredReprot tbody").append(html);
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function OpenExpiredReport() {
    GetExpiredDrugByStore();
    $("#ModalExpiredReprot").modal('show');
}
function OpenExpiryReport() {
    var StoreID = $("#ddlStoreName option:selected").val();
    $.ajax({
        url: "/api/ExpiryReport/GetClientDetailsByWarehosueIDExpiryReport",
        type: "GET",
        dataType: "json",
        data: { WarehouseID: StoreID },
        success: function (response) {
            if (response.length > 0) {
                GetExpiryDrugByStore(response);
            }
        }
    });
    $("#ModalExpiryReport").modal('show');
}
function GetExpiryDrugByStore(response) {
    var ClientID = response[0].SeqID;
    var Expiry = parseFloat(response[0].Expirynotification);
    var StoreName = $("#ddlStoreName option:selected").text();
    if (ClientID != 0) {
        $.ajax({
            url: rootUrl + "/api/ExpiryReport/GetExpiryDateDetailsBySearch?Search=" + Expiry + "&ClientID=" + ClientID + "&Warehouse=" + StoreName + "",
            type: "Get",
            contentType: "application/json; charset=utf-8",
            dataType: 'json',
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                $("#tblDispenseExpiryReport tbody").empty();
                if (response.length > 0) {
                    var html = "";
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        var PH_CUR_DRUGBRANDNAME = response[PCHeader].PH_CUR_DRUGBRANDNAME;
                        var PH_CUR_STOCK_BATCHNO = response[PCHeader].PH_CUR_STOCK_BATCHNO;
                        var PH_CUR_STOCK_EXPIRYDT = response[PCHeader].PH_CUR_STOCK_EXPIRYDT;
                        var StockQty = response[PCHeader].StockQty;
                        var PH_CUR_STOCK_PURCHCOST = response[PCHeader].PH_CUR_STOCK_PURCHCOST;
                        var Stockvalue = response[PCHeader].Stockvalue;
                        var PH_CUR_STOCK_BILLINGPRICE = response[PCHeader].PH_CUR_STOCK_BILLINGPRICE;
                        var PH_CUR_STOCK_STORENAME = response[PCHeader].PH_CUR_STOCK_STORENAME;
                        var Totaldays = response[PCHeader].Totaldays;
                        html += "<tr>";
                        html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                        html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";
                        html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";
                        html += "<td>" + StockQty + "</td>";
                        html += "<td>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                        html += "<td>" + Stockvalue + "</td>";
                        html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";
                        html += "<td>" + PH_CUR_STOCK_STORENAME + "</td>";
                        html += "<td>" + Totaldays + "</td>";
                        html += "</tr>";
                    }
                    $("#tblDispenseExpiryReport tbody").append(html);
                    $("#txtExpbutton").css("background-color", "red");
                    $("#txtExpbutton").prop('hidden', false);
                }
                else {
                    $("#txtExpbutton").prop('hidden', true);
                }

            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    return false;
}
function OpenOtcDetails() {

    var StoreName = $("#ddlStoreName option:selected").text();
    $.ajax({
        url: "/Pharma/Dispense/GetOtcDetailsBywareHouse",
        type: "GET",
        dataType: "json",
        data: {
            StoreName: StoreName
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {

            $("#tblOtcDetail tbody").empty();
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                for (i = 0; i < response.length; i++) {
                    Sno = PCHeader + 1;
                    var PH_CSH_BILLNO = response[i].PH_CSH_BILLNO;
                    var PH_CSH_PATID = response[i].PH_CSH_PATID;
                    var PH_CSH_PATNAME = response[i].PH_CSH_PATNAME;
                    var PH_CSH_PATSEX = response[i].PH_CSH_PATSEX;
                    var PH_CSH_PHONE = response[i].PH_CSH_PHONE;
                    var PH_CSH_PATTYPE = response[i].PH_CSH_PATTYPE;
                    var StoreName = response[i].StoreName;
                    var PH_REF_DOCTOR = response[i].PH_REF_DOCTOR;
                    var PH_CSH_Relation = response[i].PH_CSH_Relation;
                    var Age = response[i].Age;


                    var GenderImageUrl = '';
                    if (PH_CSH_PATSEX == 'Male')
                        GenderImageUrl = "/images/MALE.png";
                    else if (PH_CSH_PATSEX == 'Female')
                        GenderImageUrl = "/images/FEMALE.png";
                    else if (PH_CSH_PATSEX != 'Male' && 'Female')
                        GenderImageUrl = "/images/OTHERS.png";

                    html += "<tr onCLick='GetOtcPatientDetail(this);' ><><td style='display:none;'>" + PH_CSH_BILLNO + "</td>";
                    html += "<td style='display:none;' >" + PH_CSH_PATID + "</td>";
                    html += "<td >" + PH_CSH_PATNAME + "</td>";
                    html += "<td id='genderCell' data-gender='" + PH_CSH_PATSEX + "'><img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + PH_CSH_PATSEX + "' /></td>";
                    html += "<td>" + Age + "</td>";
                    html += "<td>" + PH_CSH_PHONE + "</td>";
                    html += "<td>" + PH_REF_DOCTOR + "</td>";
                    html += "<td>" + StoreName + "</td>";
                    html += "<td>" + PH_CSH_PATTYPE + "</td>";
                    html += "<td style='display:none;' >" + PH_CSH_Relation + "</td>";
                    html += "</tr>";
                }
                $("#tblOtcDetail tbody").append(html);
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });


}

function GetOtcPatientDetail(SelectedRow) {

    $('#ModelCashBill').modal('hide');


    var row = SelectedRow.parentNode.parentNode;
    var rowIndex = SelectedRow.rowIndex;
    var BillNo = SelectedRow.cells[0].innerHTML;
    var PH_CSH_PATID = SelectedRow.cells[1].innerHTML;
    var PH_CSH_PATNAME = SelectedRow.cells[2].innerHTML;

    //var PH_CSH_PATSEX = SelectedRow.cells[3].innerHTML;
    var Age = SelectedRow.cells[4].innerHTML;
    var PH_CSH_PHONE = SelectedRow.cells[5].innerHTML;
    var PH_REF_DOCTOR = SelectedRow.cells[6].innerHTML;
    var PH_CSH_Relation = SelectedRow.cells[9].innerHTML;
    $("#divPatientDetail").prop("hidden", false);
    $("#lblPatientID").text(PH_CSH_PATID);
    $("#txtSearchPatID").val(PH_CSH_PATID);
    $('#lblPatientID').prop("hidden", false);
    $("#hidReleation").text(PH_CSH_Relation);
    if (PH_CSH_Relation !== "") {
        $("#lblPatinetName").text(PH_CSH_PATNAME + " / " + PH_CSH_Relation);
    }
    else {
        $("#lblPatinetName").text(PH_CSH_PATNAME);
    }

    $("#txtPatName").val(PH_CSH_PATNAME);
    $("#txthidPatientName").val(PH_CSH_PATNAME);

    var genderCell = SelectedRow.cells[3];  // Get the cell containing the gender image
    var gender = genderCell ? genderCell.getAttribute('data-gender') : null;

    var GenderImageUrl = '';
    if (gender == 'Male')
        GenderImageUrl = "/images/MALE.png";
    else if (gender == 'Female')
        GenderImageUrl = "/images/FEMALE.png";
    else if (gender != 'Male' && 'Female')
        GenderImageUrl = "/images/OTHERS.png";
    $("#lblGender").html("<img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + gender + "'/>");


    $("#txtSex").val(gender);
    $("#lblAge").text(Age);
    $("#lblMobileNo").text(PH_CSH_PHONE);
    $("#txtPhoneNumber").val(PH_CSH_PHONE);

    $("#lblDoctor").text(PH_REF_DOCTOR);
    $("#txtRefDoctor").val(PH_REF_DOCTOR);
    $("#txtPatType").val("OTC");
    $("#lblPatType").text("OTC");
    $("#hidSex").val(gender);
    $("#ddlPaymentMode").empty()
    $("#ddlPaymentMode").append($("<option selected ></option>").val('Self Payment').html('Self Payment'));
    OnPaymentModeChange();


}

function CurrentDate() {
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
    $('#txtFromsdate').val(datetime);
    $('#txtToDate').val(datetime);
    $('#PatientFromdate').val(datetime);
    $('#PatientTodate').val(datetime);
    /* $('#txtTodate').val(datetime);*/
}
/*$(function () {*/
$(function () {

    $("#txtFromsdate").datepicker(
        {
            dateFormat: 'dd/mm/yy',
            changeMonth: true,
            changeYear: true,
        })
    $("#txtToDate").datepicker({
        dateFormat: 'dd/mm/yy',
        changeMonth: true,
        changeYear: true,
    });
});



function onclickGetReprintDetailsByDate() {
    var billNo = $('#txtBillNo').val();
    var billSearch = $('#txtDisReprintBillSearch').val();
    var fromDate = $('#txtFromsdate').val();
    var toDate = $('#txtToDate').val();
    var StoreName = $('#ddlReprintStoreName :selected').text();
    var pageIndex = 1;
    var pageSize = parseInt($('#ddlPageSize').val());
    if ($('#hfCurrentPageIndex').val() !== "")
        pageIndex = parseInt($('#hfCurrentPageIndex').val());

    $.ajax({
        url: "/Pharma/Dispense/GetReprintDetailsByDate",
        type: "GET",
        dataType: "json",
        data: {
            BillNo: billNo,
            BillSearch: billSearch,
            FromDate: fromDate,
            ToDate: toDate,
            StoreName: StoreName,
            pageIndex: pageIndex,
            pageSize: pageSize
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            $('#netTotalAmount').html('');
            var NetAmount = 0;
            $("#tblBillReprint tbody").empty();
            $("#tblPagenation tbody").empty();
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                var TotalPageCount = 0;
                var TotalRecordCount = 0;
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = response[PCHeader].RowNumber;
                    var PH_CSH_BILLNO = response[PCHeader].PH_CSH_BILLNO;
                    var BillDt = response[PCHeader].BillDt;
                    var PH_CSH_PATNAME = response[PCHeader].PH_CSH_PATNAME;
                    var PH_CSH_PATSEX = response[PCHeader].PH_CSH_PATSEX;
                    var PH_CSH_PROCESSKEY = response[PCHeader].PH_CSH_PROCESSKEY;
                    var PH_CSH_PATTYPE = response[PCHeader].PH_CSH_PATTYPE;
                    var PH_CSH_PATID = response[PCHeader].PH_CSH_PATID;
                    var PH_CSH_NETTAMOUNT = response[PCHeader].PH_CSH_NETTAMOUNT;
                    NetAmount = NetAmount + parseFloat(PH_CSH_NETTAMOUNT);
                    TotalPageCount = response[0].TotalPageCount;
                    TotalRecordCount = response[0].TotalRecordCount;

                    var GenderImageUrl = '';
                    if (PH_CSH_PATSEX == 'Male')
                        GenderImageUrl = "/images/MALE.png";
                    else if (PH_CSH_PATSEX == 'Female')
                        GenderImageUrl = "/images/FEMALE.png";
                    else if (PH_CSH_PATSEX != 'Male' && 'Female')
                        GenderImageUrl = "/images/OTHERS.png";

                    html += "<tr onclick='SelectedReprint(this)'><td>" + Sno + "</td>";
                    html += "<td>" + PH_CSH_BILLNO + "</td>";
                    html += "<td>" + PH_CSH_PATID + "</td>";
                    html += "<td>" + PH_CSH_PATNAME + "</td>";
                    html += "<td>" + BillDt + "</td>";
                    html += "<td id='genderCellreprint' data-gender='" + PH_CSH_PATSEX + "'><img src='" + GenderImageUrl + "' alt='Gender Image' class='img' title='" + PH_CSH_PATSEX + "' /></td>";
                    html += "<td>" + PH_CSH_NETTAMOUNT + "</td>";
                    html += "<td>" + PH_CSH_PATTYPE + "</td>";
                    html += "<td style='display:none;'>" + PH_CSH_PROCESSKEY + "</td></tr>";

                }
                $("#tblBillReprint tbody").append(html);
                $('#netTotalAmount').html(NetAmount.toFixed(2));

                $("#tblPagenation tbody").empty();

                var pageHtml = "";
                pageHtml += "<tr>";
                pageHtml += "<td style='border: none;width: 1%;'><img src='" + rootUrl + "/Images/Chevron-Arrow-Left--Streamline-Plump.png'  onclick='return PreviousClick()' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";
                pageHtml += "<td style='border: none;width: 5%;' ><input class='form-control field' style='width: 100%;margin: 0px;' value=" + pageIndex + "  type=\"Text\" onchange='PagerClick(this)' onkeypress='return isNumberKey(event)'/></td>";
                pageHtml += "<td style='border: none;width: 4%;'>of " + TotalPageCount + "</td>";
                pageHtml += "<td style='border: none;width: 15%;'><img src='" + rootUrl + "/Images/Chevron-Arrow-Right--Streamline-Plump.png'  onclick='return NextClick(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";
                pageHtml += "<td style='display:none;'>" + TotalPageCount + "</td>";
                pageHtml += "</tr>";
                $("#tblPagenation tbody").append(pageHtml);
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
}

function OpenOtcEdit() {
    $('#MODAL-OTCEDIT').modal({
        backdrop: 'static',
        keyboard: false
    })
    $('#txtOtcBillNo').val('');
    $('#txtEditPatName').val('');
    $('#txtEditSex').val('');
    $('#txtEditYear').val('');
    $('#txtEditPhoneNumber').val('');
    $('#txtEditReleation').val('');
    $('#txtRefEditDoctor').val('');
    $('#txtHiddenBillNo').val('');
}

function EditOtcPatDetails() {
    var billNo = parseFloat($('#txtOtcBillNo').val());
    $('#txtHiddenBillNo').val(billNo);
    $.ajax({
        url: "/Pharma/Dispense/GetOtcEditPatDetails",
        type: "GET",
        dataType: "json",
        data: {
            BillNo: billNo,
        },
        success: function (response) {
            if (response.length > 0) {
                $('#txtEditPatName').val(response[0].PH_CSH_PATNAME);
                $('#txtEditSex').val(response[0].PH_CSH_PATSEX);
                $('#txtEditYear').val(response[0].PatinetAge);
                var phoneNumber = response[0].PH_CSH_PHONE;
                if (phoneNumber == "0") {
                    phoneNumber = "";
                }
                $('#txtEditPhoneNumber').val(phoneNumber);
                $('#txtEditReleation').val(response[0].PH_CSH_Relation);
                $('#txtRefEditDoctor').val(response[0].PH_REF_DOCTOR);
                $('#btnedit').prop("hidden", false);


            }
        },
    });

}

function UpdateOtcPatientDetails() {
    var BillNo = parseFloat($('#txtHiddenBillNo').val());
    var PatientName = $('#txtEditPatName').val();
    var gender = $('#txtEditSex').val();
    var Age = $('#txtEditYear').val();
    var MobileNo = $('#txtEditPhoneNumber').val();
    if (MobileNo !== "") {
        if (isNumeric(MobileNo)) {
            MobileNo = parseFloat($("#txtEditPhoneNumber").val());
        }
        else {
            MobileNo = 0;
        }
    }
    else
        MobileNo = 0;
    var realtion = $('#txtEditReleation').val();
    var doctor = $('#txtRefEditDoctor').val();

    var sendJsonData = {
        PH_CSH_BILLNO: BillNo,
        PH_CSH_PATNAME: PatientName,
        PH_CSH_PATSEX: gender,
        PatinetAge: Age,
        Mobile: MobileNo,
        PH_CSH_Relation: realtion,
        PH_REF_DOCTOR: doctor,
    }

    $.ajax({
        url: "/Pharma/Dispense/UpdateOtcPatDetails",
        type: 'post',
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify(sendJsonData),
        dataType: "json",
        success: function (response) {
            if (response > 0) {
                $('#txtOtcBillNo').val('');
                $('#txtEditPatName').val('');
                $('#txtEditSex').val('');
                $('#txtEditYear').val('');
                $('#txtEditPhoneNumber').val('');
                $('#txtEditReleation').val('');
                $('#txtRefEditDoctor').val('');
                $('#txtHiddenBillNo').val('');
                $('#btnedit').prop("hidden", true);
                alert("Updated SucessFully");
            }
        },
    });
}

function CancelOtcDetails() {
    $('#txtOtcBillNo').val('');
    $('#txtEditPatName').val('');
    $('#txtEditSex').val('');
    $('#txtEditYear').val('');
    $('#txtEditPhoneNumber').val('');
    $('#txtEditReleation').val('');
    $('#txtRefEditDoctor').val('');
    $('#txtHiddenBillNo').val('');
    $('#btnedit').prop("hidden", true);
    $('#MODAL-OTCEDIT').modal('hide');


}

function GetAllPatDetailsBySearch() {
    var a = $('#switchPatient').val();
    if (a == "All") {
        $('#switchPatient').val("Today");
    }
    else {
        $('#switchPatient').val("All");
    }

    GetSearchPatDeatilsBySearchTearm();
}

function onclickGetIntentDetails() {
    var intentChecked = document.getElementById("chkIntent").checked;

    if (intentChecked == true) {
        $('#lblGroupName').attr("hidden", false);
        $('#intentGroupName').attr("hidden", false);
        $('#intentSearch').attr("hidden", false);
        $('#intentGroupNameAdd').attr("hidden", false);
        $('#divPatId').attr("hidden", true);
        $('#divotc').attr("hidden", true);
        $('#trDiscount').attr("hidden", true);
        $("#lbltotalAmts").text('');
        $("#txtPatName").val('');
        $("#txthidPatientName").val('');
        $("#txtSex").val('');
        $("#txtYear").val('');
        $("#txtMonth").val('');
        $("#txtDay").val('');
        $("#txtReleation").val('');
        $("#txtPhoneNumber").val('');
        $("#txtRefDoctor").val('');
        $("#txtSearchPatID").val('');

        $("#lblPatientID").text('');
        $('#lblPatientID').prop("hidden", false);
        $("#lblPatinetName").text('');

        $("#lblGender").text('');
        $("#lblMobileNo").text('');
        $("#hidReleation").text('');
        $("#lblDoctor").text('');
        $("#lblPatType").text('');
        $("#lblPatCompanyId").text('');
        $("#lblPatCompany").text('');
        $("#lblPatInsuranceId").text('');
        $("#lblPatInsurance").text('');
        $("#lblStaffCode").text('');
        $("#lblStaffDept").text('');
        $("#lblIsResponse").text('');
        $("#hidSex").val('');
        $("#divPatientDetail").prop("hidden", true);
        $("#divOtcEdit").prop("hidden", true);
        $("#drpPayment").prop("hidden", false);
        $("#hidAge").val('');
        //$("#ddlPaymentMode").empty();
        $("#txtCashAmt").val('');
        $("#txtBankAmt").val();
        $("#txtBankRefNum").val('');
        $("#txtChequeAmt").val('');
        $("#txtChequeNumber").val('');
        $("#txtCreditCardAmt").val('');
        $("#txtCreditCardNum").val('');
        $("#txtDebitCardAmt").val('');
        $("#txtDebitCardNumber").val('');
        $("#txtBankAmt").val('');
        $("#txtBankRefNum").val('');
        $("#txtChequeAmt").val('');
        $("#txtChequeNumber").val('');
        //$("#ddlPaymentMode option:selected").text('Self Payment');
        $("#ddlPaymentMode").empty();
        $("#ddlPaymentMode").append($("<option selected ></option>").val('Self Payment').html('Self Payment'));
        OnPaymentModeChange();
        $('#tblDrugSales tbody').empty();



    }
    else {
        $('#lblGroupName').attr("hidden", true);
        $('#intentGroupName').attr("hidden", true);
        $('#intentSearch').attr("hidden", true);
        $('#intentGroupNameAdd').attr("hidden", true);
        $('#divPatId').attr("hidden", false);
        $('#divotc').attr("hidden", false);

        $('#tblDrugSales tbody').empty();
        $("#lbltotalAmts").text('');
        $("#intentGroupSearch").val('');
        $("#divOtcEdit").prop("hidden", false);

    }

}

function OnclickGroupPopup() {
    $('#modal-AddGroupDetails').modal({
        backdrop: 'static',
        keyboard: false
    })
    onclickGetGroupDetails();
    IntentCancel();
}

function SaveIntent() {
    $('#intentSave').prop("disabled", true);

    var CityId = 0;
    var StateId = 0;
    var CountryId = 0;

    var intentName = $('#txtIntentName').val();
    var intentAddress1 = $('#txtIntentAddress1').val();
    var intentAddress2 = $('#txtIntentAddress2').val();
    var intentCity = $('#txtIntentCity').val();
    var intentCityId = $('#txtIntentCityId').val();
    var intentState = $('#txtIntentState').val();
    var intentStateId = $('#txtIntentStateId').val();
    var intentCountry = $('#txtIntentCountry').val();
    var intentCountryId = $('#txtIntentCountryId').val();
    var intentEmail = $('#txtIntentEmail').val();
    var intentTelNo = $('#txtIntentTelNo').val();
    var intentMobileNo = $('#txtIntentMobileNo').val();

    if (intentName == "") {
        alert("Please Enter the Name");
        $('#intentSave').prop("disabled", false);
        return false;
    }
    if (intentCityId != "") {
        CityId = parseFloat(intentCityId);
    }
    if (intentStateId != "") {
        StateId = parseFloat(intentStateId);
    }
    if (intentCountryId != "") {
        CountryId = parseFloat(intentCountryId);

    }
    if (intentCity == "") {
        CityId = 0;
    }
    if (intentState == "") {
        StateId = 0;
    }
    if (intentCountry == "") {
        CountryId = 0;
    }
    if (intentTelNo == "") {
        intentTelNo = 0;
    }
    if (intentMobileNo == "") {
        intentMobileNo = 0;
    }



    var sendJsonData = {
        PH_IntentName: intentName,
        PH_IntentAddress1: intentAddress1,
        PH_IntentAddress2: intentAddress2,
        PH_IntentCity: intentCity,
        PH_IntentCityId: CityId,
        PH_IntentState: intentState,
        PH_IntentStateId: StateId,
        PH_IntentCountry: intentCountry,
        PH_IntentCountryId: CountryId,
        PH_IntentEmail: intentEmail,
        PH_IntentTel: parseFloat(intentTelNo),
        PH_Mobile: parseFloat(intentMobileNo),
    }
    $('#intentSave').prop("disabled", false);
    $.ajax({
        url: "/Pharma/Dispense/CreateIntentDetails",
        type: 'post',
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify(sendJsonData),
        dataType: "json",
        success: function (response) {
            if (response > 0) {
                alert("Saved SucessFully");
                IntentCancel();
                onclickGetGroupDetails();
            }
        },
    });
}


function OnIntCityClick() {
    var City = $("#txtIntentCity").val();
    if (City != null && City != "")
        $("#txtIntentCity").autocomplete("search", City);
    else
        $("#txtIntentCity").autocomplete("search", "");
}
function GetIntSearchCity() {

    $("#txtIntentCity").autocomplete({

        source: function (request, response) {
            $.ajax({
                url: rootUrl + "/api/Patient/GetCityBySearch",
                type: "GET",
                data: {
                    Search: request.term
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el.CityName,
                            value: el.CitySeqID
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
            $("#txtIntentCity").val(ui.item.label);
            $("#txtIntentCityId").val(ui.item.value);
            //$("#txtCustomerName").val(ui.item.label);
            //$("#txtContactSearch").val('');
        },
        minLength: 0,
        appendTo: "#modal-AddGroupDetails"
    });
    //$(".Country").autocomplete("option", "appendTo", ".eventInsForm");
}


function OnIntentStateClick() {
    var State = $("#txtIntentState").val();
    if (State != null && State != "")
        $("#txtIntentState").autocomplete("search", State);
    else
        $("#txtIntentState").autocomplete("search", "");
}
function SearchState() {

    $("#txtIntentState").autocomplete({

        source: function (request, response) {
            $.ajax({
                url: rootUrl + "/api/Patient/GetStateBySearch",
                type: "GET",
                data: {
                    Search: request.term
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el.StateName,
                            value: el.StateSeqID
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
            $("#txtIntentState").val(ui.item.label);
            $("#txtIntentStateId").val(ui.item.value);
            //$("#txtCustomerName").val(ui.item.label);
            //$("#txtContactSearch").val('');
        },
        minLength: 0,
        appendTo: "#modal-AddGroupDetails"
    });
    //$(".Country").autocomplete("option", "appendTo", ".eventInsForm");
}
function OnIntentCountryClick() {
    var Country = $("#txtIntentCountry").val();
    if (Country != null && Country != "")
        $("#txtIntentCountry").autocomplete("search", Country);
    else
        $("#txtIntentCountry").autocomplete("search", "");
}
function GetIntentSearchCountry() {

    $("#txtIntentCountry").autocomplete({

        source: function (request, response) {
            $.ajax({
                url: rootUrl + "/api/Patient/GetCountryBySearch",
                type: "GET",
                data: {
                    Search: request.term
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el.CountryName,
                            value: el.CountrySeqId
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
            $("#txtIntentCountry").val(ui.item.label);
            $("#txtIntentCountryId").val(ui.item.value);
            //$("#txtCustomerName").val(ui.item.label);
            //$("#txtContactSearch").val('');
        },
        minLength: 0,
        appendTo: "#modal-AddGroupDetails"
    });
    //$(".Country").autocomplete("option", "appendTo", ".eventInsForm");
}
function IntentCancel() {
    $('#txtIntentSeqId').val('');
    $('#txtIntentName').val('');
    $('#txtIntentAddress1').val('');
    $('#txtIntentAddress2').val('');
    $('#txtIntentCity').val('');
    $('#txtIntentCityId').val('');
    $('#txtIntentState').val('');
    $('#txtIntentStateId').val('');
    $('#txtIntentCountry').val('');
    $('#txtIntentCountryId').val('');
    $('#txtIntentEmail').val('');
    $('#txtIntentTelNo').val('');
    $('#txtIntentMobileNo').val('');
    $('#txtIntentName').prop("disabled", false);
    $('#txtIntentAddress1').prop("disabled", false);
    $('#txtIntentAddress2').prop("disabled", false);
    $('#txtIntentCity').prop("disabled", false);
    $('#txtIntentState').prop("disabled", false);
    $('#txtIntentCountry').prop("disabled", false);
    $('#txtIntentEmail').prop("disabled", false);
    $('#txtIntentTelNo').prop("disabled", false);
    $('#txtIntentMobileNo').prop("disabled", false);
    $('#intentSave').prop("hidden", false);
    $('#intentUpdate').prop("hidden", true);
    $('#IntentEdit').prop("hidden", true);
}
function onclickGetGroupDetails() {
    $.ajax({
        url: "/Pharma/Dispense/GetIntentDetailsByHospitalId",
        type: "GET",
        dataType: "json",
        data: {
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            $("#tblIntent tbody").empty();
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                for (i = 0; i < response.length; i++) {
                    var SeqId = response[i].SeqId;
                    var PH_IntentName = response[i].PH_IntentName;
                    var PH_IntentAddress1 = response[i].PH_IntentAddress1;
                    var PH_IntentCity = response[i].PH_IntentCity;
                    var PH_IntentEmail = response[i].PH_IntentEmail;
                    var PH_Mobile = response[i].PH_Mobile;

                    if (PH_IntentAddress1 == null) {
                        PH_IntentAddress1 = ""
                    }
                    if (PH_IntentCity == null) {
                        PH_IntentCity = ""
                    }
                    if (PH_IntentEmail == null) {
                        PH_IntentEmail = ""
                    }
                    if (PH_Mobile == "0" || PH_Mobile == 0) {
                        PH_Mobile = ""
                    }

                    html += "<tr ><td style='display:none'>" + SeqId + "</td>";
                    html += "<td>" + PH_IntentName + "</td>";
                    html += "<td>" + PH_IntentAddress1 + "</td>";
                    html += "<td>" + PH_IntentCity + "</td>";
                    html += "<td>" + PH_IntentEmail + "</td>";
                    html += "<td >" + PH_Mobile + "</td>";
                    html += "<td> <input type='image' src='/images/Edit.png' class='img1' onclick ='GetIntentSelect(this);' /></td >";
                    html += "<tr>";

                }
                $("#tblIntent tbody").append(html);

            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
}

function EditIntent() {
    $('#txtIntentName').prop("disabled", false);
    $('#txtIntentAddress1').prop("disabled", false);
    $('#txtIntentAddress2').prop("disabled", false);
    $('#txtIntentCity').prop("disabled", false);
    $('#txtIntentState').prop("disabled", false);
    $('#txtIntentCountry').prop("disabled", false);
    $('#txtIntentEmail').prop("disabled", false);
    $('#txtIntentTelNo').prop("disabled", false);
    $('#txtIntentMobileNo').prop("disabled", false);
    $('#intentSave').prop("hidden", true);
    $('#intentUpdate').prop("hidden", false);
    $('#IntentEdit').prop("hidden", true);

}


function GetIntentSelect(SelectedRow) {
    var row = SelectedRow.parentNode.parentNode;
    var SeqId = parseFloat(row.cells[0].innerHTML);

    $.ajax({
        url: "/Pharma/Dispense/GetIntentDetailsBySeqId",
        type: 'Get',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: {
            SeqId: SeqId
        },
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            for (i = 0; i < response.length; i++) {
                $('#txtIntentSeqId').val(response[i].SeqId);
                $('#txtIntentName').val(response[i].PH_IntentName);
                $('#txtIntentAddress1').val(response[i].PH_IntentAddress1);
                $('#txtIntentAddress2').val(response[i].PH_IntentAddress2);
                $('#txtIntentCity').val(response[i].PH_IntentCity);
                $('#txtIntentCityId').val(response[i].PH_IntentCityId);
                $('#txtIntentState').val(response[i].PH_IntentState);
                $('#txtIntentStateId').val(response[i].PH_IntentStateId);
                $('#txtIntentCountry').val(response[i].PH_IntentCountry);
                $('#txtIntentCountryId').val(response[i].PH_IntentCountryId);
                $('#txtIntentEmail').val(response[i].PH_IntentEmail);
                $('#txtIntentTelNo').val(response[i].PH_IntentTel);
                $('#txtIntentMobileNo').val(response[i].PH_Mobile);

                $('#txtIntentName').prop("disabled", true);
                $('#txtIntentAddress1').prop("disabled", true);
                $('#txtIntentAddress2').prop("disabled", true);
                $('#txtIntentCity').prop("disabled", true);
                $('#txtIntentState').prop("disabled", true);
                $('#txtIntentCountry').prop("disabled", true);
                $('#txtIntentEmail').prop("disabled", true);
                $('#txtIntentTelNo').prop("disabled", true);
                $('#txtIntentMobileNo').prop("disabled", true);
                $('#intentSave').prop("hidden", true);
                $('#intentUpdate').prop("hidden", true);
                $('#IntentEdit').prop("hidden", false);

            }


        },
        complete: function () { $("#loading").css("display", "none"); }
    });
}
function UpdateIntent() {
    $('#intentUpdate').prop("disabled", true);
    var CityId = 0;
    var StateId = 0;
    var CountryId = 0;

    var SeqId = $('#txtIntentSeqId').val();
    var intentName = $('#txtIntentName').val();
    var intentAddress1 = $('#txtIntentAddress1').val();
    var intentAddress2 = $('#txtIntentAddress2').val();
    var intentCity = $('#txtIntentCity').val();
    var intentCityId = $('#txtIntentCityId').val();
    var intentState = $('#txtIntentState').val();
    var intentStateId = $('#txtIntentStateId').val();
    var intentCountry = $('#txtIntentCountry').val();
    var intentCountryId = $('#txtIntentCountryId').val();
    var intentEmail = $('#txtIntentEmail').val();
    var intentTelNo = $('#txtIntentTelNo').val();
    var intentMobileNo = $('#txtIntentMobileNo').val();

    if (intentName == "") {
        alert("Please Enter the Name");
        $('#intentUpdate').prop("disabled", false);
        return false;
    }
    if (intentCityId != "") {
        CityId = parseFloat(intentCityId);
    }
    if (intentStateId != "") {
        StateId = parseFloat(intentStateId);
    }
    if (intentCountryId != "") {
        CountryId = parseFloat(intentCountryId);

    }
    if (intentCity == "") {
        CityId = 0;
    }
    if (intentState == "") {
        StateId = 0;
    }
    if (intentCountry == "") {
        CountryId = 0;
    }
    if (intentTelNo == "") {
        intentTelNo = 0;
    }
    if (intentMobileNo == "") {
        intentMobileNo = 0;
    }



    var sendJsonData = {
        SeqId: parseFloat(SeqId),
        PH_IntentName: intentName,
        PH_IntentAddress1: intentAddress1,
        PH_IntentAddress2: intentAddress2,
        PH_IntentCity: intentCity,
        PH_IntentCityId: CityId,
        PH_IntentState: intentState,
        PH_IntentStateId: StateId,
        PH_IntentCountry: intentCountry,
        PH_IntentCountryId: CountryId,
        PH_IntentEmail: intentEmail,
        PH_IntentTel: parseFloat(intentTelNo),
        PH_Mobile: parseFloat(intentMobileNo),
    }
    $('#intentUpdate').prop("disabled", false);
    $.ajax({
        url: "/Pharma/Dispense/UpdateIntentDetails",
        type: 'post',
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify(sendJsonData),
        dataType: "json",
        success: function (response) {
            if (response > 0) {
                alert("Updated SucessFully");
                IntentCancel();
                onclickGetGroupDetails();
            }
        },
    });
}


function OnIntentGroupClick() {
    var intentGroup = $("#intentGroupSearch").val();
    if (intentGroup != null && intentGroup != "")
        $("#intentGroupSearch").autocomplete("search", intentGroup);
    else
        $("#intentGroupSearch").autocomplete("search", "");
}
function GetIntGroupSearch() {

    $("#intentGroupSearch").autocomplete({

        source: function (request, response) {
            $.ajax({
                url: "/Pharma/Dispense/GetIntentGroupSearch",
                type: "GET",
                data: {
                    Search: request.term
                },
                dataType: "json",
                success: function (data) {
                    response($.map(data, function (el) {
                        return {
                            label: el.PH_IntentName,
                            value: el.SeqId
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
            $("#intentGroupSearch").val(ui.item.label);
            $("#lblintentGroupSearch").text(ui.item.label);
            $("#intentGroupSearchId").val(ui.item.value);
            //$("#txtCustomerName").val(ui.item.label);
            //$("#txtContactSearch").val('');
        },
        minLength: 0

    });
    //$(".Country").autocomplete("option", "appendTo", ".eventInsForm");
}
function ConfirmedReturnBillSave() {
    try {
        var DrugInfo = new Array();
        var tblDrugSales = document.getElementById("tblDrugSales");
        var rowtblDrugSales = tblDrugSales.rows.length;
        var ErrorMsg = "";
        DrugInfo.length = 0;
        for (M = 1; M < rowtblDrugSales; M++) {
            var rowDrug = tblDrugSales.rows[M];
            var ObjectDetails = new Object();
            ObjectDetails.PH_CUR_DRUGBRANDNAME = rowDrug.cells[18].innerHTML;
            ObjectDetails.PH_CUR_STOCK_EXPIRYDT = rowDrug.cells[4].innerHTML;
            ObjectDetails.PH_CUR_STOCK_BILLINGPRICE = parseFloat(rowDrug.cells[5].innerHTML);
            ObjectDetails.PH_CUR_STOCK_BATCHNO = rowDrug.cells[3].innerHTML;
            var Qty = rowDrug.cells[7].getElementsByTagName("input")[0].value;
            if (Qty !== "") {
                Qty = parseInt(rowDrug.cells[7].getElementsByTagName("input")[0].value);
                if (Qty > 0)
                    ObjectDetails.Qty = parseInt(rowDrug.cells[7].getElementsByTagName("input")[0].value);
                else
                    ErrorMsg += "\n - Please Enter Qty for:" + ObjectDetails.PH_CUR_DRUGBRANDNAME + "";
            }
            else {
                ErrorMsg += "\n - Please Enter Qty for:" + ObjectDetails.PH_CUR_DRUGBRANDNAME + "";
            }
            ObjectDetails.PH_CUR_STOCK = parseInt(rowDrug.cells[13].innerHTML);
            ObjectDetails.PH_CUR_DRUGCODE = parseInt(rowDrug.cells[1].innerHTML);
            ObjectDetails.PH_ITEM_DRUG_VAT = parseFloat(rowDrug.cells[11].innerHTML);
            ObjectDetails.PH_CUR_STOCK_PURCHCOST = parseFloat(rowDrug.cells[14].innerHTML);
            ObjectDetails.Amount = parseFloat(rowDrug.cells[8].innerHTML);
            ObjectDetails.Tax = parseFloat(rowDrug.cells[9].innerHTML);
            ObjectDetails.TotalAmount = parseFloat(rowDrug.cells[10].innerHTML);
            ObjectDetails.ExpiryDt = rowDrug.cells[15].innerHTML;
            var DiscountPre = rowDrug.cells[6].getElementsByTagName("input")[0].value;
            if (DiscountPre !== "")
                ObjectDetails.DiscountPre = parseFloat(rowDrug.cells[6].getElementsByTagName("input")[0].value);
            DrugInfo.push(ObjectDetails);
        }


        var Amount = $("#txtTotalamt").val();
        if (Amount == "" || Amount == null || Amount == '')
            Amount = 0;
        else
            Amount = parseFloat(Amount);

        var Tax = $("#txtTotalVatmat").val();
        if (Tax == "" || Tax == null || Tax == '')
            Tax = 0;
        else
            Tax = parseFloat(Tax);

        var TotalAmount = $("#txtGrandTotal").val();
        if (TotalAmount == "" || TotalAmount == null || TotalAmount == '')
            TotalAmount = 0;
        else
            TotalAmount = parseFloat(TotalAmount);

        var DiscountType = $("#ddlDiscountType").val();

        var DiscountRate = $("#txtDiscountAmt").val();
        if (DiscountRate == "" || DiscountRate == null || DiscountRate == '')
            TotalAmount = 0;
        else
            DiscountRate = parseFloat(DiscountRate);

        var DueCollected = $("#txtCurrentDue").val();
        if (DueCollected == "" || DueCollected == null || DueCollected == '')
            DueCollected = 0;
        else
            DueCollected = parseFloat(DueCollected);

        var NetCollected = $("#txtNetTotal").val();
        if (NetCollected == "" || NetCollected == null || NetCollected == '')
            NetCollected = 0;
        else
            NetCollected = parseFloat(NetCollected);

        var Roundoff = $("#txtRoundoff").val();
        if (Roundoff == "" || Roundoff == null || Roundoff == '')
            Roundoff = 0;
        else
            Roundoff = parseFloat(Roundoff);

        var Consession = $("#txtDiscountAmt").val();
        if (Consession == "" || Consession == null || Consession == '')
            Consession = 0;
        else
            Consession = parseFloat(Consession);
        var MobileNo = $("#txtPhoneNumber").val();
        if (MobileNo !== "") {
            if (isNumeric(MobileNo)) {
                MobileNo = parseFloat($("#txtPhoneNumber").val());
            }
            else {
                MobileNo = 0;
            }
        }
        else
            MobileNo = 0;
        var CashReceivedAmt = 0;
        var DebitCardAmt = 0;
        var CreditCardAmt = 0;
        var ThroughBankAmt = 0;
        var ChequeAmt = 0;

        if ($("#txtCashAmt").val().length > 0)
            CashReceivedAmt = parseFloat($("#txtCashAmt").val());
        if ($("#txtDebitCardAmt").val().length > 0)
            DebitCardAmt = parseFloat($("#txtDebitCardAmt").val());
        if ($("#txtCreditCardAmt").val().length > 0)
            CreditCardAmt = parseFloat($("#txtCreditCardAmt").val());
        if ($("#txtBankAmt").val().length > 0)
            ThroughBankAmt = parseFloat($("#txtBankAmt").val());
        if ($("#txtChequeAmt").val().length > 0)
            ChequeAmt = parseFloat($("#txtChequeAmt").val());

        var CreditCardNumber = $("#txtCreditCardNum").val();
        var DebitCardNumber = $("#txtDebitCardNumber").val();
        var ChequeNo = $("#txtChequeNumber").val();
        var BankRefNo = $("#txtBankRefNum").val();
        var HoldBillId = $("#hidHoldBillId").val();
        if (HoldBillId != null && HoldBillId != "") {
            HoldBillId = parseInt(HoldBillId);
        }
        else {
            HoldBillId = 0;
        }
        var IsPatientResponse = $("#lblIsResponse").text();
        var boolIsResponse = false;
        if (IsPatientResponse == "true") {
            boolIsResponse = true;
        }
        var patType = $('#txtPatType').val();
        var chkIntent = document.getElementById("chkIntent").checked;
        var group = "";


        if (patType === "" && chkIntent == false) {
            var patTypes = "OTC";
        }
        else if (patType === "" && chkIntent == true) {
            var patTypes = "Intent";
            var lblIntentGroup = $('#lblintentGroupSearch').text();
            $("#lblPatinetName").text(lblIntentGroup);
            $("#txthidPatientName").val(lblIntentGroup);
            $("#lblPatType").text(patTypes);
            group = "Intent";

        }
        else {
            patTypes = $("#lblPatType").text();
        }

        var ReleationName = $("#hidReleation").text();
        var PH_CSH_CompanyId = $("#lblPatCompanyId").text();
        var PH_CSH_Company = $("#lblPatCompany").text();
        var IsCompanyBill = false;
        if (PH_CSH_Company != "") {
            PH_CSH_CompanyId = parseInt(PH_CSH_CompanyId);
            IsCompanyBill = true;
        }
        else {
            PH_CSH_CompanyId = 0;
        }

        var month = "0";
        var day = "0";
        if (ErrorMsg === "") {
            var sendJsonData = {
                PatinetID: $("#lblPatientID").text(),
                Lis_PatFirstName: $("#txthidPatientName").val(),
                Lis_Sex: $("#hidSex").val(),
                Lis_AgeDays: day,
                Lis_AgeMonth: month,
                Lis_AgeYear: $("#txtYear").val(),
                HIS_RELATION: ReleationName,
                HIS_PHONE: $("#txtPhoneNumber").val(),
                LisAddress: '',
                LIS_RefDRNAME: $("#txtRefDoctor").val(),
                DrugInfos: DrugInfo,
                Amount: Amount,
                Tax: Tax,
                TotalAmount: TotalAmount,
                Roundoff: Roundoff,
                Consession: Consession,
                DiscountType: DiscountType,
                DiscountRate: DiscountRate,
                PendingtoPay: DueCollected,
                NetTotlaAmount: NetCollected,
                CashReceivedAmt: CashReceivedAmt,
                CreditCardAmt: CreditCardAmt,
                DebitCardAmt: DebitCardAmt,
                ThroughBankAmt: ThroughBankAmt,
                ChequeAmt: ChequeAmt,
                CreditCardNumber: CreditCardNumber,
                DebitCardNumber: DebitCardNumber,
                ChequeNo: ChequeNo,
                BankRefNo: BankRefNo,
                StoreName: $('#ddlStoreName :selected').text(),
                Mobile: MobileNo,
                HoldBillId: HoldBillId,
                PaymentMode: $("#ddlPaymentMode option:selected").text(),
                IsCompanyBill: IsCompanyBill,
                PH_CSH_CompanyId: PH_CSH_CompanyId,
                PH_CSH_Company: $("#lblPatCompany").text(),
                PH_CSH_StaffCode: $("#lblStaffCode").text(),
                PH_CSH_Department: $("#lblStaffDept").text(),
                PH_CSH_IsResponse: boolIsResponse,
                PatType: patTypes,
                Lis_Pattype: $("#lblPatType").text(),
                RetrurntBill: parseInt($("#txtSalesReturn").val())
            };
            $.ajax({
                url: "/Pharma/Dispense/RetrunBillSave",
                type: 'post',
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify(sendJsonData),
                dataType: "json",
                beforeSend: function () { $("#loading").css("display", "block"); },
                success: function (data) {
                    RetrunDispanseBillPrint(data);
                    ClearAll();
                },
                complete: function () { $("#loading").css("display", "none"); },
                error: function () {
                    loading = false;
                }
            });
        }
        else {
            loading = false;
            alert(ErrorMsg);
        }

        $("#modal-DueConfirm").modal('hide');
    }
    catch (e) { console.log(e); }
}
function RetrunDispanseBillPrint(response) {
    if (response.PrintHeader.length > 0) {
        var html = "";
        for (PCHeader = 0; PCHeader < response.PrintHeader.length; PCHeader++) {
            var PH_RET_BILLNO = response.PrintHeader[PCHeader].PH_RET_BILLNO;
            var PH_RET_BILLDT = response.PrintHeader[PCHeader].PH_RET_BILLDT;
            var PH_RET_PATNAME = response.PrintHeader[PCHeader].PH_RET_PATNAME;
            var PH_RET_PATSEX = response.PrintHeader[PCHeader].PH_RET_PATSEX;
            var PH_RET_PATTYPE = response.PrintHeader[PCHeader].PH_RET_PATTYPE;
            var PH_RET_TOTAMOUNT = response.PrintHeader[PCHeader].PH_RET_TOTAMOUNT;
            var gsT = $('#lblSalesGst').html();
            var PH_RET_TAXAMOUNT = parseFloat(response.PrintHeader[PCHeader].PH_RET_TAXAMOUNT);
            var TotalTaxDived = parseFloat(PH_RET_TAXAMOUNT).toFixed(2) / 2;
            TotalTaxDived = TotalTaxDived.toFixed(2);
            var PH_RET_CASHRECIVEDAMT = response.PrintHeader[PCHeader].PH_RET_CASHRECIVEDAMT;
            var PH_CSH_BILLNO = response.PrintHeader[PCHeader].PH_CSH_BILLNO;
            var PH_CSH_BILLDT = response.PrintHeader[PCHeader].PH_CSH_BILLDT;
            var RET_STORENAME = response.PrintHeader[PCHeader].RET_STORENAME;
            var CSH_STORENAME = response.PrintHeader[PCHeader].CSH_STORENAME;
            var PH_RET_CONCESSION = response.PrintHeader[PCHeader].PH_RET_CONCESSION;

            //Header
            html += "<table style='font-family:sans-serif;font-size: 12px;font-weight: 500;'>";
            html += "<tr><td style='width:196px !important;'>Return Voucher No</td><td>:</td><td style='width:341px !important;'>" + PH_RET_BILLNO + "</td>";
            html += "<td style='width:196px !important;'>Date</td><td>:</td><td style='width:341px !important;'>" + PH_RET_BILLDT + "</td></tr>";
            html += "<tr><td>Patient name</td><td>:</td><td style='width:341px !important;'>" + PH_RET_PATNAME + "</td>";
            html += "<td>Bill No / Bill Date</td><td>:</td><td style='width:341px !important;'>" + PH_CSH_BILLNO + " / " + PH_CSH_BILLDT + "</td></tr>";
            html += "<tr><td>Sex/Age</td><td>:</td><td style='width:341px !important;'>" + PH_RET_PATSEX + "</td>";
            html += "<td>Bill type</td><td>:</td><td style='width:341px !important;'>" + PH_RET_PATTYPE + "</td></tr>";
            html += "<tr><td>Return Outlet</td><td>:</td><td style='width:341px !important;'>" + RET_STORENAME + "</td>";
            html += "<td>Sales Outlet</td><td>:</td><td style='width:341px !important;'>" + CSH_STORENAME + "</td></tr>";
            html += "<tr><td>GST NO</td><td>:</td><td style='width:341px !important;'></td><td>ARN NO</td><td>:</td><td style='width:341px !important;'></td></tr></table>";
            //Deatils
            html += "<table border='1' style='font-family:sans-serif;font-size: 12px;font-weight: 500;border-collapse:collapse;width: 100%;'><tr>";
            html += "<td style='width: 53px !important;'>S.no</td>";
            html += "<td style='width: 109px !important;'>Hsn Code</td>";
            html += "<td style='width: 275px !important;'>Particular</td>";
            html += "<td style='width: 140px !important;'>Batch No</td>";
            html += "<td style='width: 53px !important;'>ExpiryDt</td>";
            html += " <td align='right' style='width: 53px !important;'>Qty</td>";
            if (PH_RET_CONCESSION > 0)
                html += " <td align='right' style='width: 53px !important;'>MRP</td>";
            html += "<td align='right' style='width: 53px !important;'>Rate</td>";
            html += "<td align='right' style='width: 63px !important;'>Amount</td>";
            if (gsT == "Registered") {
                html += "<td colspan='3' align='center' style='width: 130px !important;'>Tax<table border='1' style='border-collapse:collapse;width: 100%;'>";
                html += "<tbody><tr><td align='right'>SGST</td><td align='right'>CGST</td><td align='right'>%</td></tr></tbody></table></td>";
            }

            html += "<td align='right' style='width: 63px !important;'>Total</td></tr>";
            var Sno = 0;
            for (PCDetails = 0; PCDetails < response.PrintDeatils.length; PCDetails++) {
                Sno = Sno + 1;
                var PH_ITEM_DRUGNAME_BRAND = response.PrintDeatils[PCDetails].PH_ITEM_DRUGNAME_BRAND;
                var PH_RETDTL_DRUGBATCHNO = response.PrintDeatils[PCDetails].PH_RETDTL_DRUGBATCHNO;
                var PH_RETDTL_DRUGEXPIRYDT = response.PrintDeatils[PCDetails].PH_RETDTL_DRUGEXPIRYDT;
                var PH_RETDTL_DRUG_QTY = response.PrintDeatils[PCDetails].PH_RETDTL_DRUG_QTY;
                var PH_RETDTL_DRUG_AMTEACH = response.PrintDeatils[PCDetails].PH_RETDTL_DRUG_AMTEACH;
                var PH_RETDTL_DRUG_ROWTOTALAMT = response.PrintDeatils[PCDetails].PH_RETDTL_DRUG_ROWTOTALAMT;
                var PHRETDTL_DRUG_TAXVALUE = response.PrintDeatils[PCDetails].PHRETDTL_DRUG_TAXVALUE;
                var PH_RETDTL_DRUG_NETTAMT = response.PrintDeatils[PCDetails].PH_RETDTL_DRUG_NETTAMT;
                var DiscountPrecenatge = response.PrintDeatils[PCDetails].DiscountPrecenatge;

                // var Uom = response.PrintDeatils[PCDetails].Uom;

                if (gsT == "Registered") {
                    var PH_RETDTL_DRUG_TAXPERCENT = response.PrintDeatils[PCDetails].PH_RETDTL_DRUG_TAXPERCENT;
                }
                else {
                    var PH_RETDTL_DRUG_TAXPERCENT = "";
                }

                var PH_ITEM_HSNCODE = response.PrintDeatils[PCDetails].PH_ITEM_HSNCODE;
                var TaxDivied = parseFloat(PHRETDTL_DRUG_TAXVALUE).toFixed(2) / 2;
                TaxDivied = TaxDivied.toFixed(2);
                html += "<tr><td style='width: 53px !important;'>" + Sno + "</td>";
                html += "<td style='width: 109px !important;'>" + PH_ITEM_HSNCODE + "</td>";
                html += "<td style='width: 275px !important;'>" + PH_ITEM_DRUGNAME_BRAND + "</td>";
                html += "<td style='width: 140px !important;'>" + PH_RETDTL_DRUGBATCHNO + "</td>";
                html += "<td style='width: 53px !important;'>" + PH_RETDTL_DRUGEXPIRYDT + "</td>";
                html += "<td align='right' style='width: 53px !important;'>" + PH_RETDTL_DRUG_QTY + "</td>";
                html += "<td align='right' style='width: 53px !important;'>" + PH_RETDTL_DRUG_AMTEACH + "</td>";
                if (PH_RET_CONCESSION > 0)
                    html += "<td align='right' style='width: 53px !important;'>" + DiscountPrecenatge + "</td>";
                if (gsT == "Registered") {
                    html += "<td align='right' style='width: 63px !important;'>" + PH_RETDTL_DRUG_ROWTOTALAMT + "</td>";
                    html += "<td colspan='3'><table border='1' style='border-collapse:collapse;width: 100%;'><tbody><tr><td align='right'>" + TaxDivied + "</td><td align='right'>" + TaxDivied + "</td><td align='right'>" + PH_RETDTL_DRUG_TAXPERCENT + "%</td></tr></tbody></table></td>";
                }
                html += "<td align='right' style='width: 63px !important;'>" + PH_RETDTL_DRUG_NETTAMT + "</td></tr>";
            }
            html += "</table>";
            //Amount Details
            html += "<table style='font-family:sans-serif;font-weight: 500;font-size: 12px;'><tr>";
            if (PH_RET_CONCESSION > 0) {
                html += "<td style='width: 188px !important;font-weight: 700;'>Discount Applied</td><td align='right' style='width: 53px !important;font-weight: 700;'>" + PH_RET_CONCESSION + "</td>";
            }
            html += "<td style='width: 275px !important;'></td><td style='width: 100px !important;'></td>";
            html += "<td style='width: 53px !important;'></td><td style='width: 53px !important;'></td><td style='width: 63px !important;'></td>";
            html += "<td style='width: 53px !important;'></td><td>Total:</td><td align='right' style='width: 53px !important;'>" + PH_RET_TOTAMOUNT + "</td></tr>";
            if (gsT == "Registered") {
                html += "<tr><td colspan='8' style='width: 90px !important;'></td><td style='width: 90px !important;'>SGST:</td><td align='right' style='width: 90px !important;'>" + TotalTaxDived + "</td>";
                html += "<tr><td colspan='8' style='width: 53px !important;'></td><td>CGST:</td><td align='right' style='width: 53px !important;'>" + TotalTaxDived + "</td></tr>";
            }
            html += "<tr style='font-size:16px !important;'><td colspan='8' style='width: 53px !important;'></td><td>Net Total:</td><td align='right' style='width: 53px !important;'>" + PH_RET_CASHRECIVEDAMT + "</td></tr>";
            html += "<tr></tr><tr></tr><tr><td colspan='6'></td><td colspan='3'>PHARMACIST SIGNATURE</td></tr></table>";
        }
        sessionStorage.setItem("PrintDetails", html);
        openReturnRequestedPopup();
    }
}
function GetEditPatientDetailsByBillNo() {
    var billNo = parseFloat($('#txtCompanyBill').val());

    $.ajax({
        url: "/Pharma/Dispense/GetEditPatientDetailsByBillNo",
        type: "GET",
        dataType: "json",
        data: {
            BillNo: billNo,
        },
        success: function (response) {
            if (response.length > 0) {
                var TGender = $("#ddlCompanyMaster" + " option").filter(function () {
                    return this.text == response[0].PH_CSH_Company
                }).val();
                $("#ddlCompanyMaster").val(TGender);
            }
        },
    });

}
function GetEditGroupMasterByHospital() {
    $.ajax({
        url: rootUrl + "/api/GroupApi/GetEditGroupMasterByHospital",
        type: "GET",
        dataType: "json",
        success: function (response) {
            $('#ddlCompanyMaster').empty();
            $('#ddlCompanyMaster')
                .append($("<option></option>").val("0").text("Select"));
            for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                var GroupId = response[PCHeader].GroupId;
                var GroupName = response[PCHeader].GroupName;
                $('#ddlCompanyMaster')
                    .append($("<option></option>").val(GroupId).text(GroupName));
            }
        }
    });
}
function UpdateCompanyByBillNo() {
    var billNo = parseInt($('#txtCompanyBill').val());
    var CompanyName = $('#ddlCompanyMaster :selected').text();
    var CompanyID = parseInt($("#ddlCompanyMaster").val());
    if (CompanyID > 0) {
        $.ajax({
            url: "/Pharma/Dispense/UpdateCompanyByBillNo",
            type: "GET",
            dataType: "json",
            data: {
                BillNo: billNo,
                CompanyID: CompanyID,
                CompanyName: CompanyName
            },
            success: function (response) {
                alert(response);
            },
        });
    }
    else {
        alert("Please Select Company");
    }

}
function PagerClick(SelectedRow) {
    var row = SelectedRow.parentNode.parentNode;
    var pagenum = 1;
    var LastPage = parseInt(row.cells[4].innerHTML);

    if (row.cells[1].getElementsByTagName("input")[0].value != "") {
        pagenum = parseInt(row.cells[1].getElementsByTagName("input")[0].value);
        if (pagenum <= LastPage) {
            document.getElementById("hfCurrentPageIndex").value = pagenum;
            onclickGetReprintDetailsByDate();
        }
        else {
            document.getElementById("hfCurrentPageIndex").value = LastPage;
            onclickGetReprintDetailsByDate();
        }
    }

}
function PreviousClick() {
    var pageIndex = 1;
    if ($('#hfCurrentPageIndex').val() !== "") {
        pageIndex = parseInt($('#hfCurrentPageIndex').val());
        if (pageIndex > 1) {
            pageIndex = parseInt($('#hfCurrentPageIndex').val()) - 1;
            document.getElementById("hfCurrentPageIndex").value = pageIndex;
        }
        onclickGetReprintDetailsByDate();
    }
    else {
        document.getElementById("hfCurrentPageIndex").value = pageIndex;
        onclickGetReprintDetailsByDate();
    }
}
function NextClick(SelectedRow) {
    var row = SelectedRow.parentNode.parentNode;
    var LastPage = parseInt(row.cells[4].innerHTML);
    var pageIndex = 2;
    if ($('#hfCurrentPageIndex').val() !== "")
        pageIndex = parseInt($('#hfCurrentPageIndex').val());
    else
        document.getElementById("hfCurrentPageIndex").value = 1;
    if (pageIndex <= LastPage) {
        pageIndex = parseInt($('#hfCurrentPageIndex').val());
        if (pageIndex != LastPage)
            pageIndex = parseInt($('#hfCurrentPageIndex').val()) + 1;
        document.getElementById("hfCurrentPageIndex").value = pageIndex;
        onclickGetReprintDetailsByDate();
    }
    else {
        document.getElementById("hfCurrentPageIndex").value = LastPage;
        onclickGetReprintDetailsByDate();
    }
}
function OnPageSzieChage() {
    onclickGetReprintDetailsByDate();
}