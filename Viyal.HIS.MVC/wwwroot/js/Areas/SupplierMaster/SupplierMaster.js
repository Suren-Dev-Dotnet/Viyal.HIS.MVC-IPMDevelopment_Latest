$(document).ready(function () {
    //SearchCity();
    //SearchState();
    //SearchCountry();
    //GetSupplierDetails();

    $('#modal-Supplier').on('hidden.bs.modal', function (e) {
        $(this)
            .find("input,textarea,select")
            .val('')
            .end()
            .find("input[type=checkbox], input[type=radio]")
            .prop("checked", "")
            .end();
    });

});
// To call on tab click in PharmacyMasterView.cshtml
function SupplierPageLoad() {
    SearchCity();
    SearchState();
    SearchCountry();
    GetSupplierDetails();
}
var rootUrl = window.location.protocol + "//" + document.location.hostname + ":" + window.location.port;
var btnType = 0;
var ClinicMailId = "";
GetClinicMailID();

function ContactsPopup() {
    $('#modal-default').modal({ backdrop: 'static', keyboard: false });
    $('#modal-default').modal('show');
}
function SupplierPopup() {
    $("#btnSupplierSave").prop('hidden', false);
    $("#btnSupplierUpdate").prop('hidden', true);
    $('#modal-Supplier').modal({ backdrop: 'static', keyboard: false });
    //$('#modal-Supplier').modal('show'); //using this allow popup to close on clicking on screen.

}
function GetClinicMailID() {
    
    $.ajax({
        url: rootUrl + "/api/TestApi/GetClinicMailID",
        type: "POST",
        contentType: "application/json; charset=utf-8",
        dataType: 'json',
        success: function (response) {
            if (response.length > 0) {
                ClinicMailId = response[0].EmailAddress;
            }
        }
    });
}
function ToSaveGenerateOtpPopup() {
    var buttonType = document.getElementById("btnSupplierSave").value;
    if (SupplierSaveValidation()) {
        btnType = 0;
        $('#GenerateOTPAdd').modal({ backdrop: 'static', keyboard: false }); 
        var AddContent = "To add a supplier enter the OTP that is sent to " + ClinicMailId;
        $('#lblRequestOtpAdd').text(AddContent);
        $('#partitionedAdd').val('');
        GenarateOtpforVerification('',buttonType);
    }
}
function ToUpdateGenerateOtpPopup() {
    var buttonType = document.getElementById("btnSupplierUpdate").value;
    btnType = 1;
    $('#GenerateOTPUpdate').modal({ backdrop: 'static', keyboard: false });
    var UpdateContent = "To update supplier details enter the OTP that is sent to " + ClinicMailId;
    $('#lblRequestOtpUpdate').text(UpdateContent);
    $('#partitionedUpdate').val('');
    GenarateOtpforVerification('',buttonType);
}
function ToDeleteGenerateOtpPopup() {
    var buttonType = document.getElementById("btnSupplierDelete").value;
    btnType = 2;
    $('#GenerateOTPDelete').modal({ backdrop: 'static', keyboard: false });
    var DeleteContent = "To delete a supplier enter the OTP that is sent to " + ClinicMailId;
    $('#lblRequestOtpDelete').text(DeleteContent);
    $('#partitionedDelete').val('');
    GenarateOtpforVerification('',buttonType);

}

function ContactPopup() {
    $('#modal-Supp_Contact').modal({ backdrop: 'static', keyboard: false });
    //$('#modal-Supp_Contact').modal('show');
}
function DeleteSupplierPopup(SelectedRow) {
    $('#modal-Supp_delete').modal({ backdrop: 'static', keyboard: false });
    var row = SelectedRow.parentNode.parentNode;
    var SupplierId = row.cells[0].innerHTML;
    $("#txtSupplierId").val(SupplierId);
    //$('#modal-Supp_delete').modal('show');
}
function DeleteConatctPopup(SelectedRow) {
    $('#modal-Supp_deleteContact').modal({ backdrop: 'static', keyboard: false });
    //$('#modal-Supp_deleteContact').modal('show');
    var row = SelectedRow.parentNode.parentNode;
    var PH_ContactDetailID = row.cells[0].innerHTML;
    sessionStorage.setItem("PH_ContactDetailID", PH_ContactDetailID)

}


