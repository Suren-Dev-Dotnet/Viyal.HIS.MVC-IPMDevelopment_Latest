    var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    $(document).ready(function () {
        DateFunction();
        BindStoreNameDetails();
        $('#btnSaveStockTransfer').click(function (event) {
            event.stopPropagation();
            SaveStockTransfer();
        });
       /* $('#drpToStoreName').hide();*/
    });
    $(document).ready(function () {
        $('#drpFromStoreName').on('change', function (event) {
            ToStockTansfer();
        });
    });
    function DateFunction() {
        var currentdate = new Date();

        var datetime = " " + currentdate.getDate() + "/"
            + (currentdate.getMonth() + 1) + "/"
            + currentdate.getFullYear();

        $('#lblTodayDate').html(datetime);


    }

function Gsttodropdown() 
{
    var Warehouseid = $("#drpFromStoreName").val();
    $.ajax({
        type: "GET",
        url: rootUrl + "/Pharma/Invoice/GetStoreNameByGST?WarehouseID="+Warehouseid,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            $("#drpToStoreName").empty();
            var FromStock = parseInt($("#drpFromStoreName").val());
            $.each(data, function (key, value) {
                if (FromStock !== value.HIS_PH_STOREMASTER)
                    $("#drpToStoreName").append($("<option></option>").val(value.HIS_PH_STOREMASTER).html(value.HIS_PH_STORENAME));
            });
        },
        failure: function (response) {
            alert(response);
        },
        error: function (response) {
        }
    }); 
}

//function ToStockTansfer() {
//    $.ajax({
//        type: "GET",
//        url: rootUrl + "/api/SalesReturnApi/GetStoreDeatailsByHospitalId",
//        contentType: "application/json; charset=utf-8",
//        dataType: "json",
//        success: function (data) {
//            $("#drpToStoreName").empty();
//            var FromStock = parseInt($("#drpFromStoreName").val());
//            $.each(data, function (key, value) {
//                if (FromStock !== value.HIS_PH_STOREMASTER)
//                    $("#drpToStoreName").append($("<option></option>").val(value.HIS_PH_STOREMASTER).html(value.HIS_PH_STORENAME));
//            });
//        },
//        failure: function (response) {
//            alert(response);
//        },
//        error: function (response) {
//        }
//    });
//}
function BindStoreNameDetails()

