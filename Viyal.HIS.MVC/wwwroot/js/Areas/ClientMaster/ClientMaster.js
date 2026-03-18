$(document).ready(function () {
GetClientDetails();
//GetStoreName();
GetClinicNameinwarehouse();
GetSearchCountry();
GetSearchState();
GetSearchCity();

});
var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
function ClientPageLoad() {
GetClientDetails();
//GetStoreName();
GetClinicNameinwarehouse();
GetSearchCountry();
GetSearchState();
GetSearchCity();
}
function onclickClientPopup() {
   // location.reload();
    var PharmacyMasterFea = JSON.parse(sessionStorage.getItem("PharmacyMasterFeaturesArray"));
    $.ajax({

        url: rootUrl + "/api/ClientMaster/GetClientDetailsByHospitalId",
        type: 'Get',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            $('#txtGstwarn').prop('hidden', false);
            $('#ddlGstDetails').prop('disabled', false);
             var gstDetails = $('#ddlGstDetails').val();
            $('#txtClientGst').prop('disabled', false);
            if (response.length > 0) {
                if (PharmacyMasterFea.includes('Multiple Client')) {
                    GetClinetWarehosuebyHospitalID();

                }
                else {
                    alert('Adding Mulitple Client Feature Not Allowed!!')
                    return false;
                }
            }
            else {
                GetClinetWarehosuebyHospitalID();
            }
        }
    });
    /*document.getElementById("chkheaderDetail").checked = true;*/
}
function GetClinetWarehosuebyHospitalID() {
    $.ajax({
        type: "GET",
        url: rootUrl + "/api/ClientMaster/GetClinetWarehosuebyHospitalID",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (response) {
            $('#ddlClientStoreName').html('');
            $('#ddlClientStoreName').multiselect('destroy');
            //$('#ddlClientStoreName').multiselect('refresh');
            for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                var HIS_PH_STOREMASTER = response[PCHeader].HIS_PH_STOREMASTER;
                var HIS_PH_STORENAME = response[PCHeader].HIS_PH_STORENAME;
                var AliasName = response[PCHeader].AliasName; // suren code 

                $('#ddlClientStoreName').append($("<option></option>").val(HIS_PH_STOREMASTER).html(HIS_PH_STORENAME));
                // $('#ddlClientStoreName').append('<option value="' + HIS_PH_STOREMASTER + '">' + HIS_PH_STORENAME + '</option>').multiselect('rebuild');
            }
            //$('#ddlClientStoreName').multiselect("deselectAll", false).multiselect("refresh");
            $('#ddlClientStoreName').multiselect({
                enableFiltering: true,
                includeSelectAllOption: true,
                maxHeight: 400,
                buttonWidth: '100%',
                dropUp: false
            });
            $('#modal-ClientMaster').modal({
                backdrop: 'static',
                keyboard: false
            });
        }
    })
}
function SaveClientDetails() {
    $('#btnClientSave').prop("disabled", false); // suren code
    var clientName = $('#txtClientName').val();

    var cityName = $('#txtClientCityName').val();
    var CityId = $('#txtClientCityId').val();
    var stateName = $('#txtClientState').val();
    var stateId = $('#txtClientStateId').val();
    var purchaseExpiry = $('#txtClientPurchaseDays').val();
    if (purchaseExpiry == "") {
        purchaseExpiry = "0";
    }
    var DispenseExpiry = $('#txtClientDispenseDays').val();
    if (DispenseExpiry == "") {
        DispenseExpiry = "0";
    }
    var Expirynotification = $('#txtExpiryNotification').val();//vedha
    if (Expirynotification == "") {
        Expirynotification = "0";
    }
    var countryName = $('#txtClientCountry').val();
    var countryId = $('#txtClientCountryId').val();
    if (clientName == "" || clientName == null) {
        alert("Please Enter the Name");
        $('#btnClientSave').prop("disabled", false);
        return false;
    }
    var gstDetails = $('#ddlGstDetails').val();
    if (gstDetails == "Select") {
        alert("Please Select the Gst");
        $('#btnClientSave').prop("disabled", false);
        return false;
    }
    var gst = $('#txtClientGst').val();
    if (gstDetails == "Registered" && gst == "") {
        alert("Please Enter the Gst No");
        $('#btnClientSave').prop("disabled", false);
        return false;

    }
    var gst = $('#txtClientGst').val();
    if (gstDetails == "UnRegistered") {
        $('#txtClientGst').val('');
    }
    
   // var WareHouseName = $('#ddlClientStoreName').val(warehouse_val);
    var warehouse_val = jQuery('#ddlClientStoreName option:selected').toArray().map(item => item.value);
    var ClinicName_val = jQuery('#ddlClinicName option:selected').toArray().map(item => item.value);

    if (warehouse_val == "" || warehouse_val == null) {
        alert("Please Enter the WareHouse");
        $('#btnClientSave').prop("disabled", false);
        return false
    }
    if (ClinicName_val == "" || ClinicName_val == null) {
        alert("Please Enter the ClinicName");
        $('#btnClientSave').prop("disabled", false);
        return false
    }
    if (cityName == "" && stateName == "" && countryName == "") {
        CityId = 0;
        stateId = 0;
        countryId = 0;
        var address1 = $('#txtClientAddress1').val();
        var address2 = $('#txtClientAddress2').val();



        var arn = $('#txtClientArnNo').val();
        var DLNo = $('#txtClientDLNo').val(); // suren code added for DLNo 2
        var email = $('#txtEmail').val();
        var phoneNumber = $('#txtPhoneNumber').val();
        var mobileNo = $('#txtMobileNo').val();
        var billHeader = document.getElementById("chkheaderDetail").checked;
        var noDue = document.getElementById("chkNoDue").checked;
        var roundOff = document.getElementById("chkRoundoff").checked;




        var warehouse_text = $('#ddlClientStoreName option:selected').toArray().map(item => item.text);
        //var warehouse_val = $('#ddlClientStoreName option:selected').toArray().map(item => item.value);
        //var ClinicName_val = $('#ddlClientStoreName option:selected').toArray().map(item => item.value);

        var WarehouseMappingarray = new Array();
        if ((warehouse_val != "" && warehouse_val != null) && (ClinicName_val != "" && ClinicName_val != null)) {
            for (var i = 0; i < warehouse_val.length; i++) {
                for (var j = 0; j < ClinicName_val.length; j++) {
                    var WarehouseMappings = new Object();
                    WarehouseMappings.WarehouseID = parseInt(warehouse_val[i]);
                    WarehouseMappings.ClinicID = ClinicName_val[j];
                    WarehouseMappings.NoDue = noDue;
                    WarehouseMappingarray.push(WarehouseMappings);
                }
            }
        }
        var DiscountPre = $("#txtDisc").val();
        if (DiscountPre !== "")
            DiscountPre = parseFloat($("#txtDisc").val());
        else
            DiscountPre = 0;
        var clientDetails = {
            ClientName: clientName,
            Address1: address1,
            Address2: address2,
            Gst: gst,
            gstDetails: gstDetails,
            ARNNO: arn,
            Email: email,
            CityName: cityName,
            StateName: stateName,
            CountryName: countryName,
            PhomeNumber: phoneNumber,
            MobileNo: mobileNo,
            CityID: parseInt(CityId),
            StateID: parseInt(stateId),
            PurchaseExpiryDays: purchaseExpiry,
            DispenseExpiryDays: DispenseExpiry,
            CountryID: parseInt(countryId),
            BillHeader: billHeader,
            NoDue: noDue,
            BillRoundOff: roundOff,
            warehouseMappings: WarehouseMappingarray,
            DiscountPre: DiscountPre,
            DLNo: DLNo,// suren code added for DLNo2
            Expirynotification: Expirynotification
        }
        console.log(clientDetails);
        $('#btnClientSave').prop("hidden", false);
        $.ajax({
            url: rootUrl + "/api/ClientMaster/CreateClientMaster",
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(clientDetails),
            beforeSend: function () { $("#loading").css("display", "block"); },
            dataType: 'json',
            success: function (data) {
                if (data > 0) {
                    alert("Saved Sucessfully");
                    GetClientDetails();
                    /*  $('#modal-ClientMaster').modal('toggle');*/
                    ClientPageClear();
                }
            },

            failure: function (response) {
                alert(response);
            },
            error: function (response) {
                alert(response);
            },
            complete: function () { $("#loading").css("display", "none") }
        });
    }
    else
        if (cityName == "" || stateName == "" || countryName == "") {
            alert("Please Enter City ,State and Country");
        }
        else {
            if (CityId == "") {
                CityId = 0;
            }
            if (stateId == "") {
                stateId = 0;
            }
            if (countryId == "") {
                countryId = 0;
            }
            var address1 = $('#txtClientAddress1').val();
            var address2 = $('#txtClientAddress2').val();
            var email = $('#txtEmail').val();
            var gst = $('#txtClientGst').val();
            if (gstDetails == "Registered" && gst == "") {
                alert("Please Enter the Gst No");
                $('#btnClientSave').prop("disabled", false);
                return false;

            }
            var purchaseExpiry = $('#txtClientPurchaseDays').val();
            if (purchaseExpiry == "") {
                purchaseExpiry = "0";
            }
            var DispenseExpiry = $('#txtClientDispenseDays').val();
            if (DispenseExpiry == "") {
                DispenseExpiry = "0";
            }
            var Expirynotification = $('#txtExpiryNotification').val();//vedha
            if (Expirynotification == "") {
                Expirynotification = "0";
            }
            var gst = $('#txtClientGst').val();
            if (gstDetails == "UnRegistered") {
                $('#txtClientGst').val('');
            }
            var arn = $('#txtClientArnNo').val();
            var DLNo = $('#txtClientDLNo').val(); // suren code added for DLNo2
            var phoneNumber = $('#txtPhoneNumber').val();
            var mobileNo = $('#txtMobileNo').val();
            var billHeader = document.getElementById("chkheaderDetail").checked;
            var noDue = document.getElementById("chkNoDue").checked;
            var roundOff = document.getElementById("chkRoundoff").checked;
            var warehouse_text = $('#ddlClientStoreName option:selected').toArray().map(item => item.text);
            //var warehouse_val = $('#ddlClientStoreName option:selected').toArray().map(item => item.value);
            //var ClinicName_val = $('#ddlClinicName option:selected').toArray().map(item => item.value);

            var WarehouseMappingarray = new Array();
            if ((warehouse_val != "" && warehouse_val != null) && (ClinicName_val != "" && ClinicName_val != null)) {
                for (var i = 0; i < warehouse_val.length; i++) {
                    for (var j = 0; j < ClinicName_val.length; j++) {
                        var WarehouseMappings = new Object();
                        WarehouseMappings.WarehouseID = parseInt(warehouse_val[i]);
                        WarehouseMappings.ClinicID = ClinicName_val[j];
                        WarehouseMappings.NoDue = noDue;
                        WarehouseMappingarray.push(WarehouseMappings);
                    }
                }
            }
            var DiscountPre = $("#txtDisc").val();
            if (DiscountPre !== "")
                DiscountPre = parseFloat($("#txtDisc").val());
            else
                DiscountPre = 0;
            var clientDetails = {
                ClientName: clientName,
                Address1: address1,
                Address2: address2,
                Email: email,
                gstDetails: gstDetails,
                Gst: gst,
                ARNNO: arn,
                CityName: cityName,
                StateName: stateName,
                CountryName: countryName,
                PhomeNumber: phoneNumber,
                MobileNo: mobileNo,
                CityID: parseInt(CityId),
                StateID: parseInt(stateId),
                CountryID: parseInt(countryId),
                PurchaseExpiryDays: purchaseExpiry,
                DispenseExpiryDays: DispenseExpiry,
                BillHeader: billHeader,
                NoDue: noDue,
                BillRoundOff: roundOff,
                warehouseMappings: WarehouseMappingarray,
                DiscountPre: DiscountPre,
                DLNo: DLNo, // suren code added for DLNo2
                Expirynotification: Expirynotification // vedha
            }
            console.log(clientDetails);
            $('#btnClientSave').prop("hidden", false);
            $.ajax({
                url: rootUrl + "/api/ClientMaster/CreateClientMaster",
                type: "POST",
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify(clientDetails),
                beforeSend: function () { $("#loading").css("display", "block"); },
                dataType: 'json',
                success: function (data) {
                    if (data > 0) {
                        alert("Saved Sucessfully");
                        GetClientDetails();
                        /*  $('#modal-ClientMaster').modal('toggle');*/
                        ClientPageClear();
                    }
                },
                failure: function (response) {
                    alert(response);
                },
                error: function (response) {
                    alert(response);
                },
                complete: function () { $("#loading").css("display", "none") }
            });
        }


}
function UpdateClientDetails() {
    $('#btnClientSave').prop("hidden", true);
    var SeqId = $('#txtSeqId').val();
    var seqID = parseFloat(SeqId);
    //var ClientWarehouseseqid = $('#txtclientwarehouseseqid').val();
    //var ClientWarehouseseqID = parseFloat(ClientWarehouseseqid);

    var clientName = $('#txtClientName').val();
    var cityName = $('#txtClientCityName').val();
    var CityId = $('#txtClientCityId').val();
    var stateName = $('#txtClientState').val();
    var purchaseExpiry = $('#txtClientPurchaseDays').val();
    var DLNo = $('#txtClientDLNo').val(); // suren code added for DLNo2
    var DispenseExpiry = $('#txtClientDispenseDays').val();
    if (DispenseExpiry == "") {
        DispenseExpiry = "0";
    }
    var Expirynotification = $('#txtExpiryNotification').val();//vedha
    if (Expirynotification == "") {
        Expirynotification = "0";
    }
    var stateId = $('#txtClientStateId').val();
    var countryName = $('#txtClientCountry').val();
    var countryId = $('#txtClientCountryId').val()
    if (clientName == "" || clientName == null) {
        alert("Please Enter the Name");
        $('#btnClientSave').prop("disabled", false);
        return false;
    }
    var gstDetails = $('#ddlGstDetails').val();
    if (gstDetails == "Select") {
        alert("Please Select the Gst");
        $('#btnClientSave').prop("disabled", false);
        return false;
    }
    var gst = $('#txtClientGst').val();
    if (gstDetails == "Registered" && gst == "") {
        alert("Please Enter the Gst No");
        $('#btnClientSave').prop("disabled", false);
        return false;

    }
    var gst = $('#txtClientGst').val();
    if (gstDetails == "UnRegistered") {
        $('#txtClientGst').val('');
    }
    var warehouse_val = jQuery('#ddlClientStoreName option:selected').toArray().map(item => item.value);
    var ClinicName_val = jQuery('#ddlClinicName option:selected').toArray().map(item => item.value);
    
    var WareHouseName = $('#ddlClientStoreName').val(warehouse_val);
    //var ClinicName_val = $('#ddlClinicName').val(ClinicName_val);

    //if (warehouse_val == "" || warehouse_val == null) {
    //    alert("Please Enter the WareHouse");
    //    $('#btnClientSave').prop("disabled", false);
    //    return false
    //}
    //if (ClinicName_val == "" || ClinicName_val == null) {
    //    alert("Please Enter the ClinicName");
    //    $('#btnClientSave').prop("disabled", false);
    //    return false
    //}
    if (cityName == "" && stateName == "" && countryName == "") {
        CityId = 0;
        stateId = 0;
        countryId = 0;
        var address1 = $('#txtClientAddress1').val();
        var address2 = $('#txtClientAddress2').val();

        var arn = $('#txtClientArnNo').val();
        var DLNo = $('#txtClientDLNo').val(); // suren code added for DLNo2
        var email = $('#txtEmail').val();
        var phoneNumber = $('#txtPhoneNumber').val();
        var mobileNo = $('#txtMobileNo').val();
        var mobileNo = $('#txtMobileNo').val();
        var billHeader = document.getElementById("chkheaderDetail").checked;
        var noDue = document.getElementById("chkNoDue").checked;
        var roundOff = document.getElementById("chkRoundoff").checked;
        var warehouse_text = $('#ddlClientStoreName option:selected').toArray().map(item => item.text);
        //var warehouse_val = jQuery('#ddlClientStoreName option:selected').toArray().map(item => item.value);
        //var ClinicName_val = jQuery('#ddlClientStoreName option:selected').toArray().map(item => item.value);
        

        
        var WarehouseMappingarray = new Array();
        if ((warehouse_val != "" && warehouse_val != null) && (ClinicName_val != "" && ClinicName_val != null)) {
            for (var i = 0; i < warehouse_val.length; i++) {
                for (var j = 0; j < ClinicName_val.length; j++) {
                    var WarehouseMappings = new Object();
                    // WarehouseMappings.SeqID = ClientWarehouseseqID;
                    WarehouseMappings.WarehouseID = parseInt(warehouse_val[i]);
                    WarehouseMappings.ClinicID = ClinicName_val[j];
                    WarehouseMappings.NoDue = noDue;
                    WarehouseMappingarray.push(WarehouseMappings);
                }
            }
        }
        var DiscountPre = $("#txtDisc").val();
        if (DiscountPre !== "")
            DiscountPre = parseFloat($("#txtDisc").val());
        else
            DiscountPre = 0;
        var clientDetails = {
            SeqID: seqID,
            //ClientWarehouseseqID: ClientWarehouseseqID,
            ClientName: clientName,
            Address1: address1,
            Address2: address2,
            gstDetails: gstDetails,
            Gst: gst,
            ARNNO: arn,
            Email: email,
            CityName: cityName,
            StateName: stateName,
            CountryName: countryName,
            PhomeNumber: phoneNumber,
            MobileNo: mobileNo,
            CityID: parseInt(CityId),
            StateID: parseInt(stateId),
            CountryID: parseInt(countryId),
            BillHeader: billHeader,
            NoDue: noDue,
            BillRoundOff: roundOff,
            PurchaseExpiryDays: purchaseExpiry,
            DispenseExpiryDays: DispenseExpiry,
            warehouseMappings: WarehouseMappingarray,
            DiscountPre: DiscountPre,
            DLNo: DLNo, // suren code added for DLNo2
            Expirynotification: Expirynotification // vedha
        }
        console.log(clientDetails);
        $('#btnClientSave').prop("hidden", false);
        $.ajax({
            url: rootUrl + "/api/ClientMaster/UpdateClientMaster",
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(clientDetails),
            beforeSend: function () { $("#loading").css("display", "block"); },
            dataType: 'json',
            success: function (data) {
                if (data > 0) {
                    alert("Updated Sucessfully");
                    GetClientDetails();
                    /*  $('#modal-ClientMaster').modal('toggle');*/
                    ClientPageClear();
                }
            },
            failure: function (response) {
                alert(response);
            },
            error: function (response) {
                alert(response);
            },
            complete: function () { $("#loading").css("display", "none") }
        });
    }
    else
        if (cityName == "" || stateName == "" || countryName == "") {
            alert("Please Enter City ,State and Country");
        }
        else {
            if (CityId == "") {
                CityId = 0;
            }
            if (stateId == "") {
                stateId = 0;
            }
            if (countryId == "") {
                countryId = 0;
            }
            var address1 = $('#txtClientAddress1').val();
            var address2 = $('#txtClientAddress2').val();
            var email = $('#txtEmail').val();
            var gst = $('#txtClientGst').val();
            var purchaseExpiry = $('#txtClientPurchaseDays').val();
            if (purchaseExpiry == "") {
                purchaseExpiry = "0";
            }
            var DispenseExpiry = $('#txtClientDispenseDays').val();
            if (DispenseExpiry == "") {
                DispenseExpiry = "0";
            }
            var Expirynotification = $('#txtExpiryNotification').val();//vedha
            if (Expirynotification == "") {
                Expirynotification = "0";
            }
            if (gstDetails == "Registered" && gst == "") {
                alert("Please Enter the Gst No");
                $('#btnClientSave').prop("disabled", false);
                return false;

            }
            if (gstDetails == "UnRegistered") {
                $('#txtClientGst').val('');
            }
            var arn = $('#txtClientArnNo').val();
            var DLNo = $('#txtClientDLNo').val(); // suren code added for DLNo2
            var phoneNumber = $('#txtPhoneNumber').val();
            var mobileNo = $('#txtMobileNo').val();
            var billHeader = document.getElementById("chkheaderDetail").checked;
            var noDue = document.getElementById("chkNoDue").checked;
            var roundOff = document.getElementById("chkRoundoff").checked;
            var warehouse_text = $('#ddlClientStoreName option:selected').toArray().map(item => item.text);
            //var warehouse_val = jQuery('#ddlClientStoreName option:selected').toArray().map(item => item.value);
            //var ClinicName_val = jQuery('#ddlClientStoreName option:selected').toArray().map(item => item.value);

           

            var WarehouseMappingarray = new Array();

            if ((warehouse_val != "" && warehouse_val != null) && (ClinicName_val != "" && ClinicName_val != null)) {
                for (var i = 0; i < warehouse_val.length; i++) {
                    for (var j = 0; j < ClinicName_val.length; j++) {
                        var WarehouseMappings = new Object();
                        //warehouseMappings.SeqID = ClientWarehouseseqID;
                        WarehouseMappings.WarehouseID = parseInt(warehouse_val[i]);
                        WarehouseMappings.ClinicID = ClinicName_val[j];
                        WarehouseMappings.NoDue = noDue;
                        WarehouseMappingarray.push(WarehouseMappings);
                    }
                }
            }
            var DiscountPre = $("#txtDisc").val();
            if (DiscountPre !== "")
                DiscountPre = parseFloat($("#txtDisc").val());
            else
                DiscountPre = 0;
            var clientDetails = {
                SeqID: seqID,
                // ClientWarehouseseqID: ClientWarehouseseqID,
                ClientName: clientName,
                Address1: address1,
                Address2: address2,
                gstDetails: gstDetails,
                Gst: gst,
                ARNNo: arn,
                Email: email,
                CityName: cityName,
                StateName: stateName,
                CountryName: countryName,
                PhomeNumber: phoneNumber,
                MobileNo: mobileNo,
                CityID: parseInt(CityId),
                StateID: parseInt(stateId),
                CountryID: parseInt(countryId),
                BillHeader: billHeader,
                NoDue: noDue,
                BillRoundOff: roundOff,
                PurchaseExpiryDays: purchaseExpiry,
                DispenseExpiryDays: DispenseExpiry,
                warehouseMappings: WarehouseMappingarray,
                DiscountPre: DiscountPre,
                DLNo: DLNo, // suren code added for DLNo2
                Expirynotification: Expirynotification // vedha

            }
            console.log(clientDetails);
            $.ajax({
                url: rootUrl + "/api/ClientMaster/UpdateClientMaster",
                type: "POST",
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify(clientDetails),
                beforeSend: function () { $("#loading").css("display", "block"); },
                dataType: 'json',
                success: function (data) {
                    if (data > 0) {
                        alert("Updated Sucessfully");
                        GetClientDetails();
                        /*  $('#modal-ClientMaster').modal('toggle');*/
                        ClientPageClear();
                    }
                },
                failure: function (response) {
                    alert(response);
                },
                error: function (response) {
                    alert(response);
                },
                complete: function () { $("#loading").css("display", "none") }
            });
        }
}
function GetClientDetails() {
    $.ajax({
        url: rootUrl + "/api/ClientMaster/GetClientDetailsByHospitalId",
        type: 'Get',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            BindClientMaster(response);
        }
    })
}
function BindClientMaster(response) {
    var html = "";
    $("#tblClient tbody").empty();
    for (i = 0; i < response.length; i++) {
        //if (response[i].WarehouseName == null)
        //    response[i].WarehouseName = "";
        if (response[i].CityName == null)
            response[i].CityName = "";
        if (response[i].StateName == null)
            response[i].StateName = "";
        if (response[i].CountryName == null)
            response[i].CountryName = "";

        html += "<tr style='font-size:13px;font-family:sans-serif'>";
        html += "<td style='display:none'>" + response[i].SeqID + "</td>";
        html += "<td>" + response[i].ClientName + "</td>";
        html += "<td>" + response[i].Address1 + "</td>";
        html += "<td>" + response[i].Email + "</td>";
        html += "<td>" + response[i].PhomeNumber + "</td>";
        //html += "<td>" + response[i].WarehouseName + "</td>";
        html += "<td>" + response[i].CityName + "</td>";
        html += "<td>" + response[i].StateName + "</td>";
        html += "<td>" + response[i].CountryName + "</td>";
        // html += "<td style='display:none'>" + response[i].ClientWarehouseseqID + "</td>";
        html += "<td> <input type='image' src='/images/Edit1.png' style='height:20px;padding-left: 10px;' onclick = 'GetClientSelect(this);'  />";
        html += "<tr>";
    }
    $("#tblClient tbody").append(html);
}
function GetClientSelect(selectedRow) {
    var row = selectedRow.parentNode.parentNode;
    var SeqId = parseFloat(row.cells[0].innerHTML);
    //var ClientWarehouseseqid = parseFloat(row.cells[8].innerHTML);
    //var ClinicID = 344
    //var ClinicID = $('#ddlClinicName').val();
    $('#txtSeqId').val(SeqId);
    $.ajax({
        url: rootUrl + "/api/ClientMaster/GetClinetWarehosuebyClientID?ClinetID=" + SeqId,
        type: 'Get',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            $('#ddlClientStoreName').html('');
            $('#ddlClientStoreName').multiselect('destroy');
            //$('#ddlClientStoreName').multiselect('refresh');
            for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                var HIS_PH_STOREMASTER = response[PCHeader].HIS_PH_STOREMASTER;
                var HIS_PH_STORENAME = response[PCHeader].HIS_PH_STORENAME;
                var MappingType = response[PCHeader].MappingType; // suren code 
                if (MappingType == 'Mapped')
                    $('#ddlClientStoreName').append($("<option disabled='disabled'></option>").val(HIS_PH_STOREMASTER).html(HIS_PH_STORENAME));
                else
                    $('#ddlClientStoreName').append($("<option></option>").val(HIS_PH_STOREMASTER).html(HIS_PH_STORENAME));

                // $('#ddlClientStoreName').append('<option value="' + HIS_PH_STOREMASTER + '">' + HIS_PH_STORENAME + '</option>').multiselect('rebuild');
            }
            //$('#ddlClientStoreName').multiselect("deselectAll", false).multiselect("refresh");
            $('#ddlClientStoreName').multiselect({
                enableFiltering: true,
                includeSelectAllOption: true,
                maxHeight: 400,
                buttonWidth: '100%',
                dropUp: false
            });
            var WarehouseClinicID = new Array();
            $('#modal-ClientMaster').modal({
                backdrop: 'static',
                keyboard: false
            });
            $.ajax({
                url: rootUrl + "/api/ClientMaster/GetClientDetailsBySeqId?SeqId=" + SeqId,
                type: 'Get',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    $('#modal-ClientMaster').modal({
                        backdrop: 'static',
                        keyboard: false
                    });
                    var a = document.getElementById('chkheaderDetail').value = false;

                    var b = document.getElementById('chkClinicheaderDetail').value = false;

                    if (response[0].warehouseMappings !== 'undefined') {
                        var Substance = response[0].warehouseMappings;
                        var SubstanceMapping = Substance;

                        if (SubstanceMapping.length > 0) {
                            var noDue = SubstanceMapping[0].NoDue;
                            var UserArray = new Array();

                            $.each(SubstanceMapping, function () {
                                var FormulaSeqId = this.WarehouseID;
                                var ClinicID = this.ClinicID;
                                //var ClientWarehouseseqid = this.ClientWarehouseseqID
                                UserArray.push(FormulaSeqId);
                                UserArray.push(ClinicID);
                                var ObjectDetails = new Object();
                                ObjectDetails.ClinicID = ClinicID;
                                WarehouseClinicID.push(ObjectDetails);
                                // UserArray.push(ClientWarehouseseqid);
                            });

                            $('#ddlClientStoreName').multiselect('refresh');
                            $('#ddlClientStoreName').multiselect('select', UserArray, true);

                            $('#ddlClinicName').multiselect('refresh');
                            $('#ddlClinicName').multiselect('select', UserArray, true);


                        }


                    }
                    var warehousename = row.cells[4].innerHTML;
                    var cityname = row.cells[5].innerHTML;
                    var statename = row.cells[6].innerHTML;
                    var countryname = row.cells[7].innerHTML;

                    if (warehousename == "") {
                        warehousename = "-Select-";
                    }

                    var gstDetails = $('#ddlGstDetails').val();
                    $('#txtGstwarn').prop('hidden', true);

                    var gstDetails = $('#ddlGstDetails').val();
                    $('#ddlGstDetails').prop('disabled', true);

                    var gst = $('#txtClientGst').val();                  
                    $('#txtClientGst').prop('disabled', true);

                    var gstdetails = response[0].GstRequired;
                    if (gstdetails == "Registered") {
                        $('#headClientGst').prop("hidden", false);
                    }
                    /*  $('#chkNoDue').prop("Checked", );*/
                    document.getElementById("chkNoDue").checked = noDue;
                    $('#ddlGstDetails').val(gstdetails);
                    $('#txtSeqId').val(response[0].SeqID);
                    //$('#txtclientwarehouseseqid').val(response[0].ClientWarehouseseqid);
                    $('#txtClientName').val(response[0].ClientName);
                    $('#txtClientAddress1').val(response[0].Address1);
                    $('#txtClientAddress2').val(response[0].Address2);
                    $('#txtEmail').val(response[0].Email);
                    $('#txtPhoneNumber').val(response[0].PhomeNumber);
                    $('#txtMobileNo').val(response[0].MobileNo);
                    $('#txtClientCityName').val(response[0].CityName);
                    $('#txtClientState').val(response[0].StateName);
                    $('#txtClientCountry').val(response[0].CountryName);
                    $('#txtClientCityId').val(response[0].CityID);
                    $('#txtClientStateId').val(response[0].StateID);
                    $('#txtClientCountryId').val(response[0].CountryID);
                    $('#txtClientGst').val(response[0].Gst);
                    $("#txtDisc").val(response[0].DiscountPre);
                    var s = $('#chkheaderDetail').prop("Checked", response[0].Gst);
                    $('#chkRoundoff').prop('checked', response[0].BillRoundOff);

                    var a = document.getElementById('chkheaderDetail').value = response[0].BillHeader;
                    /*                $('#ddlGstDetails').text(response[0].gstDetails);*/
                    $('#txtClientArnNo').val(response[0].ARNNo);
                    $('#txtClientDLNo').val(response[0].DLNo); // suren code added for DLNo2
                    /*$('#chkheaderDetail').val(response[0].BillHeader);*/
                    /* $("input[type=checkbox][id=chkheaderDetail]:checked").val();*/
                    /*  document.getElementById('chkheaderDetail').value = ;*/
                    var purchaseExpiry = response[0].PurchaseExpiryDays;
                    if (purchaseExpiry == "0") {
                        $('#txtClientPurchaseDays').val("");
                    }
                    else {
                        $('#txtClientPurchaseDays').val(purchaseExpiry);
                    }
                    var dispenseExpiry = response[0].DispenseExpiryDays;
                    if (dispenseExpiry == "0") {
                        $('#txtClientDispenseDays').val("");
                    }
                    else {
                        $('#txtClientDispenseDays').val(dispenseExpiry);
                    }
                    var Expirynotification = response[0].Expirynotification;//vedha
                    if (Expirynotification == "0") {
                        $('#txtExpiryNotification').val("");
                    }
                    else {
                        $('#txtExpiryNotification').val(Expirynotification);
                    }


                    //setSelectedIndex(document.getElementById("ddlClientStoreName"), warehousename);
                    //setSelectedIndex(document.getElementById("ddlCityName"), cityname);
                    //setSelectedIndex(document.getElementById("ddlStateName"), statename);
                    //setSelectedIndex(document.getElementById("ddlCountryName"), countryname);
                    $('#btnClientSave').prop('hidden', true);
                    $('#btnClientUpdate').prop('hidden', false);

                    //Clinic bind

                    $.ajax({
                        url: "/api/OrderApi/GetClinicByHospitalID",
                        type: "GET",
                        dataType: "json",
                        success: function (response) {
                            if (response.length > 0) {
                                $('#ddlClinicName').html('');
                                $('#ddlClinicName').multiselect('destroy');
                                for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                                    var ClinicID = response[PCHeader].ClinicID;
                                    var ClinicName = response[PCHeader].ClinicName;
                                    var AliasName = response[PCHeader].AliasName; // suren code 
                                    var ClinicIdExists = WarehouseClinicID.findIndex(user => user.ClinicID === ClinicID);
                                    if (ClinicIdExists !== -1)
                                        $('#ddlClinicName').append($("<option disabled='disabled'></option>").val(ClinicID).html(ClinicName));
                                    else
                                        $('#ddlClinicName').append($("<option></option>").val(ClinicID).html(ClinicName));

                                    //if ($('#ddlClinicName').checked) {
                                    //    $('#ddlClinicName').append($("<option selected></option>").val(ClinicID).html(ClinicName));

                                    //}

                                }
                                $('#ddlClinicName').multiselect({
                                    enableFiltering: true,
                                    includeSelectAllOption: true,
                                    maxHeight: 400,
                                    buttonWidth: '100%',
                                    dropUp: false
                                });
                                $('#ddlClinicName').multiselect('refresh');
                                $('#ddlClinicName').multiselect('select', UserArray, true);
                            }
                        }
                    });
                }
            });

            //clinic bind 
        }
        
    });
   

}
function GetClinetWarehosuebyClientID(SeqId) {
    
}
function ClientPageClear() {
$('#txtSeqId').val('');
$('#txtClientName').val('');
$('#txtClientAddress1').val('');
$('#txtClientAddress2').val('');
$('#txtClientGst').val('');
$('#ddlGstDetails').val("Select");
$('#txtClientArnNo').val('');
$('#txtClientDLNo').val(''); /// suren code added for DLNo 2
$('#txtEmail').val('');
$('#txtPhoneNumber').val('');
$('#txtMobileNo').val('');
$('#txtMobileNo').val('');
$('#txtClientCityName').val('');
$('#txtClientState').val('');
$('#txtClientCountry').val('');
$('#txtClientCityId').val('');
$('#txtClientStateId').val('');
$('#txtClientCountryId').val('');
$('#txtDisc').val('');
$('#btnClientSave').prop("hidden", false);
$('#btnClientUpdate').prop("hidden", true);
$('#modal-ClientMaster').modal('toggle');
$('#ddlClientStoreName option:selected').prop("selected", false); // 555
$("#ddlClientStoreName").multiselect('refresh');
$('#ddlClinicName option:selected').prop("selected", false); // 555
    $("#ddlClinicName").multiselect('refresh');
document.getElementById("chkNoDue").checked = false;
document.getElementById("chkRoundoff").checked = false;
}
function isNumberAndSpecialCharacters(e) {
var isValid = false;
var regex = /^[0-9-+()\s]*$/;
var phoneno = e.key;
isValid = regex.test(phoneno);
if (!isValid) {
e.preventDefault();
//return false;
}   
}
function isNumber(e) {
var code = ('charCode' in e) ? e.charCode : e.keyCode;
if (!(code == 32) && // space
!(code > 47 && code < 58))// numeric (0-9)
//!(code > 64 && code < 91) && // upper alpha (A-Z)
//!(code > 96 && code < 123)) { // lower alpha (a-z)
{
e.preventDefault();
}
}
function OnPackTypeClick() {
var DrugForm = $("#txtPackage").val();
if (DrugForm != null && DrugForm != "")
$("#txtPackage").autocomplete("search", DrugForm);
else
$("#txtPackage").autocomplete("search", "");
}
function GetStoreName() {
$.ajax({
    url: "/Pharma/Invoice/GetStoreNameByHospital",
type: "GET",
dataType: "json",
success: function (response) {
    if (response.length > 0) {
        $('#ddlClientStoreName').empty();
        for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
            var HIS_PH_STOREMASTER = response[PCHeader].HIS_PH_STOREMASTER;
            var HIS_PH_STORENAME = response[PCHeader].HIS_PH_STORENAME;
            var AliasName = response[PCHeader].AliasName; // suren code 
                                   
            $('#ddlClientStoreName').append($("<option></option>").val(HIS_PH_STOREMASTER).html(HIS_PH_STORENAME));
            if ($('#ddlClientStoreName').checked) {
                $('#ddlClientStoreName').append($("<option></option>").val(HIS_PH_STOREMASTER).html(HIS_PH_STORENAME));

            }
        }
        $('#ddlClientStoreName').multiselect({
            enableFiltering: true,
            includeSelectAllOption: true,
            maxHeight: 400,
            buttonWidth: '100%',
            dropUp: false
        });
    }
}
});
}
function GetClinicNameinwarehouse() {
$.ajax({
    url: "/api/OrderApi/GetClinicByHospitalID",
    type: "GET",
    dataType: "json",
    success: function (response) {
    if (response.length > 0) {
        $('#ddlClinicName').empty();
        for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
            var ClinicID = response[PCHeader].ClinicID;
            var ClinicName = response[PCHeader].ClinicName;
            var AliasName = response[PCHeader].AliasName; // suren code 
            $('#ddlClinicName').append($("<option></option>").val(ClinicID).html(ClinicName));
            //if ($('#ddlClinicName').checked) {
            //    $('#ddlClinicName').append($("<option selected></option>").val(ClinicID).html(ClinicName));

            //}

        }
        $('#ddlClinicName').multiselect({
            enableFiltering: true,
            includeSelectAllOption: true,
            maxHeight: 400,
            buttonWidth: '100%',
            dropUp: false
        });
    }
    }
});
}
function GetCity() {
$.ajax({
url: rootUrl + "/api/ClientMaster/GetCity",
type: "GET",
dataType: "json",
success: function (response) {
    if (response.length > 0) {
        $('#ddlCityName').empty();
        $('#ddlCityName')
            .append($("<option></option>").val(0).html('-Select-'));
        for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
            var CityID = response[PCHeader].CitySeqID;
            var CityName = response[PCHeader].CityName;
            $('#ddlCityName')
                .append($("<option></option>").val(CityID).html(CityName));
        }
    }
}
});
}
function OnCityClick() {
var City = $("#txtClientCityName").val();
if (City != null && City != "")
$("#txtClientCityName").autocomplete("search", City);
else
$("#txtClientCityName").autocomplete("search", "");
}
function GetSearchCity() {

$("#txtClientCityName").autocomplete({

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
    $("#txtClientCityName").val(ui.item.label);
    $("#txtClientCityName").val(ui.item.label);
    $("#txtClientCityId").val(ui.item.value);
    GetClientCityData(ui.item.value);

},
minLength: 0,
appendTo: "#modal-ClientMaster"

});
//$(".City").autocomplete("option", "appendTo", ".eventInsForm");
}
function GetClientCityData(CityId) {
var cityid = parseFloat(CityId)
$.ajax({
type: "GET",
url: rootUrl + "/api/ClientMaster/GetStateCountryByCityID/?CityID=" + cityid + "",
contentType: "application/json; charset=utf-8",
dataType: "json",
async: true,
success: function (response) {
if (response.length > 0) {
for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
var CountryID = response[PCHeader].CountrySeqID;
var CountryName = response[PCHeader].CountryName;
var stateID = response[PCHeader].StateSeqID;
var StateName = response[PCHeader].StateName;
$('#txtClientState').val(StateName);
$('#txtClientStateId').val(stateID);
$('#txtClientCountry').val(CountryName);
$('#txtClientCountryId').val(CountryID);
}
}
else {
$('#txtClientState').val('');
$('#txtClientStateId').val('');
$('#txtClientCountry').val('');
$('#txtClientCountryId').val('');
}
},
failure: function (response) {
},
error: function (response) {
}
});
}
function GetCityDetailsByCityName() {
var cityName = $('#txtClientCityName').val();
var id = 0;
$('#txtClientCityId').val(id);

$.ajax({
type: "GET",
url: rootUrl + "/api/ClientMaster/GetCityDetailsByCityName/?cityName=" + cityName.trim(),
contentType: "application/json; charset=utf-8",
dataType: "json",
async: true,
success: function (response) {
if (response.length > 0) {
for (i = 0; i < response.length; i++) {
var cityId = response[i].CitySeqID;
var countryName = response[i].CountryName;
var stateName = response[i].StateName;
var stateId = response[i].StateSeqID;
var countryId = response[i].CountrySeqID;
$('#txtClientCityId').val(cityId);
$('#txtClientState').val(stateName);
$('#txtClientStateId').val(stateId);
$('#txtClientCountry').val(countryName);
$('#txtClientCountryId').val(countryId);
                       
}
}
             
},
failure: function (response) {
},
error: function (response) {
}
});

}
function OnStateClick() {
var State = $("#txtClientState").val();
if (State != null && State != "")
$("#txtClientState").autocomplete("search", State);
else
$("#txtClientState").autocomplete("search", "");
}
function GetSearchState() {

$("#txtClientState").autocomplete({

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
    $("#txtClientState").val(ui.item.label);
    $("#txtClientState").val(ui.item.label);
    $("#txtClientStateId").val(ui.item.value);
    GetClientStateData(ui.item.value);
    //$("#txtCustomerName").val(ui.item.label);
    //$("#txtContactSearch").val('');
},
minLength: 0,
appendTo: "#modal-ClientMaster"
});
//$(".State").autocomplete("option", "appendTo", ".eventInsForm");
}
function GetClientStateData(StateId) {
var stateid = parseFloat(StateId);


$.ajax({
type: "GET",
url: rootUrl + "/api/ClientMaster/GetCountryByStateID/?StateID=" + stateid + "",
contentType: "application/json; charset=utf-8",
dataType: "json",
async: true,
success: function (response) {
if (response.length > 0) {
for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
var CountryID = response[PCHeader].CountrySeqID;
var CountryName = response[PCHeader].CountryName;
$('#txtClientCountry').val(CountryName);
$('#txtClientCountryId').val(CountryID);
}
}
else {
$('#txtClientCountry').val('');
$('#txtClientCountryId').val('');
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
function GetStateDetailsByStateName() {
var stateName = $('#txtClientState').val();
var stateid = 0;
$('#txtClientStateId').val(stateid);
$.ajax({
type: "GET",
url: rootUrl + "/api/ClientMaster/GetStateDetailsByStateName/?StateName=" + stateName.trim(),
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
$('#txtClientStateId').val(StateID);
$('#txtClientCountry').val(CountryName);
$('#txtClientCountryId').val(CountryID);
}
}

},
failure: function (response) {
},
error: function (response) {
}
});

}
function OnCountryClick() {
var Country = $("#txtClientCountry").val();
if (Country != null && Country != "")
$("#txtClientCountry").autocomplete("search", Country);
else
$("#txtClientCountry").autocomplete("search", "");
}
function GetSearchCountry() {

$("#txtClientCountry").autocomplete({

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
    $("#txtClientCountry").val(ui.item.label);
    $("#txtClientCountryId").val(ui.item.value);
    //$("#txtCustomerName").val(ui.item.label);
    //$("#txtContactSearch").val('');
},
minLength: 0,
appendTo: "#modal-ClientMaster"
});
//$(".Country").autocomplete("option", "appendTo", ".eventInsForm");
}
function GetCountyDetailsByCountryName() {
var countryName = $('#txtClientCountry').val();
var countryid = 0;
$('#txtClientCountryId').val(countryid);

$.ajax({
type: "GET",
url: rootUrl + "/api/ClientMaster/GetCountryDetailsByCountryName/?CountryName=" + countryName.trim(),
contentType: "application/json; charset=utf-8",
dataType: "json",
async: true,
success: function (response) {
if (response.length > 0) {
for (i = 0; i < response.length; i++) {
var CountryID = response[i].CountrySeqId;
$('#txtClientCountryId').val(CountryID);
}
}

},
failure: function (response) {
},
error: function (response) {
}
});

}

