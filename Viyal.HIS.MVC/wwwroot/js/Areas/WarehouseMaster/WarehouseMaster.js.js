var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
    $(document).ready(function () {
        GetWarehouseName();
        GetWarehouseSearchCity();
        GetWarehouseSearchState();
        GetWarehouseSearchCountry();
        //BindGst();
    });
function GetWarehouseName() {

        $.ajax({
            url: "/Pharma/Invoice/GetStoreName",
            type: "GET",
            dataType: "json",
            //data: {
            //    Gst: ClientGst
            //},
            success: function (response) {
                if (response.length > 0) {
                    var html = "";
                    $("#tblWarehouse tbody").empty();
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        var HIS_PH_STOREMASTER = response[PCHeader].HIS_PH_STOREMASTER;
                        var HIS_PH_STORENAME = response[PCHeader].HIS_PH_STORENAME;
                        //var HIS_PH_Address = response[PCHeader].HIS_PH_Address;
                        var Address1 = response[PCHeader].Address1;
                        var Address2 = response[PCHeader].Address2;
                        var AliasName = response[PCHeader].AliasName;
                        var Email = response[PCHeader].Email;
                        var PhoneNumber = response[PCHeader].PhoneNumber;
                        var MobileNo = response[PCHeader].MobileNo;
                        var ARNNo = response[PCHeader].ARNNo;
                        var DLNo = response[PCHeader].DLNo;
                        var CityName = response[PCHeader].CityName;
                        var StateName = response[PCHeader].StateName;
                        var CountryName = response[PCHeader].CountryName;
                        var CityID = response[PCHeader].CityID;
                        var StateID = response[PCHeader].StateID;
                        var CountryID = response[PCHeader].CountryID;
                        var IsReagent = response[PCHeader].IsReagent;
                        //var warehousegst = Warehousegst
                        html += "<tr style='font-size:13px;font-family:sans-serif'>";
                        html += "<td>" + HIS_PH_STOREMASTER + "</td>";
                        html += "<td>" + HIS_PH_STORENAME + "</td>";
                        html += "<td>" + Address1 + "</td>";
                        html += "<td hidden>" + Address2 + "</td>";
                        html += "<td>" + AliasName + "</td>"; 
                        html += "<td>" + Email + "</td>";
                        html += "<td>" + PhoneNumber + "</td>";
                        html += "<td hidden>" + MobileNo + "</td>";
                        html += "<td hidden>" + ARNNo + "</td>";
                        html += "<td hidden>" + DLNo + "</td>";
                        html += "<td>" + CityName + "</td>";
                        html += "<td>" + StateName + "</td>";
                        html += "<td>" + CountryName + "</td>";
                        html += "<td hidden>" + CityID + "</td>";
                        html += "<td hidden>" + StateID + "</td>";
                        html += "<td hidden>" + CountryID + "</td>";
                        html += "<td hidden>" + IsReagent + "</td>";
                        html += "<td> <input type='image' src='/images/Edit1.png' style='height:20px;padding-left: 10px;' onclick = 'GetWarehouseSelect(this);'  />";
                        html += "<tr>";
                    }
                    $("#tblWarehouse tbody").append(html);
                }
            }
        });
    }

//function BindGst() {

//    var ClientGst = $("#txtClientGst").val();
//    var WarehouseGst = $("#txtwarehouseGst").val();