{
    var Warehouseid = $("#drpFromStoreName").val();

        $.ajax({
            type: "GET",
            url: "/Pharma/Invoice/GetStoreName",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (data) {
                $("#drpFromStoreName").empty();
                $("#drpFromStoreName").append($("<option></option>").val(0).html("--Select--"));
                $.each(data, function (key, value) {
                    $("#drpFromStoreName").append($("<option></option>").val(value.HIS_PH_STOREMASTER).html(value.HIS_PH_STORENAME));
                });
                //$("#drpToStoreName").empty();
                //$.each(data, function (key, value) {
                //    $("#drpToStoreName").append($("<option></option>").val(value.HIS_PH_STOREMASTER).html(value.HIS_PH_STORENAME));
                //}); 
              /*  Gsttodropdown();*/
            },
            failure: function (response) {
                alert(response);
            },
            error: function (response) {
            }
        });
    }
    function SearchDrug() {
        var StoreName = document.getElementById("drpFromStoreName").options[document.getElementById('drpFromStoreName').selectedIndex].text;
        $("#txtDrugSearch").autocomplete({
            source: function (request, response) {
                $.ajax({
                   // url: "/Pharma/Dispense/GetDrugSearchByFreeText",
                    url: "/Pharma/Dispense/GetStockTransferSearchByFreeText",
                    type: "GET",
                    data: {
                        SearchTearm: request.term,
                        StoreName: StoreName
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
                $("#txtDrugSearch").val(ui.item.label);
            },
            select: function (event, ui) {
                // $("#txtDrugSearch").prop('disabled', true);
                $("#txtDrugSearch").val(ui.item.label);
                var DrugCode = parseInt(ui.item.value);
                GetCurretntStockByDrugCode(DrugCode, StoreName);
                return false;
            },
            minLength: 0
        });
    }
    function GetCurretntStockByDrugCode(DrugCode, StoreName) {
        var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
        $.ajax({
            url: "/Pharma/Dispense/GetCurrentStockByDrugCode",
            type: "GET",
            data: {
                DrugCode: DrugCode,
                StoreName: StoreName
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
                            var $tr = $('#tblDrugSales tr[data-id="' + PH_CUR_DRUGCODE + '"]');
                            if ($tr.length === 0) {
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
                                var Sno = tbodyRowCount + 1;
                                html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\" data-Batch=\"" + PH_CUR_STOCK_BATCHNO + "\"><td>" + Sno + "</td>";//0
                                html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";//1
                                html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";//2
                                html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";//3
                                html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";//4
                                html += "<td>" + PH_CUR_STOCK_PURCHCOST + "</td>";//5
                                html += "<td>" + PH_CUR_STOCK + "</td></td>";//6
                                html += "<td><input class='form-control' value=''style='width:80px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'></td>";//7
                                html += "<td></td>";//8
                                html += "<td class='TotalAmountCell'></td>";//9
                                html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";//10
                                html += "<td style='display:none;'>" + ExpiryDt + "</td>";//11
                                html += "<td style='display:none;'>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";//12
                                html += "<td style='text-align: center;'>";
                                html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";//13
                                html += "</tr>";
                                $("#tblDrugSales tbody").append(html);
                                $("#tblDrugSales").find("input[type='text']").last().focus();
                                $("#txtDrugSearch").val('');
                                html = "";
                            }
                            else {
                                alert('Drug Already Exists');
                                $("#txtDrugSearch").val('');
                                $("#txtDrugSearch").focus();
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
                        $("#ModalAdd").modal({
                            backdrop: 'static',
                            keyboard: false
                        });
                        //$("#ModalAdd").dialog(
                        //    {
                        //        title: "Select Batch",
                        //        width: 806,
                        //       // height: 300,
                        //        modal: true,
                        //        buttons: {
                        //            "Cancel": function () {
                        //                $("#ModalAdd").dialog("close");
                        //            }
                        //        }
                        //    });
                    }
                }
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
        return false;
    }
    function GetCurrentStockByDrugCodeAndBatch(DrugCode, StoreName, Btach) {
        var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
        $.ajax({
            url: "/Pharma/Dispense/GetCurrentStockByDrugCodeAndBatch",
            type: "GET",
            data: {
                DrugCode: DrugCode,
                StoreName: StoreName,
                Batch: Btach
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
                            var $tr = $('#tblDrugSales tr[data-id="' + PH_CUR_DRUGCODE + '"]');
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
                            var Sno = tbodyRowCount + 1;
                            if ($tr.length === 0) {
                                
                                html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\" data-Batch=\"" + PH_CUR_STOCK_BATCHNO + "\"><td>" + Sno + "</td>";//0
                                html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";//1
                                html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";//2
                                html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";//3
                                html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";//4
                                html += "<td>" + PH_CUR_STOCK_PURCHCOST + "</td>";//5
                                html += "<td>" + PH_CUR_STOCK + "</td></td>";//6
                                html += "<td><input class='form-control' value=''style='width:80px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'></td>";//7
                                html += "<td></td>";//8
                                html += "<td class='TotalAmountCell'></td>";//9
                                html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";//10
                                html += "<td style='display:none;'>" + ExpiryDt + "</td>";//11
                                html += "<td style='display:none;'>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";//12
                                html += "<td style='text-align: center;'>";
                                html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";//13
                                html += "</tr>";
                                $("#tblDrugSales tbody").append(html);
                                $("#tblDrugSales").find("input[type='text']").last().focus();
                                $("#txtDrugSearch").val('');
                                html = "";
                            }
                            else {
                                var $tr = $('#tblDrugSales tr[data-Batch="' + PH_CUR_STOCK_BATCHNO + '"]');
                                if ($tr.length === 0) {
                                    html += "<tr data-id=\"" + PH_CUR_DRUGCODE + "\" data-Batch=\"" + PH_CUR_STOCK_BATCHNO + "\"><td>" + Sno + "</td>";//0
                                    html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";//1
                                    html += "<td>" + PH_CUR_DRUGBRANDNAME + "</td>";//2
                                    html += "<td>" + PH_CUR_STOCK_BATCHNO + "</td>";//3
                                    html += "<td>" + PH_CUR_STOCK_EXPIRYDT + "</td>";//4
                                    html += "<td>" + PH_CUR_STOCK_PURCHCOST + "</td>";//5
                                    html += "<td>" + PH_CUR_STOCK + "</td></td>";//6
                                    html += "<td><input class='form-control' value=''style='width:80px;' type=\"Text\" onchange='QtyValu(this)' onkeypress='return isNumberKey(event)'></td>";//7
                                    html += "<td></td>";//8
                                    html += "<td class='TotalAmountCell'></td>";//9
                                    html += "<td style='display:none;'>" + PH_CUR_DRUGCODE + "</td>";//10
                                    html += "<td style='display:none;'>" + ExpiryDt + "</td>";//11
                                    html += "<td style='display:none;'>" + PH_CUR_STOCK_BILLINGPRICE + "</td>";//12
                                    html += "<td style='text-align: center;'>";
                                    html += "<img src='" + rootUrl + "/Images/DELETE-32.png'  onclick='return DeleteOrdersRow(this)' style='cursor:pointer;width: 30px !important;height:30px !important;'></td>";//13
                                    html += "</tr>";
                                    $("#tblDrugSales tbody").append(html);
                                    $("#tblDrugSales").find("input[type='text']").last().focus();
                                    $("#txtDrugSearch").val('');
                                    html = "";
                                }
                                else {
                                    alert("Already Drug and Batch Added");
                                }
                            }
                        }
                    }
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
        var StoreName = document.getElementById("drpFromStoreName").options[document.getElementById('drpFromStoreName').selectedIndex].text;
        GetCurrentStockByDrugCodeAndBatch(DrugCode, StoreName, Batch);
        //  $('#modal-default').modal().hide();
       // $("#ModalAdd").dialog("close");
        $('#ModalAdd').modal('hide')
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
    function QtyValu(SelectedRow) {
        // var DrugName = $("#txtSearchDrugType").val();
        var row = SelectedRow.parentNode.parentNode;
        var rowIndex = SelectedRow.rowIndex;
        var Qty = parseInt(row.cells[7].getElementsByTagName("input")[0].value);
        var CurrentQty = parseInt(row.cells[6].innerHTML);
        if (Qty <= CurrentQty) {
            var BalQty = CurrentQty - Qty;
            var Cost = parseFloat(row.cells[5].innerHTML).toFixed(2);
            var amt = parseFloat(Cost * Qty).toFixed(2);
            var total = parseFloat(amt);
            total = total.toFixed(2);
            row.cells[8].innerHTML = BalQty;
            row.cells[9].innerHTML = total;
            TotalCalculation();
            $("#txtDrugSearch").focus();
        }
        else {
            alert("Stock Limit Exceeded");
            row.cells[7].getElementsByTagName("input")[0].focus();
        }
    }
    function TotalCalculation() {
        var TotalAmountCells = document.getElementsByClassName("TotalAmountCell"); //returns a list with all the elements that have class 'priceCell'
        var TotalAmount = 0;
        //loop over the cells array and add to total price
        for (var i = 0; i < TotalAmountCells.length; i++) {
            var thisPrice = parseFloat(TotalAmountCells[i].innerHTML); //get inner text of this cell in number format
            TotalAmount = TotalAmount + thisPrice;
        };
        TotalAmount = TotalAmount.toFixed(2);
        $("#txtGrandTotal").val(TotalAmount);
    }
    function DeleteOrdersRow(selectedrow) {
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
       
    }
    function regroup(i, rc, ti) {
        for (j = (i + 1); j < rc; j++) {
            if (j > 0) {
                document.getElementById(ti).rows[j].cells[0].innerHTML = j;
            }
        }
    }
    var loading = false;
    function SaveStockTransfer() {
        if (loading) {
            return false;
        }
        loading = true;
        var DrugInfo = new Array();
        DrugInfo.length = 0;
        var tblDrugSales = document.getElementById("tblDrugSales");
        var rowtblDrugSales = tblDrugSales.rows.length;
        var ErrorMsg = "";
        for (M = 1; M < rowtblDrugSales; M++) {
            var rowDrug = tblDrugSales.rows[M];
            var ObjectDetails = new Object();
            ObjectDetails.BrandName = rowDrug.cells[2].innerHTML;
            ObjectDetails.Batch = rowDrug.cells[3].innerHTML;
            ObjectDetails.Expiry = rowDrug.cells[11].innerHTML;
            ObjectDetails.StockTransferTo = parseInt(rowDrug.cells[6].innerHTML);
            var Qty = rowDrug.cells[7].getElementsByTagName("input")[0].value;
            if (Qty !== "" && Qty != 0) {
                ObjectDetails.StockTransfer = parseInt(rowDrug.cells[7].getElementsByTagName("input")[0].value);
            }
            else {
                ErrorMsg += "\n - Please Enter Qty for:" + ObjectDetails.BrandName + "";
            }
            ObjectDetails.StockBalance = parseInt(rowDrug.cells[8].innerHTML);
            ObjectDetails.DrugCode = parseInt(rowDrug.cells[10].innerHTML);
            ObjectDetails.MRP = parseFloat(rowDrug.cells[12].innerHTML);
            ObjectDetails.Cost = parseFloat(rowDrug.cells[5].innerHTML);
            DrugInfo.push(ObjectDetails);
        }
        if (ErrorMsg === "") {
            var sendJsonData = {
                FromStoreName: document.getElementById("drpFromStoreName").options[document.getElementById('drpFromStoreName').selectedIndex].text,
                ToStoreName: document.getElementById("drpToStoreName").options[document.getElementById('drpToStoreName').selectedIndex].text,
                TransferDeatils: DrugInfo
            };
            $.ajax({
                url: "/api/StockTransfer/SaveStockTransfer",
                type: 'post',
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify(sendJsonData),
                dataType: "json",
                beforeSend: function () { $("#loading").css("display", "block"); },
                success: function (Response) {
                    loading = false;
                    $("#tblDrugSales tbody").empty();
                    $('#txtGrandTotal').val('')
                    BillPrint(Response);
                },
                complete: function () { $("#loading").css("display", "none"); }
            });
        }
        else {
            loading = false;
            alert(ErrorMsg);
        }
        loading = false;
        return false;
    }
   
    function BillPrint(response) {
        if (response.PrintHeader.length > 0) {
            var html = "";
            for (PCHeader = 0; PCHeader < response.PrintHeader.length; PCHeader++) {
                var PH_TRANSFERID = response.PrintHeader[PCHeader].PH_TRANSFERID;
                var PH_TRAN_PROCESSIDKEY = response.PrintHeader[PCHeader].PH_TRAN_PROCESSIDKEY;
                var PH_TRAN_FROMSTORENAME = response.PrintHeader[PCHeader].PH_TRAN_FROMSTORENAME;
                var PH_TRAN_TOSTORENAME = response.PrintHeader[PCHeader].PH_TRAN_TOSTORENAME;
                var PH_TRAN_PROCESSCOMPLETED = response.PrintHeader[PCHeader].PH_TRAN_PROCESSCOMPLETED;
                var PH_TRAN_TRANSFERDATE = response.PrintHeader[PCHeader].PH_TRAN_TRANSFERDATE;
                var AddressFrom = response.PrintHeader[PCHeader].FromClientAddress;
                var AddressTo = response.PrintHeader[PCHeader].FromClientAddress2;
                var ClientName = response.PrintHeader[PCHeader].ClientName;
                var ClientAddress = response.PrintHeader[PCHeader].ToClientAddress;
                var ClientAddress2 = response.PrintHeader[PCHeader].ToClientAddress2;
                var FromDLNo = response.PrintHeader[PCHeader].FromDLNo;
                var ToDLNo = response.PrintHeader[PCHeader].ToDLNo;


                var FromAliasName = response.PrintHeader[PCHeader].FromAliasName; // suren code
                var ToAliasName = response.PrintHeader[PCHeader].ToAliasName; // suren code
                var FromphoneNumber = response.PrintHeader[PCHeader].FromphoneNumber;
                var FromGst = response.PrintHeader[PCHeader].FromGst;
                var FromDLNo2 = response.PrintHeader[PCHeader].FromDLNo2;
                var ToPhoneNumber = response.PrintHeader[PCHeader].ToPhoneNumber;
                var ToGst = response.PrintHeader[PCHeader].ToGst;
                var ToDLNo2 = response.PrintHeader[PCHeader].ToDLNo2;


                //Header
                html += "<table style='font-family:sans-serif;font-size: 12px;font-weight: 800;'>"; // suren code 
                html += "<tr><td colspan='6' align='center'style='width:691px !important;'>STOCK TRANSFER</td></tr>";
                html += "<tr><td style='width:100px !important;'>Transfer No</td><td>:</td><td style='width:341px !important;'>" + PH_TRANSFERID + "</td>";
                html += "<td style='width:60px !important;'>Date</td><td>:</td><td style='width:341px !important;'>" + PH_TRAN_TRANSFERDATE + "</td></tr>";
                html += "<tr><td>From </td><td>:</td><td style='width:520px !important;'>" + FromAliasName + "</td>"; // suren code
                html += "<td>To </td><td>:</td><td style='width:341px !important;'>" + ToAliasName + "</td></tr>";  // suren code

                if (AddressFrom != "" && AddressFrom != null) {
                    html += "<tr><td> </td><td></td><td style='width:341px !important;'>" + AddressFrom + "</td>"; // suren code
                }
                 else
                 {
                    html += "<tr><td> </td><td></td><td style='width:341px !important;'></td>";

                }
                if (ClientAddress != "" && ClientAddress != null) {
                    html += "<td> </td><td></td><td style='width:341px !important;'>" + ClientAddress + "</td></tr>"; // suren code
                }
                else {
                    html += "<td> </td><td></td><td style='width:341px !important;'></td></tr>";

                }
                if (AddressTo != "" && AddressTo != null) { 
                    html += "<tr><td> </td><td></td><td style='width:341px !important;'>" + AddressTo + "</td>";  // suren code
                }
                else{
                    html += "<tr><td> </td><td></td><td style='width:341px !important;'></td>";
                }

                if (ClientAddress2 != "" && ClientAddress2 != null) {
                    html += "<td> </td><td></td><td style='width:341px !important;'>" + ClientAddress2 + "</td></tr>";  // suren code
                }
                else {
                    html += "<td> </td><td></td><td style='width:341px !important;'></td></tr>";
                }

                if (FromphoneNumber != "" && FromphoneNumber != null) {
                    html += "<tr><td></td><td></td><td style='width:341px !important;'>" + FromphoneNumber + "</td>";
                }
                else {
                    html += "<tr><td> </td><td></td><td style='width:341px !important;'></td>";

                }
                if (ToPhoneNumber != "" && ToPhoneNumber != null) {
                    html += "<td></td><td></td><td style='width:341px !important;'>" + ToPhoneNumber + "</td></tr>";
                }
                else {
                    html += "<td> </td><td></td><td style='width:341px !important;'></td></tr>";
                }



                if (FromGst != "" && FromGst != null) {
                    html += "<tr><td>GstNo</td><td>:</td><td style='width:341px !important;'>" + FromGst + "</td>";
                }
                else {
                    html += "<tr><td> </td><td></td><td style='width:341px !important;'></td>";

                }
                if (ToGst != "" && ToGst != null) {
                    html += "<td>GstNo</td><td>:</td><td style='width:341px !important;'>" + ToGst + "</td></tr>";
                }
                else {
                    html += "<td> </td><td></td><td style='width:341px !important;'></td></tr>";
                }


                if (FromDLNo != "" && FromDLNo != null) {
                    html += "<tr><td>DLNo</td><td>:</td><td style='width:341px !important;'>" + FromDLNo + "</td>";
                }
                else {
                    html += "<tr><td> </td><td></td><td style='width:341px !important;'></td>";

                }
                if (ToDLNo != "" && ToDLNo != null) {
                    html += "<td>DLNo</td><td>:</td><td style='width:341px !important;'>" + ToDLNo + "</td></tr>";
                }
                else {
                    html += "<td> </td><td></td><td style='width:341px !important;'></td></tr>";
                }


                if (FromDLNo2 != "" && FromDLNo2 != null) {
                    html += "<tr><td>DLNo2 </td><td>:</td><td style='width:341px !important;'>" + FromDLNo2 + "</td>";
                }
                else {
                    html += "<tr><td> </td><td></td><td style='width:341px !important;'></td>";

                }
                if (ToDLNo2 != "" && ToDLNo2 != null) {
                    html += "<td>DLNo2</td><td>:</td><td style='width:341px !important;'>" + ToDLNo2 + "</td></tr>";
                }
                else {
                    html += "<td> </td><td></td><td style='width:341px !important;'></td></tr>";
                }

                html += "</table>";

               
                //Deatils
                html += "<table border='1' style='font-family:sans-serif;font-size: 12px;font-weight: 500;border-collapse:collapse;width: 100%;'><tr>";
                html += "<td style='width: 53px !important;'>S.No</td>";
                html += "<td style='width: 275px !important;'>Particular</td>";
                html += "<td style='width: 140px !important;'>Batch No</td>";
                html += "<td style='width: 73px !important;'>Expiry</td>";
                html += " <td align='right' style='width: 33px !important;'>Stock</td>";
                html += "<td align='right' style='width: 53px !important;'>Transfer QTY</td>";
                html += "<td align='right' style='width: 63px !important;'>Balance QTY</td>";
                html += "<td align='right' style='width: 63px !important;'>Status</td></tr>";
                var Sno = 0;
                for (PCDetails = 0; PCDetails < response.PrintDeatils.length; PCDetails++) {
                    Sno = Sno + 1;
                    var PH_TRAN_BRANDNAME = response.PrintDeatils[PCDetails].PH_TRAN_BRANDNAME;
                    var PH_TRAN_EXPIRYDATE = response.PrintDeatils[PCDetails].PH_TRAN_EXPIRYDATE;
                    var PH_TRAN_BATCH = response.PrintDeatils[PCDetails].PH_TRAN_BATCH;
                    var PH_TRAN_STOCKTOTRANSFER = response.PrintDeatils[PCDetails].PH_TRAN_STOCKTOTRANSFER;
                    var PH_TRAN_STOCKTRANSFER = response.PrintDeatils[PCDetails].PH_TRAN_STOCKTRANSFER;
                    var PH_TRAN_STOCKBALANCE = response.PrintDeatils[PCDetails].PH_TRAN_STOCKBALANCE;

                    html += "<tr><td style='width: 53px !important;'>" + Sno + "</td>";
                    html += "<td style='width: 275px !important;'>" + PH_TRAN_BRANDNAME + "</td>";
                    html += "<td style='width: 140px !important;'>" + PH_TRAN_BATCH + "</td>";
                    html += "<td style='width: 53px !important;'>" + PH_TRAN_EXPIRYDATE + "</td>";
                    html += "<td align='right' style='width: 53px !important;'>" + PH_TRAN_STOCKTOTRANSFER + "</td>";
                    html += "<td align='right' style='width: 53px !important;'>" + PH_TRAN_STOCKTRANSFER + "</td>";
                    html += "<td align='right' style='width: 63px !important;'>" + PH_TRAN_STOCKBALANCE + "</td>";
                    html += "<td align='right' style='width: 63px !important;'>" + PH_TRAN_PROCESSCOMPLETED + "</td></tr>";
                }
                html += "</table>";
                //Amount Details
            }
            sessionStorage.setItem("PrintDetails", html);
            openRequestedPopup();
        }
    }
    function openRequestedPopup() {
        var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
        var url = rootUrl + '/Pharmacy/Dispense/print';
        window.open(url, '_blank');
        sessionStorage.setItem("PrintDetails", "");
    }
    function SalesCancel() {
        $("#tblDrugSales tbody").empty();
        $('#txtDrugSearch').val('');
        $('#txtGrandTotal').val('');
}


    function GotoLogin() {
        try {
            window.location.href = "/Login/Login";
        }
        catch (e) {
        }
    }