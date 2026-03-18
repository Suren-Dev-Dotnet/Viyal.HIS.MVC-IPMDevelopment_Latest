$(document).ready(function () {
    GetuserDetailsByHospitalId();
    GetuserDetailsByHospitalIdforApporval();
    GetFeaturesByRole();

});
function SearchStadDrug() {
    $("#txtStockBrandSearch").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: "/Pharma/StockAdjust/GetDrugFromDrugMasterByclinic",
                type: "GET",
                data: {
                    SearchTearm: request.term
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
            $("#txtStockBrandSearch").val(ui.item.label);
        },
        select: function (event, ui) {
            // $("#txtDrugSearch").prop('disabled', true);
            $("#txtStockBrandSearch").val(ui.item.label);
            var DrugCode = parseInt(ui.item.value);
            $("#hidStockAdjustDrugID").val(DrugCode);
            GetStockAdjustCurretntStockByDrugCode(DrugCode);
            return false;
        },
        minLength: 0
    });
}
function LoadMoreStock() {
    var DrugCode = parseFloat($("#hidStockAdjustDrugID").val());
    if (DrugCode !== 'NaN') {
        GetLoadMoreCurrentStockByDrugCodeByCosting(DrugCode);
    }
    else {
        alert('Please Select Drug');
    }
}
function GetStockAdjustCurretntStockByDrugCode(DrugCode) {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    $.ajax({
        url: "/Pharma/StockAdjust/GetCurrentStockByDrugCodeByCosting",
        type: "GET",
        data: {
            DrugCode: DrugCode,
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                //$("#tblStadDrugSales tbody").empty();
                var html = "";
                var table = document.getElementById("tblStadDrugSales");
                var tableForBatch = document.getElementById("tblSelectBatchAdjustment");
                var tbodyRowCount = table.tBodies[0].rows.length;
                var tbodyRowCountBatch = tableForBatch.tBodies[0].rows.length;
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
                        var PH_CUR_STOCK_STORENAME = response[PCHeader].PH_CUR_STOCK_STORENAME;
                        /*var Sno = PCHeader + 1;*/
                        var Sno = tbodyRowCount + 1;


                        var existingRow = $('#tblStadDrugSales tr[data-id="' + PH_CUR_DRUGCODE + '"]')
                            .filter(function () {
                                return $(this).find('input.batch').val() === PH_CUR_STOCK_BATCHNO &&
                                    $(this).find('td').eq(2).text().trim() === PH_CUR_STOCK_STORENAME;
                            });

                        if (existingRow.length > 0) {
                            // If duplicate, notify and skip adding this row
                            alert("This drug with the same batch number is already added.");
                            continue; // Skip to the next iteration
                        }



                        html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\"><td>" + Sno + "</td>";//0
                        html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";//1
                        html += "<td>" + PH_CUR_STOCK_STORENAME + "</td>";//2
                        html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";//3
                        html += "<td><input class='form-control batch'  value='" + PH_CUR_STOCK_BATCHNO + "' type=\"Text\" disabled/> </td>";//4
                        html += "<td><input class='form-control batch' value='" + ExpiryDt + "' type=\"Text\" /> </td>";//5
                        html += "<td><input class='form-control rate' value='" + PH_CUR_STOCK + "' type=\"Text\"  onkeypress='return isNumberKey(event)'/></td>";//6
                        html += "<td><input class='form-control rate'  value='" + PH_CUR_STOCK_PURCHCOST + "' type=\"Text\"  onkeypress='return isNumberAndDecimal(this,event)'/> </td>";//7
                        html += "<td><input class='form-control rate'  value='" + PH_CUR_STOCK_BILLINGPRICE + "' type=\"Text\"  onkeypress='return isNumberAndDecimal(this,event)'/> </td>";//8
                        html += "<td style='display:none;'>" + PH_CUR_STOCK_BATCHNO + "</td>";//9
                        html += "<td style='display:none;'>" + ExpiryDt + "</td>";//10
                        html += "<td style='display:none;'>" + PH_CUR_STOCK + "</td>";//11
                        html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";//12
                        html += "<td style='display:none;'>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";//13
                        //html += "<td> <img src='/images/DELETE-32.png'  onclick='return DeleteStockOrdersRow(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";
                        html += "<td><textarea class='form-control user-comment' placeholder='User comment' rows='2' maxlength='200' style='resize: none;'></textarea></td>";//14

                      
                        html += "</td > ";//8
                        html += "</tr>";
                    }
                }
                else
                {
                    $("#tblSelectBatchAdjustment tbody").empty();
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        var PH_CUR_DRUGCODE = response[PCHeader].PH_CUR_DRUGCODE;
                        var PH_CUR_DRUGBRANDNAME = response[PCHeader].PH_CUR_DRUGBRANDNAME;
                        var PH_CUR_STOCK_EXPIRYDT = response[PCHeader].PH_CUR_STOCK_EXPIRYDT;
                        var PH_CUR_STOCK_BILLINGPRICE = response[PCHeader].PH_CUR_STOCK_BILLINGPRICE;
                        var PH_CUR_STOCK_BATCHNO = response[PCHeader].PH_CUR_STOCK_BATCHNO;
                        var PH_CUR_STOCK = response[PCHeader].PH_CUR_STOCK;

                        var PH_ITEM_DRUG_VAT = response[PCHeader].PH_ITEM_DRUG_VAT;
                        var PH_CUR_STOCK_STORENAME = response[PCHeader].PH_CUR_STOCK_STORENAME;
                        var PH_CUR_STOCK_PURCHCOST = response[PCHeader].PH_CUR_STOCK_PURCHCOST;
                        var Sno = PCHeader + 1;


                  

                        // var PH_CUR_STOCKUOM = response[PCHeader].PH_CUR_STOCKUOM;
                        //var PH_ITEM_HSNCODE = response[PCHeader].PH_ITEM_HSNCODE;
                        // var PH_CUR_STOCK_PURCHCOST = response[PCHeader].PH_CUR_STOCK_PURCHCOST;
                        html += "<tr  onclick='SelectedStockAdjustmentBatchChange(this)' data-id=\"" + PH_CUR_DRUGCODE + "\">";
                        html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";
                        html += "<td>" + Sno + "</td>";
                        html += "<td>" + PH_CUR_STOCK_STORENAME + "</td>";
                        html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
                        html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";
                        html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";
                        html += "<td>" + PH_CUR_STOCK + "</td>";
                        html += "<td>" + PH_CUR_STOCK_PURCHCOST + "</td>";
                        html += "<td>" + PH_CUR_STOCK_BILLINGPRICE + "</td></tr>";

                        $("#tblSelectBatchAdjustment tbody").append(html);
                        html = "";
                    }
                    $("#Modal-SelectBatch").modal('show');

                }
                
                $("#tblStadDrugSales tbody").append(html);
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}


//function GetStockAdjustCurrentStockByDrugCodeandBatch(DrugCode, Batch) {
//    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
//    $.ajax({
//        url: "/Pharma/StockAdjust/GetCurrentStockByDrugandBatchByCosting",
//        type: "GET",
//        data: {
//            DrugCode: DrugCode,
//            Batch: Batch
//        },
//        dataType: "json",
//        beforeSend: function () { $("#loading").css("display", "block"); },
//        success: function (response) {
//            if (response.length > 0) {
//                var html = "";
//                var table = document.getElementById("tblStadDrugSales");
//                var tbodyRowCount = table.tBodies[0].rows.length;

//                // Create a Set to store unique drug names
//                let drugNames = new Set();

//                // Filter response by unique drug names
//                let filteredResponse = response.filter(item => {
//                    if (!drugNames.has(item.PH_CUR_DRUGBRANDNAME)) {
//                        drugNames.add(item.PH_CUR_DRUGBRANDNAME);
//                        return true; // Keep unique drug names
//                    }
//                    return false; // Skip duplicates
//                });

//                // Loop through the filtered response
//                filteredResponse.forEach((item, index) => {
//                    var PH_CUR_DRUGCODE = item.PH_CUR_DRUGCODE;
//                    var PH_CUR_DRUGBRANDNAME = item.PH_CUR_DRUGBRANDNAME;
//                    var PH_CUR_STOCK_EXPIRYDT = item.PH_CUR_STOCK_EXPIRYDT;
//                    var PH_CUR_STOCK_BILLINGPRICE = item.PH_CUR_STOCK_BILLINGPRICE;
//                    var PH_CUR_STOCK_BATCHNO = item.PH_CUR_STOCK_BATCHNO;
//                    var PH_CUR_STOCK = item.PH_CUR_STOCK;