//function GetDLNoDetailsByDLNo() {
//    var DLNo = $('#txtClientDLNo').val();

//    $.ajax({
//        type:"GET",
//        url:rootUrl + 
//    })
//}  --- suren code added for DLNo2

function GetState() {
$.ajax({
    url: rootUrl + "/api/ClientMaster/GetState",
    type: "GET",
    dataType: "json",
    success: function (response) {
        if (response.length > 0) {
            $('#ddlStateName').empty();
            $('#ddlStateName')
                .append($("<option></option>").val(0).html('-Select-'));
            for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                var StateID = response[PCHeader].StateSeqID;
                var StateName = response[PCHeader].StateName;
                $('#ddlStateName')
                    .append($("<option></option>").val(StateID).html(StateName));
            }
        }
    }
});
}
function GetCountry() {
$.ajax({
url: rootUrl + "/api/ClientMaster/GetCountry",
type: "GET",
dataType: "json",
success: function (response) {
    if (response.length > 0) {
        $('#ddlCountryName').empty();
        $('#ddlCountryName')
            .append($("<option></option>").val(0).html('-Select-'));
        for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
            var CountryID = response[PCHeader].CountrySeqId;
            var CountryName = response[PCHeader].CountryName;
            $('#ddlCountryName')
                .append($("<option></option>").val(CountryID).html(CountryName));
        }
    }
}
});
}
function CityChange() {
try {
var e = document.getElementById("ddlCityName");
var cityid = e.options[e.selectedIndex].value;
           
}
catch (e) {

}
}
function StateChange() {
try {
var e = document.getElementById("ddlStateName");
var stateid = e.options[e.selectedIndex].value;
$.ajax({
type: "GET",
url: rootUrl + "/api/ClientMaster/GetCountryByStateID/?StateID=" + stateid + "",
contentType: "application/json; charset=utf-8",
dataType: "json",
async: true,
success: function (response) {
if (response.length > 0) {
for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
    var CountryID = response[PCHeader].CountrySeqID;
var CountryName = response[PCHeader].CountryName;
setSelectedIndex(document.getElementById("ddlCountryName"), CountryName);
}
}
else {
setSelectedIndex(document.getElementById("ddlCountryName"), '-Select-');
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
function setSelectedIndex(s, v) {
try {
for (var i = 0; i < s.options.length; i++) {
if (s.options[i].text == v) {
s.options[i].selected = true;
return;
}
}
}
catch (e) {
}
}
function SelectGstNumber() {
var gstDetails = $('#ddlGstDetails').val();
if (gstDetails == "Registered") {
$('#headClientGst').prop("hidden", false);
}
else if (gstDetails == "UnRegistered") {
$('#headClientGst').prop("hidden", true);
}
else if (gstDetails == "Select") {
$('#headClientGst').prop("hidden", true);
}
}