//    WarehouseGst.value = ClientGst
//}

    function GetWarehouseSelect(selectedRow) {
        var row = selectedRow.parentNode.parentNode;
    var SeqId = parseFloat(row.cells[0].innerHTML);
    var Warehousename = row.cells[1].innerHTML;
        //var Address = row.cells[2].innerHTML;
        var Address1 = row.cells[2].innerHTML;
        var Address2 = row.cells[3].innerHTML;
        var AliasName = row.cells[4].innerHTML; 
        var Email = row.cells[5].innerHTML;
        var PhoneNumber = row.cells[6].innerHTML;
        var MobileNo = row.cells[7].innerHTML;
        var ARNNo = row.cells[8].innerHTML;
        var DLNo = row.cells[9].innerHTML;
        var CityName = row.cells[10].innerHTML;
        var StateName = row.cells[11].innerHTML;
        var CountryName = row.cells[12].innerHTML;
        var CityID = row.cells[13].innerHTML;
        var StateID = row.cells[14].innerHTML;
        var CountryID = row.cells[15].innerHTML;
        var IsReagent = row.cells[16].innerHTML;
    $('#modal-WarehouseMaster').modal({
        backdrop: 'static',
    keyboard: false
    });
    $('#txtWarSeqId').val(SeqId);
    $('#txtWarehouseName').val(Warehousename);
        //$('#txtWarehouseLocation').val(Address);
        $('#txtWarehouseAddress1').val(Address1);
        $('#txtWarehouseAddress2').val(Address2);
        $('#txtAliasName').val(AliasName);
        $('#txtWarehouseEmail').val(Email);
        $('#txtWarehousePhoneNumber').val(PhoneNumber);
        $('#txtWarehouseMobileNo').val(MobileNo);
        $('#txtWarehouseArnNo').val(ARNNo);
        $('#txtWarehouseDLNo').val(DLNo);
        $('#txtWarehouseCityName').val(CityName);
        $('#txtWarehouseState').val(StateName);
        $('#txtWarehouseCountry').val(CountryName);
        $('#txtWarehouseCityId').val(CityID);
         $('#txtWarehouseStateId').val(StateID);
        $('#txtWarehouseCountryId').val(CountryID); 
        $('ChkReagentid').val(IsReagent);
       // $('#txtwarehouseGst').val(WarehouseGst);
    $('#btnWarehouseSave').prop('hidden', true);
        $('#btnWarehouseUpdate').prop('hidden', false);
        //BindGst();
    }
    function onclickWarehousePopup() {
        var PharmacyMasterFea = JSON.parse(sessionStorage.getItem("PharmacyMasterFeaturesArray"));
    $.ajax({
        url: "/Pharma/Invoice/GetStoreName",
    type: "GET",
    dataType: "json",
    success: function (response) {
                if (response.length > 0) {
                    if (PharmacyMasterFea.includes('Multiple Warehouse')) {
        $('#modal-WarehouseMaster').modal({
            backdrop: 'static',
            keyboard: false
        });
                    }
    else {
        alert('Adding Mulitple Warehouse Feature Not Allowed!!')
                        return;
                    }
                }
    else {
        $('#modal-WarehouseMaster').modal({
            backdrop: 'static',
            keyboard: false
        });
                }
            }
        });
}

function GetWarehouseCityData(CityID) {
    var CityID = parseFloat(CityID)
    $.ajax({
        type: "GET",
        url: rootUrl + "/api/ClientMaster/GetStateCountryByCityID/?CityID=" + CityID + "",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (response) {
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    var CountryID = response[PCHeader].CountrySeqID;
                    var CountryName = response[PCHeader].CountryName;
                    var StateID = response[PCHeader].StateSeqID;
                    var StateName = response[PCHeader].StateName;
                    $('#txtWarehouseState').val(StateName);
                    $('#txtWarehouseStateId').val(StateID);
                    $('#txtWarehouseCountry').val(CountryName);
                    $('#txtWarehouseCountryId').val(CountryID);
                }
            }
            else {
                $('#txtWarehouseState').val('');
                $('#txtWarehouseStateId').val('');
                $('#txtWarehouseCountry').val('');
                $('#txtWarehouseCountryId').val('');
            }
        },
        failure: function (response) {
        },
        error: function (response) {
        }
    });
}
function GetCityName() {
    var CityName = $('#txtWarehouseCityName').val();
    var CityID = 0;
    $('#txtWarehouseCityId').val(CityID);

    $.ajax({
        type: "GET",
        url: rootUrl + "/api/ClientMaster/GetCityDetailsByCityName/?cityName=" + CityName.trim(),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (response) {
            if (response.length > 0) {
                for (i = 0; i < response.length; i++) {
                    var CityID = response[i].CitySeqID;
                    var CountryName = response[i].CountryName;
                    var StateName = response[i].StateName;
                    var StateID = response[i].StateSeqID;
                    var CountryID = response[i].CountrySeqID;
                    $('#txtWarehouseCityId').val(CityID);
                    $('#txtWarehouseState').val(StateName);
                    $('#txtWarehouseStateId').val(StateID);
                    $('#txtWarehouseCountry').val(CountryName);
                    $('#txtWarehouseCountryId').val(CountryID);

                }
            }
        }
    })
}
function OnWarehouseCityClick() {
    var City = $("#txtWarehouseCityName").val();
 if (City != null && City != "")
        $("#txtWarehouseCityName").autocomplete("search", City);
    else
        $("#txtWarehouseCityName").autocomplete("search", "");
}
function GetWarehouseSearchCity() {

    $("#txtWarehouseCityName").autocomplete({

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
            //$("#txtSupplierCity").val(ui.item.label);
        },
        select: function (event, ui) {
            event.preventDefault();
            $("#txtWarehouseCityName").val(ui.item.label);
            $("#txtWarehouseCityName").val(ui.item.label);
            $("#txtWarehouseCityId").val(ui.item.value);
            GetWarehouseCityData(ui.item.value);

        },
        minLength: 0,
        appendTo: "#modal-WarehouseMaster"

    });
}