//                    var PH_CUR_STOCK_PURCHCOST = item.PH_CUR_STOCK_PURCHCOST;
//                    var ExpiryDt = item.ExpiryDt;
//                    var PH_CUR_STOCK_STORENAME = item.PH_CUR_STOCK_STORENAME;

//                    var existingRow = $('#tblStadDrugSales tr[data-id="' + PH_CUR_DRUGCODE + '"]')
//                        .filter(function () {
//                            return $(this).find('input.batch').val() === PH_CUR_STOCK_BATCHNO;
//                        });

//                    if (existingRow.length > 0) {
//                        // If duplicate, notify and skip adding this row
//                        alert("This drug with the same batch number is already added.");
//                        return; // Skip this iteration
//                    }

//                    var Sno = tbodyRowCount + index + 1;
//                    html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\"><td>" + Sno + "</td>";
//                    html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";
//                    html += "<td>" + PH_CUR_STOCK_STORENAME + "</td>";
//                    html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";
//                    html += "<td><input class='form-control batch' value='" + PH_CUR_STOCK_BATCHNO + "' type='text' disabled/> </td>";
//                    html += "<td><input class='form-control batch' value='" + ExpiryDt + "' type='text' /> </td>";
//                    html += "<td><input class='form-control rate' value='" + PH_CUR_STOCK + "' type='text' onkeypress='return isNumberKey(event)'/></td>";
//                    html += "<td><input class='form-control rate' value='" + PH_CUR_STOCK_PURCHCOST + "' type='text' onkeypress='return isNumberAndDecimal(this,event)'/></td>";
//                    html += "<td><input class='form-control rate' value='" + PH_CUR_STOCK_BILLINGPRICE + "' type='text' onkeypress='return isNumberAndDecimal(this,event)'/></td>";
//                    html += "<td><textarea class='form-control comment' placeholder='comments' rows='2' maxlength='200'></textarea></td>";
//                    html += "</tr>";
//                });

//                $("#tblStadDrugSales tbody").append(html);
//            }
//        },
//        complete: function () { $("#loading").css("display", "none"); }
//    });
//    return false;
//}