function UpdateSupplierMaster() {
    try {
        $("#btnSupplierUpdate").prop('disabled', true);
        if (SupplierSaveValidation()) {
            var txt = "";
            var SupplierID = $('#txtSupplierId').val();
            var SupplierId = parseFloat(SupplierID);
            var SupplierName = ($('#txtSupplierName').val()).trim();
            var Address1 = $('#txtSupplierAddress1').val();
            var Address2 = $('#txtSupplierAddress2').val();
            var City = ($('#txtSupplierCity').val()).trim();
            var Cityid = $('#txtSupplierCityId').val();
            var CityId = parseFloat(Cityid);
            var State = ($('#txtSupplierState').val()).trim();
            var Stateid = $('#txtSupplierStateId').val();
            var StateId = parseFloat(Stateid);
            var Country = ($('#txtSupplierCountry').val()).trim();;
            var Countryid = $('#txtSupplierCountrySeqId').val();
            var CountryId = parseFloat(Countryid);
            var TelephoneNo1 = ($('#txtSupplierTelephoneno1').val()).trim();
            var TelephoneNo2 = ($('#txtSupplierTelephoneno2').val()).trim();
            var EmailId = ($('#txtSupplierEmailId').val()).trim();
            var GSTRegNo = ($('#txtSupplierGSTRegNo').val()).trim();
            var Url = ($('#txtSupplierUrl').val()).trim();
            var ContactName = ($('#txtContactName').val()).trim();
            var Designation = ($('#txtDesignation').val()).trim();
            var MobileNo1 = ($('#txtMobileNo1').val()).trim();
            var MobileNo2 = ($('#txtMobileNo2').val()).trim();
            var ContactEmailId = ($('#txtContactEmailId').val()).trim();
            var CityPin = $('#imgCityPin').val();

            if (Address1 != null) {
                Address1 = Address1.trim();
            }
            else {
                Address1 = "";
            }
            if (Address2 != null) {
                Address2 = Address2.trim();
            }
            else {
                Address2 = "";
            }

            $.ajax({
                url: rootUrl + "/api/TestApi/IsSupplierExists",
                type: 'Get',
                contentType: "application/json; charset=utf-8",
                data: { SupplierName: SupplierName, CityName: City, GstNo: GSTRegNo, Address1: Address1, Address2: Address2, SupplierId: SupplierId },
                dataType: "json",
                success: function (response) {
                    if (response) {
                        $('#btnSupplierUpdate').prop("disabled", false);
                        txt = "Supplier Already Exists";
                        alert(txt);
                        return false;
                    }
                    else {
                        var UpdateSupplier = {
                            PH_SupplierID: SupplierId,
                            PH_SupplierName: SupplierName,
                            PH_Supplier_Address1: Address1,
                            PH_Supplier_Address2: Address2,
                            PH_Supplier_State: State,
                            PH_Supplier_Office_Contact1: TelephoneNo1,
                            PH_Supplier_Office_Contact2: TelephoneNo2,
                            PH_Supplier_EmailId: EmailId,
                            PH_Supplier_GSTRegNo: GSTRegNo,
                            PH_Supplier_Url: Url,
                            PH_SupplierContact_Person: ContactName,
                            PH_SupplierContact_Designation: Designation,
                            PH_SupplierContact_Person_Phone: MobileNo1,
                            PH_SupplierContact_Person_Phone2: MobileNo2,
                            PH_SupplierContact_Person_EmailId: ContactEmailId,
                            //PH_Supplier_CityId: CityId,
                            //PH_Supplier_CountryId: CountryId,
                            //PH_Supplier_StateId: StateId,
                            CountryName: Country,
                            CityName: City

                        };

                        $.ajax({
                            url: rootUrl + "/api/TestApi/UpdateSupplierMaster",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            data: JSON.stringify(UpdateSupplier),
                            dataType: 'json',
                            success: function (data) {
                                if (data == true) {
                                    alert("Updated Sucessfully");
                                    SearchSupplierBySupplierName();
                                    $("#btnSupplierUpdate").prop('disabled', false);
                                    $('#modal-Supplier').modal('hide');
                                    $('#GenerateOTPUpdate').modal('hide');

                                    //window.location.href = "/Pharmacy/PharmacyMasters/PharmacyMastersView";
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
                }

            });

        }
        else {
            $("#btnSupplierUpdate").prop('disabled', false);
        }
    }
    catch (e) { console.log(e); }

}
function SaveSupplierMaster() {
    try {
        $('#btnSupplierSave').prop("disabled", true);
        if (SupplierSaveValidation()) {
            var txt = "";
            var SupplierId = 0;
            var SupplierName = $('#txtSupplierName').val();
            var Address1 = $('#txtSupplierAddress1').val();
            var City = ($('#txtSupplierCity').val()).trim();
            var Cityid = $('#txtSupplierCityId').val();
            var CityId = parseFloat(Cityid);
            var State = ($('#txtSupplierState').val()).trim();
            var Stateid = $('#txtSupplierStateId').val();
            var StateId = parseFloat(Stateid);
            var Country = ($('#txtSupplierCountry').val()).trim();
            var Countryid = $('#txtSupplierCountrySeqId').val();
            var CountryId = parseFloat(Countryid);
            var TelephoneNo1 = ($('#txtSupplierTelephoneno1').val()).trim();
            var TelephoneNo2 = ($('#txtSupplierTelephoneno2').val()).trim();
            var EmailId = ($('#txtSupplierEmailId').val()).trim();
            var GSTRegNo = ($('#txtSupplierGSTRegNo').val()).trim();
            var Url = ($('#txtSupplierUrl').val()).trim();
            var CityPin = $('#imgCityPin').val();

            if (Address1 != null) {
                Address1 = Address1.trim();
            }
            else {
                Address1 = "";
            }
            var Address2 = ($('#txtSupplierAddress2').val()).trim();
            if (Address2 != null) {
                Address2 = Address2.trim();
            }
            else {
                Address2 = "";
            }

            $.ajax({
                url: rootUrl + "/api/TestApi/IsSupplierExists",
                type: 'Get',
                contentType: "application/json; charset=utf-8",
                data: { SupplierName: SupplierName, CityName: City, GstNo: GSTRegNo, Address1: Address1, Address2: Address2, SupplierId: SupplierId },
                dataType: "json",
                success: function (response) {
                    if (response) {
                        $('#btnSupplierSave').prop("disabled", false);
                        txt = "Supplier Already Exists";
                        alert(txt);
                        return false;
                    }
                    else {

                        var SaveSupplier = {
                            PH_SupplierName: SupplierName,
                            PH_Supplier_Address1: Address1,
                            PH_Supplier_Address2: Address2,
                            PH_Supplier_State: State,
                            PH_Supplier_Office_Contact1: TelephoneNo1,
                            PH_Supplier_Office_Contact2: TelephoneNo2,
                            PH_Supplier_EmailId: EmailId,
                            PH_Supplier_GSTRegNo: GSTRegNo,
                            PH_Supplier_Url: Url,
                            //PH_Supplier_CityId: CityId,
                            //PH_Supplier_CountryId: CountryId,
                            //PH_Supplier_StateId: StateId,
                            CountryName: Country,
                            CityName: City

                        };


                        $.ajax({
                            url: rootUrl + "/api/TestApi/CreateSupplierMaster",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            data: JSON.stringify(SaveSupplier),
                            dataType: 'json',
                            success: function (response) {
                                if (response > 0) {
                                    alert("Saved Sucessfully");
                                    SearchSupplierBySupplierName();
                                    $('#btnSupplierSave').prop("disabled", false);
                                    $('#modal-Supplier').modal('hide');
                                    $('#GenerateOTPAdd').modal('hide');
                                    //window.location.href = "/Pharmacy/PharmacyMasters/PharmacyMastersView";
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
                }
            });

        }
        else {
            $('#btnSupplierSave').prop("disabled", false);
        }
    }
    catch (e) { console.log(e); }

}
function SupplierSaveValidation() {
    try {
        var txt = "Required to fill the following field(s)";
        var opt = 0;
        var SupplierName = $('#txtSupplierName').val();
        var Address1 = $('#txtSupplierAddress1').val();
        var Address2 = $('#txtSupplierAddress2').val();
        var City = $('#txtSupplierCity').val();
        var State = $('#txtSupplierState').val();
        var Country = $('#txtSupplierCountry').val();
        var TelephoneNo1 = $('#txtSupplierTelephoneno1').val();
        var TelephoneNo2 = $('#txtSupplierTelephoneno2').val();
        var EmailId = $('#txtSupplierEmailId').val();
        var GSTRegNo = $('#txtSupplierGSTRegNo').val();
        var Url = $('#txtSupplierUrl').val();

        if (SupplierName == "" || SupplierName == null) {
            txt += "\n - Please Enter Supplier Name";
            opt = 1;
        }
        if (City == "" || City == null) {
            txt += "\n - Please Enter City";
            opt = 1;
        }
        if (State == "" || State == null) {
            txt += "\n - Please Enter State";
            opt = 1;
        }
        if (Country == "" || Country == null) {
            txt += "\n - Please Enter Country";
            opt = 1;
        }
        if (GSTRegNo == "" || GSTRegNo == null) {
            txt += "\n - Please Enter Gst Regn No";
            opt = 1;
        }

        if (opt == 1) {
            alert(txt);
            return false;
        }

        return true;
    }
    catch (e) { console.log(e); }
}
function SupplierClear() {
    $('#modal-Supplier').modal('hide');
    $('#modal-Supp_delete').modal('hide');
    $('#GenerateOTPAdd').modal('hide');
    $('#GenerateOTPUpdate').modal('hide');
    $('#GenerateOTPDelete').modal('hide');
    //window.location.href = "/Pharmacy/PharmacyMasters/PharmacyMastersView";
}
//function ClinicPinclick() {
//    try {
//        var City = $('#txtCity').val();
//        var clinicname = document.getElementById('Clinic').ej2_instances[0].text;
//        var clinicid = document.getElementById('Clinic').ej2_instances[0].value;
//        if (clinicname == "" || clinicname == null) {
//            alert('Please Enter Clinic name to Pin');
//        }
//        else if (clinicid == clinicname) {
//            alert('Please Enter Valid Clinic Name');
//            document.getElementById('Clinic').ej2_instances[0].text = "";
//        }
//        else {
//            $.ajax({
//                url: rootUrl + "/Patient/UpdateClinicPin/?Cliniccode=" + clinicid + "",
//                type: 'GET',
//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                success: function (response) {
//                    var data = response;
//                    if (data == true) {
//                        alert('Clinic Pinned Successfully.');
//                        window.location.href = "/SupplierMaster/SupplierMaster";
//                    }
//                },
//            });
//        }
//    }
//    catch (e) {

//    }
//}
function OnCityClick() {
    var City = $("#txtSupplierCity").val();
    if (City != null && City != "")
        $("#txtSupplierCity").autocomplete("search", City);
    else
        $("#txtSupplierCity").autocomplete("search", "");
}
function SearchCity() {

    $("#txtSupplierCity").autocomplete({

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
            $("#txtSupplierCity").val(ui.item.label);
            $("#txtSupplierCityName").val(ui.item.label);
            $("#txtSupplierCityId").val(ui.item.value);
            SupplierCityChange(ui.item.value);
            //$("#txtCustomerName").val(ui.item.label);
            //$("#txtContactSearch").val('');
        },
        minLength: 0,
        appendTo: "#modal-Supplier"
    });
    //$(".City").autocomplete("option", "appendTo", ".events");
}
function OnStateClick() {
    var State = $("#txtSupplierState").val();
    if (State != null && State != "")
        $("#txtSupplierState").autocomplete("search", State);
    else
        $("#txtSupplierState").autocomplete("search", "");
}
function SearchState() {

    $("#txtSupplierState").autocomplete({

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
            $("#txtSupplierState").val(ui.item.label);
            $("#txtSupplierStateName").val(ui.item.label);
            $("#txtSupplierStateId").val(ui.item.value);
            SupplierStateChange(ui.item.value);
            //$("#txtCustomerName").val(ui.item.label);
            //$("#txtContactSearch").val('');
        },
        minLength: 0,
        appendTo: "#modal-Supplier"
    });
    //$(".State").autocomplete("option", "appendTo", ".eventInsForm");
}
function OnCountryClick() {
    var Country = $("#txtSupplierCountry").val();
    if (Country != null && Country != "")
        $("#txtSupplierCountry").autocomplete("search", Country);
    else
        $("#txtSupplierCountry").autocomplete("search", "");
}
function SearchCountry() {

    $("#txtSupplierCountry").autocomplete({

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
            $("#txtSupplierCountry").val(ui.item.label);
            $("#txtSupplierCountryName").val(ui.item.label);
            $("#txtSupplierCountrySeqId").val(ui.item.value);
            //$("#txtCustomerName").val(ui.item.label);
            //$("#txtContactSearch").val('');
        },
        minLength: 0,
        appendTo: "#modal-Supplier"
    });
    //$(".Country").autocomplete("option", "appendTo", ".eventInsForm");
}

function SupplierCityChange(CityId) {
    try {
        //var CityId = $("#txtSupplierCityId").val();

        $.ajax({
            type: "GET",
            url: rootUrl + "/api/ClientMaster/GetStateCountryByCityID/?CityID=" + CityId + "",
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

                        $("#txtSupplierState").val(StateName);
                        $("#txtSupplierCountry").val(CountryName);
                        //setSelectedIndex(document.getElementById("ddlStateName"), StateName);
                        //setSelectedIndex(document.getElementById("ddlCountryName"), CountryName);
                    }
                }
                //else {
                //    setSelectedIndex(document.getElementById("ddlStateName"), '-Select-');
                //    setSelectedIndex(document.getElementById("ddlCountryName"), '-Select-');
                //}
            },
            failure: function (response) {
            },
            error: function (response) {
            }
        });
    }
    catch (e) {

    }
}

function SupplierStateChange(StateId) {
    try {
        //var StateId = $("#txtSupplierStateId").val();

        $.ajax({
            type: "GET",
            url: rootUrl + "/api/ClientMaster/GetCountryByStateID/?StateID=" + StateId + "",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            async: true,
            success: function (response) {
                if (response.length > 0) {
                    for (PCHeader = 0; PCHeader < response.length; PCHeader++) {
                        var CountryID = response[PCHeader].CountrySeqID;
                        var CountryName = response[PCHeader].CountryName;

                        $("#txtSupplierCountry").val(CountryName);
                        //setSelectedIndex(document.getElementById("ddlCountryName"), CountryName);
                    }
                }
                //else {
                //    setSelectedIndex(document.getElementById("ddlCountryName"), '-Select-');
                //}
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

function GetSupplierDetails() {
    $.ajax({
        url: rootUrl + "/api/TestApi/GetSupplierDetails",
        type: 'Get',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            BindSupplierDetails(response);
        }
    });
}

function BindSupplierDetails(response) {
    var html = "";
    $("#tblSupplier tbody").empty();
    for (Supplier = 0; Supplier < response.length; Supplier++) {
        var EmailId = response[Supplier].PH_Supplier_EmailId;
        if (EmailId == null) {
            EmailId = "";
        }
        var CityName = response[Supplier].CityName;
        if (CityName == null) {
            CityName = "";
        }
        var CountryName = response[Supplier].CountryName;
        if (CountryName == null) {
            CountryName = "";
        }
        var StateName = response[Supplier].StateName
        if (StateName == null) {
            StateName = "";
        }

        var SupplierId = response[Supplier].PH_SupplierID;
        $('#txtSupplierId').val(SupplierId);
        html += "<tr  onclick='GetContactDetails(this,event)'>";
        html += "<td style='display:none'>" + SupplierId + "</td>";
        html += "<td>" + response[Supplier].PH_SupplierName + "</td>";
        html += "<td>" + response[Supplier].PH_Supplier_Address1 + "</td>";
        html += "<td>" + CityName + "</td>";
        html += "<td>" + StateName + "</td>";
        html += "<td>" + CountryName + "</td>";
        html += "<td>" + EmailId + "</td>";
        html += "<td > <input type='image' src='/images/Edit1.png' style='height:20px' onclick='GetScreenSelect(this,event);' />" +
            "<input type='image' src='/images/Delete1.jpg' style='height:25px;margin-left:3px;margin-left: 12px;' onclick='DeleteSupplierPopup(this);' /></td >";
        html += "<tr>";
    }
    $("#tblSupplier tbody").append(html);

}

//function somefunction(e) {
//    if (e.target.cellIndex === 1) { return; }
//    /* Do something, the td is clickable */
//}

function GetContactDetails(SelectedRow, e) {
    var id = e.target.closest('td');
    if (e.target.cellIndex === 7 || id.cellIndex == 7) { return; }
    else
        //var row = SelectedRow.parentNode.parentNode;
        var row = SelectedRow;
    var Supplier = row.cells[0].innerHTML;
    var SupplierId = parseFloat(Supplier);
    ContactPopup();
    //BindSupplierContactDetailsSeqId(SupplierId);
    BindContactDetails(SupplierId);

}

function BindContactDetails(SupplierId) {
    var SupplierID = SupplierId;
    $('#txtSupplierId').val(SupplierID);
    var html = "";
    $("#ContactDetails tbody").empty();
    $.ajax({
        url: rootUrl + "/api/TestApi/GetSupplierContactDetails?SupplierId=" + SupplierId,
        type: 'Get',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            for (Supplier = 0; Supplier < response.length; Supplier++) {
                html += "<tr>";
                html += "<td style='display:none'>" + response[Supplier].PH_ContactDetailId + "</td>";
                //html += "<td  >" + response[Supplier].PH_SupplierName + "</td>";
                html += "<td>" + response[Supplier].PH_SupplierContact_Person + "</td>";
                html += "<td>" + response[Supplier].PH_SupplierContact_Person_Phone + "</td>";
                html += "<td>" + response[Supplier].PH_SupplierContact_Designation + "</td>";
                html += "<td>" + response[Supplier].PH_SupplierContact_Person_EmailId + "</td>";
                html += "<td> <input type='image' src='/images/Edit1.png' style='height:20px' onclick ='BindUpdateDetails(this);' />" +
                    "<input type='image' src='/images/Delete1.jpg' style='height:25px;margin-left:3px;margin-left: 12px;' onclick='DeleteConatctPopup(this);' /></td >";
                html += "<td style='display:none'>" + SupplierID + "</td>";
                html += "<tr>";
            }
            $("#ContactDetails tbody").append(html);
        }

    });

}
//function BindSupplierContactDetailsSeqId(SupplierId) {
//    //var SupplierID = SupplierId;
//    var html = "";
//    $.ajax({
//        url: rootUrl + "/api/TestApi/GetSupplierDetailsBySeqId?SupplierId=" + SupplierId,
//        type: 'Get',
//        contentType: "application/json; charset=utf-8",
//        dataType: "json",
//        success: function (response) {

//            for (Supplier = 0; Supplier < response.length; Supplier++) {
//                html += "<tr>";
//                //html += "<td style='display:none'>" + SupplierId + "</td>";
//                html += "<td style='display:none'>" + response[Supplier].PH_SupplierName + "</td>";
//                html += "<td>" + response[Supplier].PH_SupplierContact_Person + "</td>";
//                html += "<td>" + response[Supplier].PH_SupplierContact_Person_Phone + "</td>";
//                html += "<td>" + response[Supplier].PH_SupplierContact_Person_EmailId + "</td>";
//                html += "<td>" + response[Supplier].PH_SupplierContact_Designation + "</td>";
//                html += "<td> <input type='image' src='/images/Edit1.png' style='height:20px' ;' />" +
//                    "<input type='image' src='/images/Delete1.jpg' style='height:25px;margin-left:3px;margin-left: 12px;' onclick='DeleteDrugDetails(this);' /></td >";
//                html += "<tr>";
//            }


//        }

//    });


//}
function BindUpdateDetails(SelectedRow) {
    var row = SelectedRow.parentNode.parentNode;
    var ContactDetailId = row.cells[0].innerHTML;
    var PH_ContactDetailId = parseFloat(ContactDetailId);
    BindContactData(PH_ContactDetailId);

}
function BindContactData(PH_ContactDetailId) {
    $.ajax({
        url: rootUrl + "/api/TestApi/GetSupplierContactDetailsById?PH_ContactDetailId=" + PH_ContactDetailId,
        type: 'Get',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            $('#modal-default').modal('show');
            for (var Supplier = 0; Supplier < response.length; Supplier++) {
                $('#txContactDetailId').val(PH_ContactDetailId);
                $('#txtContactName').val(response[Supplier].PH_SupplierContact_Person);
                $('#txtDesignation').val(response[Supplier].PH_SupplierContact_Designation);
                $('#txtMobileNo1').val(response[Supplier].PH_SupplierContact_Person_Phone);
                $('#txtMobileNo2').val(response[Supplier].PH_SupplierContact_Person_Phone2);
                $('#txtContactEmailId').val(response[Supplier].PH_SupplierContact_Person_EmailId);
                $('#txtSuppierId').val(response[Supplier].PH_SupplierID);
                $('#btnCntupdate').attr('hidden', false);
                $('#btnCntSave').attr('hidden', true);

            }

        }
    });
}

function GetScreenSelect(SelectedRow, e) {
    if (e.target.cellIndex === 7)
        $('#modal-Supp_Contact').modal('toggle');
    //$().modal('toggle');
    var row = SelectedRow.parentNode.parentNode;
    //var row = SelectedRow;
    var SupplierId = row.cells[0].innerHTML;
    $('#modal-Supplier').modal('show');
    BindSupplierDetailsBySeqId(SupplierId);
}

function BindSupplierDetailsBySeqId(SupplierId) {
    var SupplierID = SupplierId;
    $.ajax({
        url: rootUrl + "/api/TestApi/GetSupplierDetailsBySeqId?SupplierId=" + SupplierId,
        type: 'Get',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {

            for (Supplier = 0; Supplier < response.length; Supplier++) {

                $('#txtSupplierId').val(SupplierID);
                $('#txtSupplierName').val(response[Supplier].PH_SupplierName);
                $('#txtSupplierAddress1').val(response[Supplier].PH_Supplier_Address1);
                $('#txtSupplierAddress2').val(response[Supplier].PH_Supplier_Address2);
                $('#txtSupplierCity').val(response[Supplier].CityName);
                $('#txtSupplierState').val(response[Supplier].StateName);
                $('#txtSupplierCountry').val(response[Supplier].CountryName);
                $('#txtSupplierTelephoneno1').val(response[Supplier].PH_Supplier_Office_Contact1);
                $('#txtSupplierTelephoneno2').val(response[Supplier].PH_Supplier_Office_Contact2);
                $('#txtSupplierEmailId').val(response[Supplier].PH_Supplier_EmailId);
                $('#txtSupplierGSTRegNo').val(response[Supplier].PH_Supplier_GSTRegNo);
                $('#txtSupplierUrl').val(response[Supplier].PH_Supplier_Url);
                $('#txtSupplierCityId').val(response[Supplier].PH_Supplier_CityId);
                $('#txtSupplierStateId').val(response[Supplier].PH_Supplier_StateId);
                $('#txtSupplierCountrySeqId').val(response[Supplier].PH_Supplier_CountryId);
                $('#btnSupplierUpdate').attr('hidden', false);
                $('#btnSupplierSave').attr('hidden', true);
            }
        }
    });



}


function UpdateContactDetails() {
    var SuppierId = $('#txtSuppierId').val();
    var SuppierID = parseFloat(SuppierId)
    var ContactDetailId = $('#txContactDetailId').val();
    var ContactId = parseFloat(ContactDetailId)
    var ContactName = $('#txtContactName').val();
    var Designation = $('#txtDesignation').val();
    var MobileNo1 = $('#txtMobileNo1').val();
    var MobileNo2 = $('#txtMobileNo2').val();
    var ContactEmailId = $('#txtContactEmailId').val();
    var UpdateContact = {
        PH_SupplierContact_Person: ContactName,
        PH_SupplierContact_Designation: Designation,
        PH_SupplierContact_Person_Phone: MobileNo1,
        PH_SupplierContact_Person_Phone2: MobileNo2,
        PH_SupplierContact_Person_EmailId: ContactEmailId,
        PH_ContactDetailId: ContactId,
        PH_SupplierID: SuppierID
    }
    $.ajax({
        url: rootUrl + "/api/TestApi/UpdateContactDetails",
        type: "POST",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify(UpdateContact),
        dataType: 'json',
        success: function (response) {
            if (response > 0) {
                alert("Updated Sucessfully");
                OnContactCancel();
                var SupplierId = $('#txtSupplierId').val();
                BindContactDetails(SupplierId);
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
function OnContactCancel() {

    $('#txContactDetailId').val('');
    $('#txtContactName').val('');
    $('#txtDesignation').val('');
    $('#txtMobileNo1').val('');
    $('#txtMobileNo2').val('');
    $('#txtContactEmailId').val('');
    $('#txtSuppierId').val('');
    $('#btnCntupdate').prop('hidden', true);
    $('#btnCntSave').prop('hidden', false);
}
function SaveContactDetails() {
    var SuppierId = $('#txtSupplierId').val();
    var SuppierID = parseFloat(SuppierId)
    var ContactName = $('#txtContactName').val();
    var Designation = $('#txtDesignation').val();
    var MobileNo1 = $('#txtMobileNo1').val();
    var MobileNo2 = $('#txtMobileNo2').val();
    var ContactEmailId = $('#txtContactEmailId').val();
    var SaveContact = {
        PH_SupplierContact_Person: ContactName,
        PH_SupplierContact_Designation: Designation,
        PH_SupplierContact_Person_Phone: MobileNo1,
        PH_SupplierContact_Person_Phone2: MobileNo2,
        PH_SupplierContact_Person_EmailId: ContactEmailId,
        PH_SupplierID: SuppierID
    }
    $.ajax({
        url: rootUrl + "/api/TestApi/CreateContactDetails",
        type: "POST",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify(SaveContact),
        dataType: 'json',
        success: function (response) {
            if (response > 0) {
                alert("Saved Sucessfully");
                OnContactCancel();
                var SupplierId = $('#txtSupplierId').val();
                BindContactDetails(SupplierId)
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

//function GetRowDeleteSelectedRow() {
//    var row = SelectedRow;
//    var Supplier = row.cells[0].innerHTML;
//    var PH_SupplierID = parseFloat(Supplier);

//}

function DeleteSupplierDetail() {
    var PH_SupplierId = $('#txtSupplierId').val();
    var PH_SupplierID = parseFloat(PH_SupplierId);
    $.ajax({
        url: rootUrl + "/api/TestApi/DeletSupplierDetail?PH_SupplierID=" + PH_SupplierID,
        type: "POST",
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response > 0) {
                alert("Deleted Sucessfully");
                //GetSupplierDetails();
                SearchSupplierBySupplierName();
                $('#GenerateOTPDelete').modal('hide');
                $('#modal-Supp_delete').modal('hide');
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
function DeleteContactDetail() {
    var PH_ContactDetailID = sessionStorage.getItem("PH_ContactDetailID");
    var PH_ContactDetailId = parseFloat(PH_ContactDetailID);
    $.ajax({
        url: rootUrl + "/api/TestApi/DeletContactDetail?PH_ContactDetailId=" + PH_ContactDetailId,
        type: "POST",
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            if (response > 0) {
                alert("Deleted Sucessfully");
                var SupplierId = $('#txtSupplierId').val();
                BindContactDetails(SupplierId)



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
function SearchSupplierBySupplierName() {
    var SupplierName = $('#txtSupplierSearch').val()
    if (SupplierName == "" || SupplierName == null) {
        GetSupplierDetails();
    }
    $.ajax({
        url: rootUrl + "/api/TestApi/SearchSupplierBySupplierName?Search=" + SupplierName,
        type: "Get",
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            BindSupplierDetails(response);
        }

    });
}
function GotoLogin() {
    try {
        window.location.href = "/Login/Login";
    }
    catch (e) {
    }
}

function GenarateOtpforVerification(Type, ButtonType) {
    const newOtp = Math.floor(1000 + Math.random() * 9000);
    var SupplierId = $('#txtSupplierId').val();
    //var PH_SupplierID = parseFloat(SupplierId);
    var PH_SupplierID = 0;
    if (!isNaN(SupplierId) && SupplierId != "") {
        PH_SupplierID = parseFloat(SupplierId);
    }


    if (btnType == 1) {
        var SupplierName = $('#txtSupplierName').val();
        var Address1 = $('#txtSupplierAddress1').val();
        var Address2 = $('#txtSupplierAddress2').val();
        var City = $('#txtSupplierCity').val();
        var State = $('#txtSupplierState').val();
        var Country = $('#txtSupplierCountry').val();
        var TelephoneNo1 = $('#txtSupplierTelephoneno1').val();
        var TelephoneNo2 = $('#txtSupplierTelephoneno2').val();
        var EmailId = $('#txtSupplierEmailId').val();
        var GSTRegNo = $('#txtSupplierGSTRegNo').val();
        var Url = $('#txtSupplierUrl').val();
    }
    var sendJsonData = {
        OTP: newOtp,
        Type: Type,
        ButtonType: ButtonType,
        PH_SupplierID: PH_SupplierID,
        PH_SupplierName: SupplierName,
        PH_Supplier_Address1: Address1,
        PH_Supplier_Address2: Address2,
        PH_Supplier_State: State,
        PH_Supplier_Office_Contact1: TelephoneNo1,
        PH_Supplier_Office_Contact2: TelephoneNo2,
        PH_Supplier_EmailId: EmailId,
        PH_Supplier_GSTRegNo: GSTRegNo,
        PH_Supplier_Url: Url,
        CountryName: Country,
        CityName: City
    };

        $.ajax({
            type: "post",
            url: rootUrl + "/api/TestApi/GenerateOtpforSupplierMaster",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(sendJsonData),
            dataType: "json",
            //async: false,
            success: function (response) {
                if (response > 0) {

                }
            }
        });
}

function OnSubmitOtpForSupplier() {
    try {
        var OTP = 0;
        var ButtonType = "";
        if (btnType == 0) {
            OTP = $("#partitionedAdd").val();
        }
        else if (btnType == 1) {
            OTP = $("#partitionedUpdate").val();
        }
        else if (btnType == 2) {
            OTP = $("#partitionedDelete").val();
        }
                $.ajax({
                    type: "GET",
                    url: rootUrl + "/api/TestApi/SubmitSupplierMasterOTP",
                    contentType: "application/json; charset=utf-8",
                    data: {
                        OTP: OTP,
                    },
                    dataType: "json",
                    async: false,
                    success: function (response) {
                        if (response) {
                            alert("Validate Successful");
                            if (btnType == 0) {
                                SaveSupplierMaster();
                            }
                            else if (btnType == 1) {
                                UpdateSupplierMaster();
                            }
                            else if (btnType == 2) {
                                DeleteSupplierDetail();
                            }
                            /*window.location.href = rootUrl + "/SupplierMaster/SupplierMaster";*/
                        }
                        else {
                            alert("Invalid otp");
                            if (btnType == 0) {
                                $("#btnResendOTPforSupplierAdd").prop('hidden', false);
                            }
                            else if (btnType == 1) {
                                $("#btnResendOTPforSupplierUpdate").prop('hidden', false);
                            }
                            else if (btnType == 2) {
                                $("#btnResendOTPforSupplierDelete").prop('hidden', false);
                            }
                            
                        }
                    }
                });
    } catch (e) {
        console.log(e);
    }
}