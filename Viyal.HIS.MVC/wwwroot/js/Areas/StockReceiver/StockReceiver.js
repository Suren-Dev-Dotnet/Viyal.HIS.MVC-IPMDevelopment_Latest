function GetStockTransferDeatils() {
    $.ajax({
        url: "/api/StockTransfer/GetStockTransferHeader",
        type: "GET",
        dataType: "json",
        success: function (response) {
            /*if (response.length > 0) {*/
            var html = "";
            var Sno = 0;
            $("#tblInvoice tbody").empty();
            for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                Sno = PCHeader + 1;
                var PH_TRANSFERID = response[PCHeader].PH_TRANSFERID;
                var PH_TRAN_FROMSTORENAME = response[PCHeader].PH_TRAN_FROMSTORENAME;
                var PH_TRAN_TOSTORENAME = response[PCHeader].PH_TRAN_TOSTORENAME;
                var PH_TRAN_PROCESSCOMPLETED = response[PCHeader].PH_TRAN_PROCESSCOMPLETED;
                var PH_TRAN_TRANSFERDATE = response[PCHeader].PH_TRAN_TRANSFERDATE;

                html += "<tr>";
                html += "<td><input type='image' style='width:32px;' src='" + rootUrl + "/Images/details_open.png' onclick='javascript:return CheckSelect(this)'></td>";//0
                html += "<td>" + Sno + "</td>";//1
                html += "<td>" + PH_TRANSFERID + "</td>";//2
                html += "<td>" + PH_TRAN_FROMSTORENAME + "</td>";//3
                html += "<td>" + PH_TRAN_TOSTORENAME + "</td>";//4
                html += "<td>" + PH_TRAN_TRANSFERDATE + "</td>";//5
                html += "<td>" + PH_TRAN_PROCESSCOMPLETED + "</td>";//6
                html += "<td><input type='button' value='Receive' class='btn btn-outline-primary' onclick='PrintInvoiceBySeqID(this);'/></td>";//7
                html += "</tr>";
            }
            $("#tblInvoice tbody").append(html);
            /* }*/
        }
    });
}
function CheckSelect(SelectedRow) {
    var row = SelectedRow.parentNode.parentNode;
    var myrow = SelectedRow.parentNode.parentNode;
    var rowIndex = row.rowIndex - 1;
    var PSeqID = row.cells[2].innerHTML;

    var className = myrow.cells[0].getElementsByTagName("input")[0].className;
    if (className === "shown") {
        var imgUrl = rootUrl + "/Images/details_open.png";
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('src', imgUrl);
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('class', 'abc');
        $('#tblInvoice > tbody > tr').eq(rowIndex).next().remove();
    }
    else {
        var imgUrl = rootUrl + "/Images/details_close.png";
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('src', imgUrl);
        myrow.cells[0].getElementsByTagName("input")[0].setAttribute('class', 'shown');

        var arg = parseInt(PSeqID);
        $.ajax({
            url: "/api/StockTransfer/GetStockTransferDetailsBySeqID/?SeqID=" + arg + "",
            type: 'Get',
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            beforeSend: function () { $("#loading").css("display", "block"); },
            success: function (response) {
                var html = "";
                html += "<div class='subTable-wrap'>"
                html += "<table id='myTable1' class='table table-border'>";
                html += "<tr>";
                html += "<thead><th>Brand Name</th><th>Batch</th><th>Expiry Date</th>";
                html += "<th>Before Quantity</th><th>Transfer Quantity</th>";
                html += "<th>Balance Quantity</th>";
                html += "</thead>";
                html += "</tr>";
                for (SymCount = 0; SymCount < response.Deatils.length; SymCount++) {
                    html += "<tr>";
                    html += "<td>" + response.Deatils[SymCount].PH_TRAN_BRANDNAME + "</td>";
                    html += "<td>" + response.Deatils[SymCount].PH_TRAN_BATCH + "</td>";
                    html += "<td>" + response.Deatils[SymCount].PH_TRAN_EXPIRYDATE + "</td>";
                    html += "<td>" + response.Deatils[SymCount].PH_TRAN_STOCKTOTRANSFER + "</td>";
                    html += "<td>" + response.Deatils[SymCount].PH_TRAN_STOCKTRANSFER + "</td>";
                    html += "<td>" + response.Deatils[SymCount].PH_TRAN_STOCKBALANCE + "</td>";
                    html += "</tr>";
                }
                html += "</table></div></br>";
                var newRow = $('<tr><td></td><td colspan="11">' + html + '</td></tr>');
                $('#tblInvoice > tbody > tr').eq(rowIndex).after(newRow);
            },
            complete: function () { $("#loading").css("display", "none"); }
        });
    }
    return false;
}
function PrintInvoiceBySeqID(SelectedRow) {
    var row = SelectedRow.parentNode.parentNode;
    var SeqID = parseInt(row.cells[2].innerHTML);
    var FromStoreName = row.cells[3].innerHTML;
    var ToStoreName = row.cells[4].innerHTML;
    $.ajax({
        url: "/api/StockTransfer/StockReceive",
        type: "GET",
        data: {
            SeqID: SeqID,
            FromStoreName: FromStoreName,
            ToStoreName: ToStoreName
        },
        dataType: "json",
        beforeSend: function () { $("#loading").css("display", "block"); },
        success: function (response) {
            if (response.PrintDeatils.length > 0) {
                GetStockTransferDeatils();
            }
            BillPrint(response);
        },

        complete: function () { $("#loading").css("display", "none"); }
    });
    return false;
}