function OnWarehouseStateClick() {
    var State = $("#txtWarehouseState").val();
    if (State != null && State != "")
        $("#txtWarehouseState").autocomplete("search", State);
    else
        $("#txtWarehouseState").autocomplete("search", "");
}
function GetWarehouseSearchState() {

    $("#txtWarehouseState").autocomplete({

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
            $("#txtWarehouseState").val(ui.item.label);
            $("#txtWarehouseState").val(ui.item.label);
            $("#txtWarehouseStateId").val(ui.item.value);
            GetWarehouseStateData(ui.item.value);
            //$("#txtCustomerName").val(ui.item.label);
            //$("#txtContactSearch").val('');
        },
        minLength: 0,
        appendTo: "#modal-WarehouseMaster"
    });
    //$(".State").autocomplete("option", "appendTo", ".eventInsForm");
}
function GetWarehouseStateData(StateID) {
    var StateID = parseFloat(StateID);


    $.ajax({
        type: "GET",
        url: rootUrl + "/api/ClientMaster/GetCountryByStateID/?StateID=" + StateID + "",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (response) {
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    var CountryID = response[PCHeader].CountrySeqID;
                    var CountryName = response[PCHeader].CountryName;
                    $('#txtWarehouseCountry').val(CountryName);
                    $('#txtWarehouseCountryId').val(CountryID);
                }
            }
            else {
                $('#txtWarehouseCountry').val('');
                $('#txtWarehouseCountryId').val('');
            }
        },
        failure: function (response) {        
        },
        error: function (response) {
        }
    });
}
function GetStateName() {
    var StateName = $('#txtWarehouseState').val();
    var StateID = 0;
    $('#txtWarehouseStateId').val(StateID);
    $.ajax({
        type: "GET",
        url: rootUrl + "/api/ClientMaster/GetStateDetailsByStateName/?StateName=" + StateName.trim(),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (response) {
            if (response.length > 0) {
                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                    var CountryID = response[PCHeader].CountrySeqID;
                    var CountryName = response[PCHeader].CountryName;
                    var StateID = response[PCHeader].StateSeqID;
                    /*var stateName = response[PCHeader].StateName;*/
                    $('#txtWarehouseStateId').val(StateID);
                    $('#txtWarehouseCountry').val(CountryName);
                    $('#txtWarehouseCountryId').val(CountryID);
                }
            }

        },
        failure: function (response) {
        },
        error: function (response) {
        }
    });

}
function OnWarehouseCountryClick() {
    var Country = $("#txtWarehouseCountry").val();
    if (Country != null && Country != "")
        $("#txtWarehouseCountry").autocomplete("search", Country);
    else
        $("#txtWarehouseCountry").autocomplete("search", "");
}
function GetWarehouseSearchCountry() {

    $("#txtWarehouseCountry").autocomplete({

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
            $("#txtWarehouseCountry").val(ui.item.label);
            $("#txtWarehouseCountryId").val(ui.item.value);
            //$("#txtCustomerName").val(ui.item.label);
            //$("#txtContactSearch").val('');
        },
        minLength: 0,
        appendTo: "#modal-WarehouseMaster"
    });
    //$(".Country").autocomplete("option", "appendTo", ".eventInsForm");
}
function GetCountryName() {
    var CountryName = $('#txtWarehouseCountry').val();
    var CountryID = 0;
    $('#txtWarehouseCountryId').val(CountryID);

    $.ajax({
        type: "GET",
        url: rootUrl + "/api/ClientMaster/GetCountryDetailsByCountryName/?CountryName=" + CountryName.trim(),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (response) {
            if (response.length > 0) {
                for (i = 0; i < response.length; i++) {
                    var CountryID = response[i].CountrySeqId;
                    $('#txtWarehouseCountryId').val(CountryID);
                }
            }

        },
        failure: function (response) {
        },
        error: function (response) {
        }
    });

}

    function WarehousePageClear() {
    $('#txtWarSeqId').val('');
    $('#txtWarehouseName').val('');
    $('#txtWarehouseAddress1').val('');
    $('#txtWarehouseAddress2').val('');
   /* $('#txtWarehouseLocation').val('');*/
    $('#txtAliasName').val(''); 
        $('#txtWarehouseEmail').val(''); 
        $('#txtWarehousePhoneNumber').val('');
        $('#txtWarehouseMobileNo').val(''); 
        $('#txtWarehouseArnNo').val(''); 
        $('#txtWarehouseDLNo').val(''); 
        $('#txtwarehouseGst').val(''); 
        $('#txtWarehouseCityName').val(''); 
        $('#txtWarehouseState').val(''); 
        $('#txtWarehouseCountry').val(''); 
    $('#btnWarehouseSave').prop("hidden", false);
    $('#btnWarehouseUpdate').prop("hidden", true);
    $('#modal-WarehouseMaster').modal('toggle');
    }
    function SaveWarehouseDetails() {
        var storealert = "";
        var storeName = $('#txtWarehouseName').val();
        var Address1 = $('#txtWarehouseAddress1').val();
        var Address2 = $('#txtWarehouseAddress2').val();
       /* var Address = $('#txtWarehouseLocation').val();*/
        var AliasName = $('#txtAliasName').val();
        var Email = $('#txtWarehouseEmail').val();
        var PhoneNumber = $('#txtWarehousePhoneNumber').val();
        var MobileNo = $('#txtWarehouseMobileNo').val(); 
        var ARNNo = $('#txtWarehouseArnNo').val();
        var DLNo = $('#txtWarehouseDLNo').val(); 
        var Gst = $('#txtwarehouseGst').val(); 
        var CityName = $('#txtWarehouseCityName').val(); 
        var CityID = $('#txtWarehouseCityId').val();
        var StateName = $('#txtWarehouseState').val(); 
        var StateID = $('#txtWarehouseStateId').val();
        var CountryName = $('#txtWarehouseCountry').val();
        var CountryID = $('#txtWarehouseCountryId').val();
        var IsReagent = document.getElementById('ChkReagentid').checked;
        var storeId = 0;
        if (storeName == "" || storeName == null) {
           alert("Please Enter the Name")
        }
        else {
            var Gridtable = document.getElementById('tblWarehouse');
    var GridRowCount = Gridtable.rows.length;
            if (GridRowCount > 0) {
                for (var i = 0; i < GridRowCount; i++) {
                    if (i % 2 != 0 && i > 0) {
                        var tblWarSeqid = Gridtable.rows[i].cells[0].innerHTML;
    var tblWarhousename = Gridtable.rows[i].cells[1].innerHTML;
        if (storeName == tblWarhousename) {
        alert('Store Name Already Exist');
         storealert = 'Store Name Already Exist';
         break;
                        }
                    }
                }
            }
            
    if (storealert == "") {
                var warehouseDetails = {
        HIS_PH_STOREMASTER: storeId,
        HIS_PH_STORENAME: storeName,
         //HIS_PH_Address: Address,
          Address1: Address1,
          Address2: Address2,
          AliasName: AliasName,
          Email: Email,
          PhoneNumber: PhoneNumber,
          MobileNo: MobileNo,
          ARNNo: ARNNo,
          DLNo: DLNo,
          Gst: Gst,
          CityName: CityName,
          CityID: parseInt(CityID),
          StateName: StateName,
          StateID: parseInt(StateID),
          CountryName: CountryName,
                    CountryID: parseInt(CountryID),
                    IsReagent: IsReagent
                }
    $.ajax({
        url: rootUrl + "/api/ClientMaster/CreateWarehouseMaster",
    type: "POST",
    contentType: "application/json; charset=utf-8",
    data: JSON.stringify(warehouseDetails),
    dataType: 'json',
        success: function (data) {
            if (data > 0) {
        alert("Saved Sucessfully");
    GetWarehouseName();
    WarehousePageClear();
    window.location.href = "/Pharmacy/PharmacyMasters/PharmacyMastersView";
                        }
                    },
    failure: function (response) {
                    },
    error: function (response) {
                    }
                });
            }
        }
    }
        function UpdateWarehouseDetails() {
                var SeqId = $('#txtWarSeqId').val();
                var seqID = parseInt(SeqId);
                var storeName = $('#txtWarehouseName').val();
                var Address1 = $('#txtWarehouseAddress1').val();
                var Address2 = $('#txtWarehouseAddress2').val();
                /*var Address = $('#txtWarehouseLocation').val();*/
                var AliasName = $('#txtAliasName').val();
                var Email = $('#txtWarehouseEmail').val();
                var PhoneNumber = $('#txtWarehousePhoneNumber').val();
                var MobileNo = $('#txtWarehouseMobileNo').val();
                var ARNNo = $('#txtWarehouseArnNo').val();
                var DLNo = $('#txtWarehouseDLNo').val();
                var Gst = $('#txtwarehouseGst').val();
                var CityName = $('#txtWarehouseCityName').val();
                var CityID = parseInt($('#txtWarehouseCityId').val());
                var StateName = $('#txtWarehouseState').val();
                var StateID = $('#txtWarehouseStateId').val();
                var CountryName = $('#txtWarehouseCountry').val();
            var CountryID = $('#txtWarehouseCountryId').val();
            var IsReagent = document.getElementById('ChkReagentid').checked;

                if (storeName == "" || storeName == null) {
                    alert("Please Enter the Name")
                }
                else {
                    var warehouseDetails = {
                        HIS_PH_STOREMASTER: seqID,
                        HIS_PH_STORENAME: storeName,
                        //HIS_PH_Address: Address,
                        Address1: Address1,
                        Address2: Address2,
                        AliasName: AliasName,
                        Email: Email,
                        PhoneNumber: PhoneNumber,
                        MobileNo: MobileNo,
                        ARNNo: ARNNo,
                        DLNo: DLNo,
                        Gst: Gst,
                        CityName: CityName,
                        CityID: parseInt(CityID),
                        StateName: StateName,
                        StateID: parseInt(StateID),
                        CountryName: CountryName,
                        CountryID: parseInt(CountryID),
                        IsReagent: IsReagent
                    }
                    $.ajax({
                        url: rootUrl + "/api/ClientMaster/UpdateWarehouseMaster",
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        data: JSON.stringify(warehouseDetails),
                        dataType: 'json',
                        success: function (data) {
                            if (data > 0) {
                                alert("Updated Sucessfully");
                                GetWarehouseName();
                                WarehousePageClear();
                            }
                        },
                        failure: function (response) {
                            alert('failure');
                        },
                        error: function (response) {
                            alert('error');
                        }
                    });
                }
            }