function GetStockAdjustCurrentStockByDrugCodeandBatch(DrugCode, Batch, StoreName) {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    $.ajax({
        url: "/Pharma/StockAdjust/GetCurrentStockByDrugandBatchByCosting",
        type: "GET",
        data: {
            DrugCode: DrugCode,
            Batch: Batch,
            StoreName: StoreName
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                //$("#tblStadDrugSales tbody").empty();
                    var html = "";
                    var table = document.getElementById("tblStadDrugSales");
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
                        var PH_CUR_STOCK_STORENAME = response[PCHeader].PH_CUR_STOCK_STORENAME;


                        var existingRow = $('#tblStadDrugSales tr[data-id="' + PH_CUR_DRUGCODE + '"]')
                            .filter(function () {
                                return $(this).find('input.batch').val() === PH_CUR_STOCK_BATCHNO &&
                                    $(this).find('td').eq(2).text().trim() === PH_CUR_STOCK_STORENAME;

                            });

                        if (existingRow.length > 0) {
                            // If duplicate, notify and skip adding this row
                            alert("This drug with the same batch number is already added.");
                            continue; // Skip to the next iteration
                        }


                        //var Sno = PCHeader + 1;
                        var Sno = tbodyRowCount + 1;
                        html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\"><td>" + Sno + "</td>";//0
                        html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";//1
                        html += "<td>" + PH_CUR_STOCK_STORENAME + "</td>";//2
                        html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";//3
                        html += "<td><input class='form-control batch'  value='" + PH_CUR_STOCK_BATCHNO + "' type=\"Text\" disabled/> </td>";//4
                        html += "<td><input class='form-control batch' value='" + ExpiryDt + "' type=\"Text\" /> </td>";//5
                        html += "<td><input class='form-control rate' value='" + PH_CUR_STOCK + "' type=\"Text\"  onkeypress='return isNumberKey(event)'/></td>";//6
                        html += "<td><input class='form-control rate'  value='" + PH_CUR_STOCK_PURCHCOST + "' type=\"Text\"  onkeypress='return isNumberAndDecimal(this,event)'/> </td>";//7
                        html += "<td><input class='form-control rate'  value='" + PH_CUR_STOCK_BILLINGPRICE + "' type=\"Text\"  onkeypress='return isNumberAndDecimal(this,event)'/> </td>";//8
                        html += "<td style='display:none;'>" + PH_CUR_STOCK_BATCHNO + "</td>";//9
                        html += "<td style='display:none;'>" + ExpiryDt + "</td>";//10
                        html += "<td style='display:none;'>" + PH_CUR_STOCK + "</td>";//11
                        html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";//12
                        html += "<td style='display:none;'>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";//13
                        html += "<td><textarea class='form-control comment' placeholder='User comments' rows='2' maxlength='200' style='resize: none;'></textarea></td>"; //9
                        html += "<td style='display:none;'><textarea class='form-control approver-comment' placeholder='Approver comment ...' rows='2' maxlength='200'></textarea></td>"; //15

                        //html += "<td> <img src='/images/DELETE-32.png'  onclick='return DeleteStockOrdersRow(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";


                        html += "</td > ";//8
                        html += "</tr>";
                    }
                    $("#tblStadDrugSales tbody").append(html);
                }
                    else {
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
                        var PH_CUR_STOCK_STORENAME = response[PCHeader].PH_CUR_STOCK_STORENAME;


                        var existingRow = $('#tblStadDrugSales tr[data-id="' + PH_CUR_DRUGCODE + '"]')
                            .filter(function () {
                                return $(this).find('input.batch').val() === PH_CUR_STOCK_BATCHNO;
                            });

                        if (existingRow.length > 0) {
                            // If duplicate, notify and skip adding this row
                            alert("This drug with the same batch number is already added.");
                            continue; // Skip to the next iteration
                        }


                        //var Sno = PCHeader + 1;
                        var Sno = tbodyRowCount + 1;
                        html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\"><td>" + Sno + "</td>";//0
                        html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";//1
                        html += "<td>" + PH_CUR_STOCK_STORENAME + "</td>";//2
                        html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";//3
                        html += "<td><input class='form-control batch'  value='" + PH_CUR_STOCK_BATCHNO + "' type=\"Text\" disabled/> </td>";//4
                        html += "<td><input class='form-control batch' value='" + ExpiryDt + "' type=\"Text\" /> </td>";//5
                        html += "<td><input class='form-control rate' value='" + PH_CUR_STOCK + "' type=\"Text\"  onkeypress='return isNumberKey(event)'/></td>";//6
                        html += "<td><input class='form-control rate'  value='" + PH_CUR_STOCK_PURCHCOST + "' type=\"Text\"  onkeypress='return isNumberAndDecimal(this,event)'/> </td>";//7
                        html += "<td><input class='form-control rate'  value='" + PH_CUR_STOCK_BILLINGPRICE + "' type=\"Text\"  onkeypress='return isNumberAndDecimal(this,event)'/> </td>";//8
                        html += "<td style='display:none;'>" + PH_CUR_STOCK_BATCHNO + "</td>";//9
                        html += "<td style='display:none;'>" + ExpiryDt + "</td>";//10
                        html += "<td style='display:none;'>" + PH_CUR_STOCK + "</td>";//11
                        html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";//12
                        html += "<td style='display:none;'>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";//13
                        html += "<td><textarea class='form-control comment' placeholder='User comment' rows='2' maxlength='200'></textarea></td>"; //9
                        html += "<td style='display:none;'><textarea class='form-control approver-comment' placeholder='Approver comment' rows='2' maxlength='200'></textarea></td>"; //15

                        //html += "<td> <img src='/images/DELETE-32.png'  onclick='return DeleteStockOrdersRow(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";


                        html += "</td > ";//8
                        html += "</tr>";
                    }
                    $("#tblStadDrugSales tbody").append(html);
                }
               
            }
           
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function GetLoadMoreCurrentStockByDrugCodeByCosting(DrugCode) {
    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    $.ajax({
        url: "/Pharma/StockAdjust/GetLoadMoreCurrentStockByDrugCodeByCosting",
        type: "GET",
        data: {
            DrugCode: DrugCode,
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                $("#tblStadDrugSales tbody").empty();
                var html = "";
                var table = document.getElementById("tblStadDrugSales");
                var tbodyRowCount = table.tBodies[0].rows.length;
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
                    var PH_CUR_STOCK_STORENAME = response[PCHeader].PH_CUR_STOCK_STORENAME;
                    var Sno = PCHeader + 1;
                    html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\"><td>" + Sno + "</td>";//0
                    html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";//1
                    html += "<td>" + PH_CUR_STOCK_STORENAME + "</td>";//2
                    html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";//3
                    html += "<td><input class='form-control batch' value='" + PH_CUR_STOCK_BATCHNO + "' type=\"Text\" disabled/> </td>";//4
                    html += "<td><input class='form-control batch' value='" + ExpiryDt + "' type=\"Text\" /> </td>";//5
                    html += "<td><input class='form-control rate' value='" + PH_CUR_STOCK + "' type=\"Text\"  onkeypress='return isNumberKey(event)'/></td>";//6
                    html += "<td><input class='form-control rate' value='" + PH_CUR_STOCK_PURCHCOST + "' type=\"Text\"  onkeypress='return isNumberAndDecimal(this,event)'/> </td>";//7
                    html += "<td><input class='form-control rate' value='" + PH_CUR_STOCK_BILLINGPRICE + "' type=\"Text\"  onkeypress='return isNumberAndDecimal(this,event)'/> </td>";//8
                    html += "<td style='display:none;'>" + PH_CUR_STOCK_BATCHNO + "</td>";//9
                    html += "<td style='display:none;'>" + ExpiryDt + "</td>";//10
                    html += "<td style='display:none;'>" + PH_CUR_STOCK + "</td>";//11
                    html += "<td style='display:none;'>" + PH_CUR_STOCK_PURCHCOST + "</td>";//12
                    html += "<td style='display:none;'>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";//13
                    //html += "<td> <img src='/images/DELETE-32.png'  onclick='return DeleteStockOrdersRow(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";
                    html += "<td><textarea class='form-control comment' placeholder='User comment ...' rows='2' maxlength='200'></textarea></td>"; //9
                    html += "<td style='display:none;'><textarea class='form-control approver-comment' placeholder='Approval comment ...' rows='2' maxlength='200'></textarea></td>"; //15
               
                    html += "</td > ";//8
                    html += "</tr>";
                }
                $("#tblStadDrugSales tbody").append(html);
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function SelectedStockAdjustmentBatchChange(selectedrow) {
    var myrow = selectedrow.rowIndex;
    var DrugCode = selectedrow.cells[0].innerHTML;
    var StoreName = selectedrow.cells[2].innerHTML;
    var Batch = selectedrow.cells[4].innerHTML;
    GetStockAdjustCurrentStockByDrugCodeandBatch(DrugCode, Batch, StoreName);
    //  $('#modal-default').modal().hide();
    $("#Modal-SelectBatch").modal('hide');
}
function isNumberKey(evt) {
    var charCode = (evt.which) ? evt.which : event.keyCode
    if (charCode > 32 && (charCode < 48 || charCode > 57) || (charCode == 32))

        return false;

    return true;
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
function ValidateDate(dtValue) {
    var dtRegex = new RegExp(/^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$/);
    return dtRegex.test(dtValue);
}


function SelectStockAdjustBindApproval(isApproved) {
    //var ObjectDetails = new Object();
    var ObjectDetails = [];
    var ErrorMsg = "";
    var isCheckboxChecked = false; 
    /*var row = SelectedRow.parentNode.parentNode;*/
    var table = document.getElementById("tblStadDrugSalesApproval");
    var rows = table.getElementsByTagName("tbody")[0].getElementsByTagName("tr");
    for (var i = 0; i < rows.length; i++) {

        var row = rows[i];

        var checkbox = row.querySelector(".row-checkbox");


        if (checkbox && checkbox.checked) {
            isCheckboxChecked = true; // At least one checkbox is selected
            var IsAction = row.getAttribute("data-action");
            if (!IsAction) {
                ErrorMsg += "\n - Please select either Accept or Reject for the drug: " + row.cells[4].innerHTML;
                continue;
            }

            //var rowIndex = SelectedRow.rowIndex;
            var DrugName = row.cells[4].innerHTML;
            var DrugDetails = {};
            var Batch = row.cells[5].getElementsByTagName("input")[0].value;

            if (Batch !== "") {
                DrugDetails.AfterBatch = Batch;
            } else {
                ErrorMsg += "\n - Please Enter Batch for: " + DrugName;
            }
            var RefNumber = $("#lblRefNumber").text();
            DrugDetails.RefNumber = RefNumber;
            var Expiry = row.cells[7].getElementsByTagName("input")[0].value;
            if (Expiry !== "") {
                if (ValidateDate(Expiry) == false) {
                    ErrorMsg += "\n - Wrong Date Format for: " + DrugName;
                } else {
                    DrugDetails.AfterExpiry = Expiry;
                }
            } else {
                ErrorMsg += "\n - Please Enter Expiry for: " + DrugName;
            }

            var Stock = row.cells[9].getElementsByTagName("input")[0].value;
            if (Stock !== "") {
                DrugDetails.AfterStock = parseInt(Stock);
            } else {
                ErrorMsg += "\n - Please Enter Stock for: " + DrugName;
            }

            var Rate = row.cells[11].getElementsByTagName("input")[0].value;
            if (Rate !== "") {
                DrugDetails.AfterCost = parseFloat(Rate);
            } else {
                ErrorMsg += "\n - Please Enter Rate for: " + DrugName;
            }

            var MRP = row.cells[13].getElementsByTagName("input")[0].value;
            if (MRP !== "") {
                DrugDetails.AfterMRP = parseFloat(MRP);
            } else {
                ErrorMsg += "\n - Please Enter MRP for: " + DrugName;
            }

            var User_comments = row.cells[19].getElementsByTagName("textarea")[0].value;
            if (User_comments !== "") {
                DrugDetails.User_comments = User_comments;
            } else {
                ErrorMsg += "\n - Please Enter Reason for your drug"
            }
            var Approver_Comments = row.cells[20].getElementsByTagName("textarea")[0].value;
            if (Approver_Comments !== "") {
                DrugDetails.Approver_Comments = Approver_Comments;
            }

           

            DrugDetails.BeforeBatch = row.cells[14].innerHTML;
            DrugDetails.BeforeExpiry = row.cells[15].innerHTML;
            DrugDetails.BeforeStock = parseInt(row.cells[16].innerHTML);
            DrugDetails.BeforeCost = parseFloat(row.cells[17].innerHTML);
            DrugDetails.BeforeMRP = parseFloat(row.cells[18].innerHTML);
            DrugDetails.DrugCode = parseInt(row.cells[2].innerHTML);
            DrugDetails.StoreName = row.cells[3].innerHTML;
            DrugDetails.IsApproved = isApproved;
            DrugDetails.IsAction = IsAction;
            ObjectDetails.push(DrugDetails);
        }
    }
        if (!isCheckboxChecked) {
            alert("Please select a checkbox before saving & verifying.");
            return; // Exit the function early
        }
    if (ErrorMsg === "") {
        if (isApproved) {
            // Show the modal for verification

            //$('#modal-StockAdjustmentVerifyBy').data('selectedRow', SelectedRow);
            $('#modal-StockAdjustmentApproveVerifyBy').data('ObjectDetails', ObjectDetails); // Store the array in the modal

            $('#modal-StockAdjustmentApproveVerifyBy').data('isApproved', isApproved); // Store isApproved value

            $('#modal-StockAdjustmentApproveVerifyBy').modal({
                backdrop: 'static',
                keyboard: false
            });
            // You can perform additional operations specific to approved flow if needed
        } else {
            // Proceed with the other flow if not approved
            $.ajax({
                url: "/Pharma/StockAdjust/SaveStockAdjustmentForApproval",
                type: 'post',
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify(ObjectDetails),
                dataType: "json",
                beforeSend: function () { $("#loading").css("display", "block"); },
                success: function (response) {
                    if (response > 0) {
                        alert("saved successfuly");
                        //window.location.reload(true);
                    }
                    else if (response == "Error processing some drugs.") {
                        alert("please approve the drug before save!")
                    }
                    console.log(ObjectDetails); // Log the response from the server for debugging

                    $("#tblStadDrugSalesApproval tbody").empty();
                },
                complete: function () { $("#loading").css("display", "none"); }
            });
        }
    } else {
        alert(ErrorMsg);
    }
 }

function SelectStockAdjustBindNormal(isApproved) {
    //var ObjectDetails = new Object();
    var ObjectDetails = [];
    var ErrorMsg = "";
    /*var row = SelectedRow.parentNode.parentNode;*/
    var table = document.getElementById("tblStadDrugSales");
    var rows = table.getElementsByTagName("tbody")[0].getElementsByTagName("tr");
    for (var i = 0; i < rows.length; i++) {

        var row = rows[i];

        //var checkbox = row.querySelector(".row-checkbox");
        //if (!checkbox || !checkbox.checked) {
        //    continue; // Skip this row if the checkbox is not checked
        //}

        //var action = row.getAttribute("data-action");
        //if (!action) {
        //    ErrorMsg += "\n - Please Accept or Reject the drug: " + row.cells[3].innerHTML;
        //    continue;
        //}

        //var rowIndex = SelectedRow.rowIndex;
        var DrugDetails = {};
        var DrugName = row.cells[3].innerHTML;
        if (DrugName !== "") {
            DrugDetails.DrugName = DrugName;
        }
        var Batch = row.cells[4].getElementsByTagName("input")[0].value;

        if (Batch !== "") {
            DrugDetails.AfterBatch = Batch;
        } else {
            ErrorMsg += "\n - Please Enter Batch for: " + DrugName;
        }

        var Expiry = row.cells[5].getElementsByTagName("input")[0].value;
        if (Expiry !== "") {
            if (ValidateDate(Expiry) == false) {
                ErrorMsg += "\n - Wrong Date Format for: " + DrugName;
            } else {
                DrugDetails.AfterExpiry = Expiry;
            }
        } else {
            ErrorMsg += "\n - Please Enter Expiry for: " + DrugName;
        }

        var Stock = row.cells[6].getElementsByTagName("input")[0].value;
        if (Stock !== "") {
            DrugDetails.AfterStock = parseInt(Stock);
        } else {
            ErrorMsg += "\n - Please Enter Stock for: " + DrugName;
        }

        var Rate = row.cells[7].getElementsByTagName("input")[0].value;
        if (Rate !== "") {
            DrugDetails.AfterCost = parseFloat(Rate);
        } else {
            ErrorMsg += "\n - Please Enter Rate for: " + DrugName;
        }

        var MRP = row.cells[8].getElementsByTagName("input")[0].value;
        if (MRP !== "") {
            DrugDetails.AfterMRP = parseFloat(MRP);
        } else {
            ErrorMsg += "\n - Please Enter MRP for: " + DrugName;
        }

        var User_comments = row.cells[14].getElementsByTagName("textarea")[0].value;
        if (User_comments !== "") {
            DrugDetails.User_comments = User_comments;
        } else {
            ErrorMsg += "\n - Please Enter Reason for your drug"
        }
        //var Approver_Comments = row.cells[15].getElementsByTagName("textarea")[0].value;
        //if (Approver_Comments !== "") {
        //    DrugDetails.Approver_Comments = Approver_Comments;
        //}

        // else {
        //    ErrorMsg += "\n - Please Enter Reason for your drug"
        //}

        DrugDetails.BeforeBatch = row.cells[9].innerHTML;
        DrugDetails.BeforeExpiry = row.cells[10].innerHTML;
        DrugDetails.BeforeStock = parseInt(row.cells[11].innerHTML);
        DrugDetails.BeforeCost = parseFloat(row.cells[12].innerHTML);
        DrugDetails.BeforeMRP = parseFloat(row.cells[13].innerHTML);
        DrugDetails.DrugCode = parseInt(row.cells[1].innerHTML);
        DrugDetails.StoreName = row.cells[2].innerHTML;
        DrugDetails.IsApproved = isApproved;
        //DrugDetails.action = action
        ObjectDetails.push(DrugDetails);
    }
    if (ErrorMsg === "") {
        if (isApproved) {
            // Show the modal for verification

            //$('#modal-StockAdjustmentVerifyBy').data('selectedRow', SelectedRow);
            $('#modal-StockAdjustmentVerifyBy').data('ObjectDetails', ObjectDetails); // Store the array in the modal

            $('#modal-StockAdjustmentVerifyBy').data('isApproved', isApproved); // Store isApproved value

            $('#modal-StockAdjustmentVerifyBy').modal({
                backdrop: 'static',
                keyboard: false
            });
            // You can perform additional operations specific to approved flow if needed
        } else {
            // Proceed with the other flow if not approved
            $.ajax({
                url: "/Pharma/StockAdjust/SaveStockAdjustment",
                type: 'post',
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify(ObjectDetails),
                dataType: "json",
                beforeSend: function () { $("#loading").css("display", "block"); },
                success: function (response) {
                    if (response > 0  || response=="Save Success") {
                        alert("saved successfuly");
                        $('#txtStockBrandSearch').val("");
                    }
                    else if (response == "Error processing some drugs.") {
                        alert("please approve the drug before save!")
                    }
                    console.log(ObjectDetails); // Log the response from the server for debugging

                    $("#tblStadDrugSales tbody").empty();
                    $('#txtStockBrandSearch').val("");
                },
                complete: function () { $("#loading").css("display", "none"); }
            });
        }
    } else {
        alert(ErrorMsg);
    }
}

function SelectStockAdjustBind(isApproved) {
    if ($("#lblRefNumber").text().trim() !== "")
        SelectStockAdjustBindApproval(isApproved);
    else
        SelectStockAdjustBindNormal(isApproved);
}

function OpenStockAdjustment() {
    GetStockAdjustment();
    $("#ModalStockAdjustment").modal({
        backdrop: 'static',
        keyboard: false
    });
}


function GetStockAdjustment() {
    $.ajax({
        url: "/Pharma/StockAdjust/GetStockAdjustment",
        type: "GET",
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                $("#tblStockSelect tbody").empty();
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    var PH_ITEM_DRUGNAME_BRAND = response[PCHeader].PH_ITEM_DRUGNAME_BRAND;
                    var AfterBatch = response[PCHeader].AfterBatch;
                    var AfterExpiry = response[PCHeader].AfterExpiry;
                    var AfterStock = response[PCHeader].AfterStock;
                    var AfterCost = response[PCHeader].AfterCost;
                    var AfterMRP = response[PCHeader].AfterMRP;
                    var StoreName = response[PCHeader].StoreName;
                    var Status = response[PCHeader].Status;
                    var IsApproved = response[PCHeader].IsApproved;
                    var BeforeBatch = response[PCHeader].BeforeBatch;
                    var BeforeExpiry = response[PCHeader].BeforeExpiry;
                    var BeforeStock = response[PCHeader].BeforeStock;
                    var BeforeCost = response[PCHeader].BeforeCost;
                    var BeforeMRP = response[PCHeader].BeforeMRP;
                    var DrugCode = response[PCHeader].DrugCode;
                    html += "<tr><td>" + Sno + "</td>";//0
                    html += "<td>" + StoreName + "</td>";//1
                    html += "<td>" + PH_ITEM_DRUGNAME_BRAND + "</td>";//2
                    html += "<td>" + AfterBatch + "</td>";//3
                    html += "<td>" + AfterExpiry + "</td>";//4
                    html += "<td>" + AfterStock + "</td>";//5
                    html += "<td>" + AfterCost + "</td>";//6
                    html += "<td>" + AfterMRP + "</td>";//7
                    html += "<td>" + Status + "</td>";//8
                    if (IsApproved == false)
                        html += "<td><button class='btn btn-outline-primary' type='button' onclick='return SelectStockAdjustment(this)'>Select</button></td>";//9
                    else
                        html += "<td></td>";//9
                    html += "<td style='display:none;'>" + DrugCode + "</td>";//10
                    html += "<td style='display:none;'>" + BeforeBatch + "</td>";//11
                    html += "<td style='display:none;'>" + BeforeExpiry + "</td>";//12
                    html += "<td style='display:none;'>" + BeforeStock + "</td>";//13
                    html += "<td style='display:none;'>" + BeforeCost + "</td>";//14
                    html += "<td style='display:none;'>" + BeforeMRP + "</td>";//15
                    html += "<td style='display:none;'>" + IsApproved + "</td>";//16
                    html += "</tr > ";
                }
                $("#tblStockSelect tbody").append(html);
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}
function SelectStockAdjustment(SelectedRow) {
    $("#tblStadDrugSales tbody").empty();
    var row = SelectedRow.parentNode.parentNode;
    var rowIndex = SelectedRow.rowIndex;
    var PH_ITEM_DRUGNAME_BRAND = row.cells[2].innerHTML;
    var AfterBatch = row.cells[3].innerHTML;
    var AfterExpiry = row.cells[4].innerHTML;
    var AfterStock = row.cells[5].innerHTML;
    var AfterCost = row.cells[6].innerHTML;
    var AfterMRP = row.cells[7].innerHTML;
    var StoreName = row.cells[1].innerHTML;
    var Status = row.cells[8].innerHTML;
    var IsApproved = row.cells[16].innerHTML;
    var BeforeBatch = row.cells[11].innerHTML;
    var BeforeExpiry = row.cells[12].innerHTML;
    var BeforeStock = row.cells[13].innerHTML;
    var BeforeCost = row.cells[14].innerHTML;
    var BeforeMRP = row.cells[15].innerHTML;
    var DrugCode = row.cells[10].innerHTML;
    var html = "";
    html += "<tr data-id=\"" + DrugCode + "\"><td>" + 1 + "</td>";//0
    html += "<td style='display:none;'>" + DrugCode + "</td>";//1
    html += "<td>" + StoreName + "</td>";//2
    html += "<td>" + PH_ITEM_DRUGNAME_BRAND + "</td>";//3
    html += "<td><input class='form-control batch' value='" + AfterBatch + "' type=\"Text\" /> </td>";//4
    html += "<td><input class='form-control batch' value='" + AfterExpiry + "' type=\"Text\" /> </td>";//5
    html += "<td><input class='form-control rate' value='" + AfterStock + "' type=\"Text\"  onkeypress='return isNumberKey(event)'/></td>";//6
    html += "<td><input class='form-control rate' value='" + AfterCost + "' type=\"Text\"  onkeypress='return isNumberAndDecimal(this,event)'/> </td>";//7
    html += "<td><input class='form-control rate' value='" + AfterMRP + "' type=\"Text\"  onkeypress='return isNumberAndDecimal(this,event)'/> </td>";//8
    html += "<td style='display:none;'>" + BeforeBatch + "</td>";//9
    html += "<td style='display:none;'>" + BeforeExpiry + "</td>";//10
    html += "<td style='display:none;'>" + BeforeStock + "</td>";//11
    html += "<td style='display:none;'>" + BeforeCost + "</td>";//12
    html += "<td style='display:none;'>" + BeforeMRP + "</td>";//13
    html += "<td> <img src='/images/DELETE-32.png'  onclick='return DeleteStockOrdersRow(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'> </td> ";

    //html += "<td class='d-flex '><button class='btn btn-outline-primary px-1 mr-1' type='button' onclick='return SelectStockAdjustBind(false)'>Save</button> ";
   // html += "<button class='btn btn-outline-primary px-1' type='button' onclick='return SelectStockAdjustBind(true)'>Save & Approve</button>";
    html += "</td > ";//8
    html += "</tr>";
    $("#tblStadDrugSales tbody").append(html);
    $("#ModalStockAdjustment").modal('hide');
}
function GotoLogin() {
    try {
        window.location.href = "/Login/Login";
    }
    catch (e) {
    }
}
function GetStockAdjustmentuserPassword() {
    $('#txtStockAdjustmentPassword').prop("hidden", false);
    $('#txtStockAdjustmentPassword').val('');
}
function GetuserDetailsByHospitalId() {
    $.ajax({
        url: rootUrl + "/Pharma/StockAdjust/GetUserDetailsForStockAdjustmentByHospitalId",
        type: "GET",
        dataType: "json",
        success: function (response) {
            $.each(response, function (key, value) {
                $("#txtStockAdjustmentUserName").append($("<option></option>").val(value.UserSeqid).html(value.UserName));
            })
        }
    });
}
//function SaveStockAdjustmentUserName(SelectedRow) {
//    var password = $("#txtStockAdjustmentPassword").val();
//    if (password != "") {

//        var tblDrugSales = document.getElementById("tblStadDrugSales");             ///function submitPoll(id){
//        var rowtblDrugSales = tblDrugSales.rows.length;

//        var userId = parseFloat($("#txtStockAdjustmentUserName").val());
//        var orderId = 0;
//        var tblDrugSales = document.getElementById("tblStadDrugSales");
//        $.ajax({
//            url: rootUrl + "/Pharma/StockAdjust/IsUsernameCorrect/?UserId=" + userId + "&Password=" + password + "",
//            //url: rootUrl + "/api/StockAdjust/IsUsernameCorrect/?UserId=" + encodeURIComponent(userId) + "&Password=" + encodeURIComponent(password);
//            //url: rootUrl + "/api/StockAdjust/IsUsernameCorrect",
//            type: "Get",
//            contentType: "application/json",
//            dataType: "json",
//            //data: JSON.stringify({ UserId: userId, Password: password }),
//            success: function (response) {
//                if (response > 0) {
//                    var IsVerified = true;
//             var sendJsonData = {
//                        isVerified: IsVerified,
//                    };
//                    var ObjectDetails = new Object();
//                    var ErrorMsg = "";
//                    var row = SelectedRow.parentNode.parentNode;
//                    var rowIndex = SelectedRow.rowIndex;
//                    var DrugName = row.cells[3].innerHTML;
//                    var Batch = row.cells[4].getElementsByTagName("input")[0].value;
//                    if (Batch !== "")
//                        ObjectDetails.AfterBatch = Batch;
//                    else {
//                        ErrorMsg += "\n - Please Enter Batch for: " + DrugName + "";
//                    }
//                    var Expiry = row.cells[5].getElementsByTagName("input")[0].value;
//                    if (Expiry !== "") {
//                        if (ValidateDate(Expiry) == false) {
//                            ErrorMsg += "\n - Wrong Date Format for: " + DrugName + "";
//                        }
//                        else {
//                            ObjectDetails.AfterExpiry = Expiry;
//                        }
//                    }
//                    else {
//                        ErrorMsg += "\n - Please Enter Expiry for: " + DrugName + "";
//                    }
//                    var Stock = row.cells[6].getElementsByTagName("input")[0].value;
//                    if (Stock !== "") {
//                        ObjectDetails.AfterStock = parseInt(Stock);
//                    }
//                    else {
//                        ErrorMsg += "\n - Please Enter Stock for: " + DrugName + "";
//                    }
//                    var Rate = row.cells[7].getElementsByTagName("input")[0].value;
//                    if (Rate !== "") {
//                        ObjectDetails.AfterCost = parseFloat(Rate);
//                    }
//                    else {
//                        ErrorMsg += "\n - Please Enter Rate for: " + DrugName + "";
//                    }
//                    var MRP = row.cells[8].getElementsByTagName("input")[0].value;
//                    if (MRP !== "") {
//                        ObjectDetails.AfterMRP = parseFloat(MRP);
//                    }
//                    else {
//                        ErrorMsg += "\n - Please Enter MRP for: " + DrugName + "";
//                    }
//                    ObjectDetails.BeforeBatch = row.cells[9].innerHTML;
//                    ObjectDetails.BeforeExpiry = row.cells[10].innerHTML;
//                    ObjectDetails.BeforeStock = parseInt(row.cells[11].innerHTML);
//                    ObjectDetails.BeforeCost = parseFloat(row.cells[12].innerHTML);
//                    ObjectDetails.BeforeMRP = parseFloat(row.cells[13].innerHTML);
//                    ObjectDetails.DrugCode = parseInt(row.cells[1].innerHTML);
//                    ObjectDetails.StoreName = row.cells[2].innerHTML;
//                    ObjectDetails.IsApproved = isApproved;

//                    if (ErrorMsg === "") {
//                        $.ajax({
//                            url: "/Pharma/StockAdjust/SaveStockAdjustment",
//                            type: 'post',
//                            contentType: "application/json; charset=utf-8",
//                            data: JSON.stringify(ObjectDetails),
//                            dataType: "json",
//                            beforeSend: function () { $("#loading").css("display", "block"); },
//                            success: function (response) {
//                                $("#tblStadDrugSales tbody").empty();
//                            },
//                            complete: function () { $("#loading").css("display", "none"); }
//                        });
//                    }
//                    //$.ajax({
//                    //    url: "/api/LabWorkflowApi/ResultSave",
//                    //    type: 'post',
//                    //    contentType: "application/json; charset=utf-8",
//                    //    data: JSON.stringify(sendJsonData),
//                    //    dataType: "json",
//                    //    async: false,
//                    //    beforeSend: function () { $("#loading").css("display", "block"); },
//                    //    success: function (data) {
//                    //        SearchPatient();
//                    //    },
//                    //    complete: function () { $("#loading").css("display", "none"); },
//                    //    error: function () {
//                    //    }
//                    //});
//                    //$('#modal-LabResultEntry').modal('hide');
//                    $('#modal-StockAdjustmentVerifyBy').modal('hide');
//                    $("#txtStockAdjustmentPassword").val("");

//                }
//                else {
//                    alert("Please Enter the Valid Password");
//                    $("#txtStockAdjustmentPassword").val("");
//                }
//            }
//        })
//    }
//    else {
//        alert("Please Enter the Valid Password");
//        $("#txtStockAdjustmentPassword").val("");
//    }

//}
function SaveStockAdjustmentUserName() {
  
    var password = $("#txtStockAdjustmentPassword").val();
    var refnumber =1 
    if (password != "") {
        var tblDrugSales = document.getElementById("tblStadDrugSales");
        //var rowtblDrugSales = tblDrugSales.rows.length;
        var SelectedDetails = $('#modal-StockAdjustmentVerifyBy').data('ObjectDetails');
        var isApproved = $('#modal-StockAdjustmentVerifyBy').data('isApproved'); // Retrieve isApproved value
        var userId = parseFloat($("#txtStockAdjustmentUserName").val());
        if (!tblDrugSales) {
            alert("Could not find the relevant table.");
            return;
        }
        $.ajax({
            url: rootUrl + "/Pharma/StockAdjust/IsUsernameCorrect/?UserId=" + userId + "&Password=" + password,
            type: "Get",
            contentType: "application/json",
            dataType: "json",
            success: function (response) {
                if (response > 0) {
                    var IsVerified = true;
                    var sendJsonData = { isVerified: IsVerified };
                    //var ObjectDetails = new Object();
                    if (SelectedDetails && SelectedDetails.length > 0) {
                        //for (var i = 0; i < SelectedDetails.length; i++)
                        //{

                        //}
                        var ErrorMsg = "";

                        $.ajax({
                            url: "/Pharma/StockAdjust/SaveStockAdjustment",
                            type: 'post',
                            contentType: "application/json; charset=utf-8",
                            data: JSON.stringify(SelectedDetails),
                            dataType: "json",
                            beforeSend: function () { $("#loading").css("display", "block"); },
                            success: function (response) {
                                if (response > 0) {
                                    alert("saved Successfully")
                                    $('#txtStockBrandSearch').val("");
                                }
                                
                                $("#tblStadDrugSales tbody").empty();
                                $('#txtStockBrandSearch').val("");
                            },
                            complete: function () { $("#loading").css("display", "none"); }
                        });
                    }
                    else {
                        alert("No drug data available to save.")
                        $('#txtStockBrandSearch').val("");

                    }

                        $('#modal-StockAdjustmentVerifyBy').modal('hide');
                        $("#txtStockAdjustmentPassword").val("");
                    
                    }

                   else {
                    alert("Please Enter the Valid Password");
                    $("#txtStockAdjustmentPassword").val("");
                }
            }
        });
    } else {
        alert("Please Enter the Valid Password");
        $("#txtStockAdjustmentPassword").val("");
    }
}
function SaveStockAdjustmentUserNameApproval() {

    var password = $("#txtStockAdjustmentPasswordApproval").val(); 
    var refnumber = 1
    if (password != "") {
        var tblDrugSales = document.getElementById("tblStadDrugSales");
        //var rowtblDrugSales = tblDrugSales.rows.length;
        var SelectedDetails = $('#modal-StockAdjustmentApproveVerifyBy').data('ObjectDetails');
        var isApproved = $('#modal-StockAdjustmentApproveVerifyBy').data('isApproved'); // Retrieve isApproved value
        var userId = parseFloat($("#txtStockAdjustmentUserNameApproval").val());
       
        $.ajax({
            url: rootUrl + "/Pharma/StockAdjust/IsUsernameCorrect/?UserId=" + userId + "&Password=" + password,
            type: "Get",
            contentType: "application/json",
            dataType: "json",
            success: function (response) {
                if (response > 0) {
                    var IsVerified = true;
                    var sendJsonData = { isVerified: IsVerified };
                    //var ObjectDetails = new Object();
                    if (SelectedDetails && SelectedDetails.length > 0) {
                        //for (var i = 0; i < SelectedDetails.length; i++)
                        //{

                        //}
                        var ErrorMsg = "";

                        $.ajax({
                            url: "/Pharma/StockAdjust/SaveStockAdjustmentForApproval",
                            type: 'post',
                            contentType: "application/json; charset=utf-8",
                            data: JSON.stringify(SelectedDetails),
                            dataType: "json",
                            beforeSend: function () { $("#loading").css("display", "block"); },
                            success: function (response) {
                                if (response > 0 || response =="Save Success") {
                                    alert("saved Successfully")
                                    //window.location.reload(true); // Force a hard reload
                                    window.location = rootUrl + "/Pharmacy/DrugStock/DrugStock";

                                }

                                $("#tblStadDrugSalesApproval tbody").empty();
                            },
                            complete: function () { $("#loading").css("display", "none"); }
                        });
                    }
                    else {
                        alert("No drug data available to save.")
                    }

                    $('#modal-StockAdjustmentApproveVerifyBy').modal('hide');
                    $("#txtStockAdjustmentPassword").val("");

                }

                else {
                    alert("Please Enter the Valid Password");
                    $("#txtStockAdjustmentPassword").val("");
                }
            }
        });
    } else {
        alert("Please Enter the Valid Password");
        $("#txtStockAdjustmentPassword").val("");
    }
}

function CancelStockAdjustmentUserName() {
    $('#txtStockAdjustmentPassword').val("");
    $('#txtStockBrandSearch').val("");
}
function DeleteStockOrdersRow(Selectedrow) {
    // Get the row containing the button
    var myrow = Selectedrow.parentNode.parentNode;

    // Delete the row from the table
    document.getElementById("tblStadDrugSales").deleteRow(myrow.rowIndex);
    console.log("Deleted row:", myrow);
}

function OpenApprovalStockAdjustment() {
    GetApproveStockAdjustment();
    $("#ModalApproveStockAdjustment").modal({
        backdrop: 'static',
        keyboard: false
    });
}

function GetApproveStockAdjustment() {
    $.ajax({
        url: "/Pharma/StockAdjust/GetStockAdjustmentForApproval",
        type: "GET",
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.length > 0) {
                var html = "";
                var Sno = 0;
                $("#tblApporveStockSelect tbody").empty();
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    Sno = PCHeader + 1;
                    
                    var StoreName = response[PCHeader].StoreName;
                    var RefNumber = response[PCHeader].RefNumber;
                    var UserName = response[PCHeader].UserName;
                    var CreatedDatetime = response[PCHeader].CreatedDatetime;
                    var Status = response[PCHeader].Status;
                    var IsApproved = response[PCHeader].IsApproved;
                    
                    html += "<tr><td>" + Sno + "</td>";//0
                    //html += "<td>" + StoreName + "</td>";//1
                    html += "<td>" + RefNumber + "</td>";//2
                    html += "<td>" + UserName + "</td>";//3
                    html += "<td>" + CreatedDatetime + "</td>";//4
                    if (Status=="Pending")                                            //<td style='text-align:center;color:red;'>CANCELLED BILL</td>
                        html += "<td style='text-align:center;color:red !important; '>Pending</td>";//6
                    else if (Status =="Validate")
                        html += "<td style='text-align:center; color:green !important;'> Validate</td>";//6
                    else if (Status=="Partial")
                        html += "<td style='text-align:center; color:orange !importan;'> Partial</td>";//6


                    //html += "<td>" + AfterMRP + "</td>";//7
                    //html += "<td>" + Status + "</td>";//8
                    if (IsApproved == false)
                        html += "<td><button class='btn btn-outline-primary' type='button' onclick='return SelectStockAdjustmentForApproval(this)'>Select</button></td>";//9
                    else
                        html += "<td><button class='btn btn-outline-primary' type='button' onclick='return SelectStockAdjustmentForApproval(this)'>View</button></td>";//9
                    //html += "<td style='display:none;'>" + DrugCode + "</td>";//10
                    //html += "<td style='display:none;'>" + BeforeBatch + "</td>";//11
                    //html += "<td style='display:none;'>" + BeforeExpiry + "</td>";//12
                    //html += "<td style='display:none;'>" + BeforeStock + "</td>";//13
                    //html += "<td style='display:none;'>" + BeforeCost + "</td>";//14
                    //html += "<td style='display:none;'>" + BeforeMRP + "</td>";//15
                    //html += "<td style='display:none;'>" + IsApproved + "</td>";//16
                    html += "</tr > ";
                }
                $("#tblApporveStockSelect tbody").append(html);
            }
        },
        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}

function SelectStockAdjustmentForApproval(SelectedRow) {
    document.getElementById('normalAdjustmentTableWrap').style.display = 'none';

    // Show the approval adjustment table

    document.getElementById('approvalAdjustmentTableWrap').style.display = 'block';
    var cancelButton = document.getElementById("cancelforApproval");
    cancelButton.style.display = "block";  // Show the button
    document.getElementById("lblRefNo").style.display = "flex";
   // document.getElementById('divloadmore').style.display = 'none';
    document.getElementById('divloadhistory').style.display = 'none';
    document.getElementById('txtStockBrandSearch').style.display = 'none';
    
    $("#tblStadDrugSalesApproval tbody").empty();
    var row = SelectedRow.parentNode.parentNode;
    var rowIndex = SelectedRow.rowIndex;
    var RefNo = row.cells[1].innerHTML;
    var IsValidate = row.cells[4].innerHTML;

    $.ajax({
    url: "/Pharma/StockAdjust/GetStockAdjustmentDetailsByRefNo", // Update with your endpoint URL "/Pharma/StockAdjust/GetStockAdjustment"
        type: 'GET',
        data: { RefNo: RefNo },
        success: function (response) {
            var html = "";
            if (response.length > 0) {
                for (var i = 0; i < response.length; i++) {
                    var drug = response[i];
                    var Status = drug.Status;
                    html += "<tr data-id=\"" + drug.DrugCode + "\">";
                    //if (Status == "Approved" || Status == "Reject")
                    if (Isfeaturenameexist == 0) {
                        if (Status == "Not Approved" || "Approved" || "Reject" || "Accept") {

                            html += "<td><input type='checkbox' id='checkstock' class='row-checkbox' data-drug-code='" + drug.DrugCode + "' hidden /></td>"; // Disabled checkbox when not approved
                            
                            document.getElementById('selectall').style.display = 'none';

                        }
                    }

                    else if (Isfeaturenameexist == 1) {
                        if (Status == "Not Approved") {

                            html += "<td><input type='checkbox' id='checkstock' class='row-checkbox' data-drug-code='" + drug.DrugCode + "'/></td>"; // Disabled checkbox when not approved
                        }
                        else {
                            html += "<td><input type='checkbox' id='checkstock' class='row-checkbox' data-drug-code='" + drug.DrugCode + "' hidden /></td>"; // Disabled checkbox when not approved
                           // document.getElementById('selectall').style.display = 'none';

                        }
                      /*  if (IsValidate.trim() == "Validate") {*/
                            document.getElementById('selectall').style.display = 'none';

                        //}
                    }
                 

                    
                    if (Isfeaturenameexist == 0) {
                        document.getElementById('btnsaveUser').style.display = 'none';
                    } 
                  

                    html += "<td>" + (i + 1) + "</td> ";//0
                    html += "<td style='display:none;'>" + drug.DrugCode + "</td>";//1
                    html += "<td>" + drug.StoreName + "</td>";//2
                    html += "<td>" + drug.PH_ITEM_DRUGNAME_BRAND + "</td>";//3
                    html += "<td><input class='form-control batch' value='" + drug.AfterBatch + "' type=\"Text\" disabled/> </td>";//4
                    var expiryClass = drug.AfterExpiry !== drug.BeforeExpiry ? "highlight-red" : "";
                    html += "<td><input class='form-control batch' value='" + drug.BeforeExpiry + "' type=\"Text\" disabled/> </td>";//4
                    html += "<td><input class='form-control batch " + expiryClass + "'value='" + (drug.AfterExpiry) + "' type =\"Text\" disabled/> </td>";//5
                    var StockClass = drug.AfterStock !== drug.BeforeStock ? "highlight-red" : "";
                    html += "<td><input class='form-control batch' value='" + drug.BeforeStock + "' type=\"Text\" disabled/> </td>";//4
                    html += "<td><input class='form-control batch " + StockClass + "'value='" + (drug.AfterStock) + "' type =\"Text\" onkeypress='return isNumberKey(event)' disabled/> </td>";//5
                    var CostClass = drug.AfterCost !== drug.BeforeCost ? "highlight-red" : "";
                    html += "<td><input class='form-control batch' value='" + drug.BeforeCost + "' type=\"Text\" disabled/> </td>";//4
                    html += "<td><input class='form-control batch " + CostClass + "'value='" + (drug.AfterCost) + "' type =\"Text\" onkeypress='return isNumberAndDecimal(this,event)' disabled/> </td>";//5
                    //html += "<td><input class='form-control rate' value='" + (drug.AfterStock !== drug.BeforeStock ? "highlight-red" : "") + "'>" + drug.AfterStock || '-' + "' type=\"Text\"  onkeypress='return isNumberKey(event)'/></td>";//6
                    //html += "<td><input class='form-control rate' value='" + (drug.AfterCost !== drug.BeforeCost ? "highlight-red" : "") + "'>" + drug.AfterCost || '-' + "' type=\"Text\"  onkeypress='return isNumberAndDecimal(this,event)'/> </td>";//7
                    var MRPClass = drug.AfterMRP !== drug.BeforeMRP ? "highlight-red" : "";
                    html += "<td><input class='form-control batch' value='" + drug.BeforeMRP + "' type=\"Text\" disabled/> </td>";//4
                    html += "<td><input class='form-control batch " + MRPClass + "'value='" + (drug.AfterMRP) + "' type =\"Text\" onkeypress='return isNumberAndDecimal(this,event)'disabled/> </td>";//5

                    html += "<td style='display:none;'>" + drug.BeforeBatch + "</td>";//9
                    html += "<td style='display:none;'>" + drug.BeforeExpiry + "</td>";//10
                    html += "<td style='display:none;'>" + drug.BeforeStock + "</td>";//11
                    html += "<td style='display:none;'>" + drug.BeforeCost + "</td>";//12
                    html += "<td style='display:none;'>" + drug.BeforeMRP + "</td>";//13
                    var UserComments = drug.User_Comments || "";
                    var UserCommentDisabled = UserComments ? "disabled" : "";
                    html += "<td><textarea class='form-control user-comment 'style='width: 300px; resize: none;'  placeholder='User comment' rows='2' maxlength='200' " + UserCommentDisabled + ">" + UserComments + "</textarea></td>"; // 14
                    //html += "<td><textarea class='form - control user - comment' placeholder='User comment...' rows='2' maxlength='200' ${UserCommentDisabled}> ${ UserComments }</textarea></td>'; //14
                     var ApproverComments = drug.Approver_Comments || "";
                     var ApproverCommentDisabled = ApproverComments ? "disabled" : "";
                    html += "<td><textarea class='form-control approver-comment' style='width: 300px;resize: none;' placeholder='Approver comment' rows='2' maxlength='200' " + ApproverCommentDisabled + ">" + ApproverComments + "</textarea></td>"; // 15

                    // Add Accept and Reject buttons
                    //if (Status == "Not Approved") {
                    //    html += "<td id='btnacceptandreject'>";
                    //    html += "<button class='btn btn-outline-primary px-4 mr-3' style='font-size: 12px;' onclick='handleRowAction(this, \"Accept\")'>Accept</button>";
                    //    html += "<button class='btn btn-outline-primary px-4 mr-3' style='font-size: 12px;' onclick='handleRowAction(this, \"Reject\")'>Reject</button>";
                    //    html += "</td>";
                    //} else {
                    //    html += "<td></td>"; // Empty cell for buttons

                    //}
                    if (Status == "Not Approved") {
                        html += "<td>";
                        if (Isfeaturenameexist === 1) {
                            html += "<button class='btn btn-outline-primary px-4 mr-3' style='font-size: 12px;' onclick='handleRowAction(this, \"Accept\")'>Accept</button>";
                            html += "<button class='btn btn-outline-primary px-4 mr-3' style='font-size: 12px; margin-top: 5px;' onclick='handleRowAction(this, \"Reject\")'>Reject</button>";

                        }
                        html += "</td>";
                    } else {
                        html += "<td></td>"; // Empty cell for non-approvers
                    }

                }

            }
            else {
                html += "<tr><td colspan='15' class='text-center'>No records found.</td></tr>";
            }
            $("#tblStadDrugSalesApproval tbody").append(html);
            $("#ModalApproveStockAdjustment").modal('hide');
            $("#lblRefNumber").text(RefNo);
        },
        error: function (xhr, status, error) {
            console.error("Error fetching data:", error);
            alert("An error occurred while fetching data. Please try again.");
        }
    });
}

//function handleRowAction(button, action) {
//    var row = button.closest("tr");  // Get the parent row of the clicked button
//    row.setAttribute("data-action", action); // Set the data-action attribute to "Accept" or "Reject"
//}


function handleRowAction(button, action) {
    // Get the parent row
    var row = button.closest("tr");

    // Find the Accept and Reject buttons in the same row
    var acceptButton = row.querySelector('button[onclick*="Accept"]');
    var rejectButton = row.querySelector('button[onclick*="Reject"]');

    if (action === "Accept") {
        // Highlight Accept button
        acceptButton.classList.remove("btn-outline-primary");
        acceptButton.classList.add("btn-primary");

        // Remove highlight from Reject button if it's highlighted
        rejectButton.classList.remove("btn-primary");
        rejectButton.classList.add("btn-outline-primary");

        // Set a custom data attribute to track the action
        row.setAttribute("data-action", "Accept");
    } else if (action === "Reject") {
        // Highlight Reject button
        rejectButton.classList.remove("btn-outline-primary");
        rejectButton.classList.add("btn-primary");

        // Remove highlight from Accept button if it's highlighted
        acceptButton.classList.remove("btn-primary");
        acceptButton.classList.add("btn-outline-primary");

        // Set a custom data attribute to track the action
        row.setAttribute("data-action", "Reject");
    }
}
function GetStockAdjustmentuserPasswordApproval() {
    $('#txtStockAdjustmentPasswordApproval').prop("hidden", false);
    $('#txtStockAdjustmentPasswordApproval').val('');
}

function GetuserDetailsByHospitalIdforApporval() {
    $.ajax({
        url: rootUrl + "/Pharma/StockAdjust/GetUserDetailsForStockAdjustmentByHospitalId",
        type: "GET",
        dataType: "json",
        success: function (response) {
            $.each(response, function (key, value) {
                $("#txtStockAdjustmentUserNameApproval").append($("<option></option>").val(value.UserSeqid).html(value.UserName));

            })
        }
    });
}


function Cancel() {
     window.location = rootUrl + "/Pharmacy/DrugStock/DrugStock";
    //document.getElementById('normalAdjustmentTableWrap').style.display = 'block';

    //// Show the approval adjustment table
    //document.getElementById('approvalAdjustmentTableWrap').style.display = 'none';

    ///$('.card-body.cardPadding').empty();  // Clear the inner content

}

//function GetFeaturesByRole() {
//    try {
//        //var ServiceSettingsFeatures = new Array();
//        var newurl = rootUrl + "/api/UserRoleApi/GetAllFeaturesByRoleID";
//        $.ajax({
//            url: newurl,
//            type: 'GET',
//            contentType: "application/json",
//            dataType: "json",
//            success: function (response) {
//                if (response.length > 0) {
//                    let isSaveAndVerifyAvailable = false;
//                    for (var fea = 0; fea < response.length; fea++) {
//                        var FeatureId = response[fea].FeatureId;
//                        var FeatureName = response[fea].FeatureName;
//                        var FeatureGroupName = response[fea].FeatureGroupName;
//                        var IsActive = response[fea].IsActive;

//                        switch (FeatureName) {
//                            case "Save & Verify":
//                                $("#btnsaveandverify").prop('hidden', false);
//                                isSaveAndVerifyAvailable = true;
//                                break;
//                            default:
//                                break;
//                        }
//                    }

//                }
//            },
//            failure: function (response) {
//                alert(response);
//            },
//            error: function (response) {
//                alert(response);
//            }
//        });
//    } catch (e) {
//        console.log(e);
//    }
//}


let Isfeaturenameexist = 0;
function GetFeaturesByRole() {
    try {
        var DrugStockFeatures = new Array();
        var newurl = rootUrl + "/api/UserRoleApi/GetAllFeaturesByRoleID";
        $.ajax({
            url: newurl,
            type: 'GET',
            contentType: "application/json",
            dataType: "json",
            success: function (response) {
                if (response.length > 0) {
                    let isSaveAndVerifyAvailable = false;  // Flag to track if Save & Verify is available

                    // Loop through the response to check each feature
                    for (var fea = 0; fea < response.length; fea++) {
                        var FeatureId = response[fea].FeatureId;
                        var FeatureName = response[fea].FeatureName;
                        var FeatureGroupName = response[fea].FeatureGroupName;
                        var IsActive = response[fea].IsActive;

                        switch (FeatureName) {
                            case 'Opening Stock Management':
                                $("#liOpeningStock").prop('hidden', false);  // Unhide Opening Stock tab
                                var OpeningStock = document.getElementById('liOpeningStock');
                                var OpeningStockatagclass = OpeningStock.children[0];
                                OpeningStockatagclass.classList.add("active");
                                $("#tabOpeningStock").addClass('show active');  // Activate Opening Stock tab
                                break;
                            case 'Stock Statement Print':
                                $("#btnStockStatementPrint").prop('hidden', false);
                                break;
                            case 'Stock Transfer Report':
                                $("#liStockTransferReport").prop('hidden', false);
                                break;
                            case 'Stock Adjustment':
                                $("#liStockAdjustment").prop('hidden', false);  // Unhide Stock Adjustment tab
                                break;
                            case 'Stock Statement':
                                $("#liStockStatement").prop('hidden', false);  // Unhide Stock Statement tab
                                break;
                            case 'Stock Transfer':
                                $("#liStockTransfer").prop('hidden', false);  // Unhide Stock Transfer tab
                                break;
                            case 'Stock Movement Register':
                                $("#liStockMovements").prop('hidden', false);  // Unhide Stock Movements tab
                                break;
                            case 'Due Collection':
                                $("#liDueCollection").prop('hidden', false);  // Unhide Due Collection tab
                                break;
                            case 'Save & Approve':
                                $("#btnsaveandverify").prop('hidden', false);  // Ensure the Save & Verify button is visible
                                isSaveAndVerifyAvailable = true;
                                Isfeaturenameexist=1
                                // Mark as available
                                break;
                            default:
                                break;
                        }
                    }

                    // After checking all features, we manage the "Save & Verify" button
                    if (isSaveAndVerifyAvailable) {
                        $("#btnsaveandverify").show();  // Make the Save & Verify button visible
                    } else {
                        $("#btnsaveUser").prop('hidden', false);  // Hide it if not available
                    }

                    // Ensure Stock Receiver tab is visible (if required by logic)
                    if (!response.some(feature => feature.FeatureName === 'Opening Stock Management')) {
                        if (!($("#liStockRecevier").prop('hidden'))) {
                            var StockReceiver = document.getElementById('liStockRecevier');
                            var StockReceiveratagclass = StockReceiver.children[0];
                            StockReceiveratagclass.classList.add("active");
                            $("#tabStockRecevier").addClass('show active');
                        }
                    }

                    // Store the features in session storage if required
                    sessionStorage.setItem("FeaturesArray", JSON.stringify(DrugStockFeatures));
                }
            },
            failure: function (response) {
                alert(response);
            },
            error: function (response) {
                alert(response);
            }
        });
    } catch (e) {
        console.log(e);
    }
}


function SelectAllCheckBoxes(SelectedRow) {
    var newcheckAll = SelectedRow.checked;

    if (newcheckAll) {
        $('#tblStadDrugSalesApproval tbody tr td input[type="checkbox"]').each(function () {
            $(this).prop('disabled', false).prop('checked', true);
        });
    }
    else {
        $('#tblStadDrugSalesApproval tbody tr td input[type="checkbox"]').each(function () {
            if ($(this).prop('disabled') == false) {
                $(this).prop('checked', false);
            }
        });
    }

}

//function LoadMoreStockHistory() {
//    openStockAdjustmentHistoryEntry();
//}

//function openStockAdjustmentHistoryEntry() {
//   // var url = '@Url.Action("StockAdjustmentHistory", "DrugStock")';
//    //var url = stockAdjustmentHistoryUrl;
//    var url = '@Url.Action("StockAdjustmentHistory", "StockAdjustment")';

//    //var url = '@Url.Action("StockAdjustmentHistory", "StockAdjustment", new { area = "Pharmacy" })';

//    console.log(url);
//    window.location.href = url;
//    win.focus();
//}

