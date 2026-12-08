

$("#ls_add_compit_btn").on("click", function () {
    $("#ls_add_compit_modal").modal("show");
    $("#ls_add_compit_modal_form")[0].reset();
    $("#ls_add_compit_modal_form").removeClass('was-validated');
    $("#ord_order_table_tbody tr.added-item").remove();
    $("#ls_add_Organizer_venue").val('');
    $("#ls_add_Organizer_titlee").val('');
    $("#ls_add_Organizer_Date").val('');
});


function getCurrDate() {
    //if (!date) return "";

    var today = new Date();
    var dd = String(today.getDate()).padStart(2, '0');
    var mm = String(today.getMonth() + 1).padStart(2, '0'); //January is 0!
    var yyyy = today.getFullYear();

    return dd + '/' + mm + '/' + yyyy;
}


function convertJsonDate(date) {
    if (!date) return "";

    var fullDate = new Date(parseInt(date.substr(6)));
    var twoDigitMonth = (fullDate.getMonth() + 1) + ""; if (twoDigitMonth.length == 1) twoDigitMonth = "0" + twoDigitMonth;

    var twoDigitDate = fullDate.getDate() + ""; if (twoDigitDate.length == 1) twoDigitDate = "0" + twoDigitDate;
    return twoDigitDate + "/" + twoDigitMonth + "/" + fullDate.getFullYear();

}


load_org_for_dropdown();

function load_org_for_dropdown() {
    $.ajax({
        type: "POST",
        url: "/Organizers/ShowOrganizersForDropDown",
        contentType: "application/json; charset-utf-8",
        success: function (resp) {
            if (resp.error) {
                iziToast.error({
                    title: 'ERROR!',
                    message: resp.message,
                    position: 'bottomRight'
                });
            }
            else {

                orgs = resp.data;

                $("#ls_filter_compit_org").empty();
                $("#ls_add_compit_org").empty();
                $("#ls_edit_compit_org").empty();

                $("#ls_filter_compit_org").append('<option value="">Select Organization</option>');
                $("#ls_add_compit_org").append('<option value="">Select Organization</option>');
                $("#ls_edit_compit_org").append('<option value="">Select Organization</option>');

                $.each(resp.data, function (index, value) {
                    $("#ls_filter_compit_org").append('<option value="' + value.Id + '">' + value.OrganizerName + '</option>');
                    $("#ls_add_compit_org").append('<option value="' + value.Id + '">' + value.OrganizerName + '</option>');
                    $("#ls_edit_compit_org").append('<option value="' + value.Id + '">' + value.OrganizerName + '</option>');

                });
            }
        },

        error: function (jqXHR, exception) {
            var msg = '';
            if (jqXHR.status == 0) {
                msg = 'Not Connected.\nVerify Network.';
            }
            else if (jqXHR.status == 404) {
                msg = 'Requested Page not FOUND. [ERROR:404]';
            }
            else if (jqXHR.status == 500) {
                msg = 'Internal Server Error. [ERROR:500]';
            }
            else if (exception == 'parseerror') {
                msg = 'Requested JSON parse failed.';
            }
            else if (exception == 'timeout') {
                msg = 'Time Out Error.';
            }
            else if (exception == 'abort') {
                msg = 'Ajax request aborted.';
            }
            else {
                msg = 'Uncaught Error.\n + jqXHR.responseText';
            }

            iziToast.error({
                title: 'error!',
                message: msg,
                position: 'bottomRight'
            });
        },

    });
}



$("#ls_add_compit_org").on("change", function (e) {
    e.preventDefault();

    var selectedOrgId = $(this).val();
    var selectedOrg = orgs.find(org => org.Id == selectedOrgId);

    if (selectedOrg) {
        $("#ls_add_Organizer_venue").val(selectedOrg.Venue);
        $("#ls_add_Organizer_titlee").val(selectedOrg.EventName);
        $("#ls_add_Organizer_Date").val(convertJsonDate(selectedOrg.EventDate));
    } else {
        $("#ls_add_Organizer_venue").val('');
        $("#ls_add_Organizer_titlee").val('');
        $("#ls_add_Organizer_Date").val('');
    }
});



load_team_for_dropdown();

let team_for_dropdown_Table = [];

function load_team_for_dropdown() {
    $.ajax({
        type: "POST",
        url: "/Compitition/GetTeamOnCompanyDropdown",
        contentType: "application/json; charset-utf-8",
        success: function (resp) {
            if (resp.error) {
                iziToast.error({
                    title: 'ERROR!',
                    message: resp.message,
                    position: 'bottomRight'
                });
            }
            else {
                team_for_dropdown_Table = resp.Company;

               // console.log("hello", team_for_dropdown_Table);
            }
        },

        error: function (jqXHR, exception) {
            var msg = '';
            if (jqXHR.status == 0) {
                msg = 'Not Connected.\nVerify Network.';
            }
            else if (jqXHR.status == 404) {
                msg = 'Requested Page not FOUND. [ERROR:404]';
            }
            else if (jqXHR.status == 500) {
                msg = 'Internal Server Error. [ERROR:500]';
            }
            else if (exception == 'parseerror') {
                msg = 'Requested JSON parse failed.';
            }
            else if (exception == 'timeout') {
                msg = 'Time Out Error.';
            }
            else if (exception == 'abort') {
                msg = 'Ajax request aborted.';
            }
            else {
                msg = 'Uncaught Error.\n + jqXHR.responseText';
            }

            iziToast.error({
                title: 'error!',
                message: msg,
                position: 'bottomRight'
            });
        },

        beforeSend: function () {

        },

        complete: function () {

        }
    });
}


function LoadTeamOnCompanyAuto(CompanyNameInput, TeamNameInput, data) {

    //console.log(data);

    try {
        let NedGrpSelectVal = CompanyNameInput.options[CompanyNameInput.selectedIndex].value;
        if (NedGrpSelectVal <= 0) {
            CompanyNameInput.length = 1;
            $.each(data, function (index, value) {
                CompanyNameInput.options[CompanyNameInput.options.length] = new Option(value.CompanyName, value.Id);
            });
        }
    }
    catch
    {
        $.each(data, function (index, value) {
            CompanyNameInput.options[CompanyNameInput.options.length] = new Option(value.CompanyName, value.Id);
        });
    }

    let ngId = CompanyNameInput.options[CompanyNameInput.selectedIndex].value;
    if (ngId <= 0) {
        TeamNameInput.length = 1;
        return;
    }

    TeamNameInput.length = 0;
    $.each(data.find(e => e.Id === parseInt(ngId)).TeamInfo, function (index, value) {
        TeamNameInput.options[TeamNameInput.options.length] = new Option(value.TeamName, value.Id);
    });

}


function create_input_element(placeholderText, inputName, inputClassId, inputId) {

    let input = document.createElement("input");
    input.name = inputName;
    input.className = "qtybri form-control form-control-sm " + inputClassId;

    input.placeholder = placeholderText;
    if (inputId == undefined) {
        input.id = inputClassId;
    }
    input.type = "text";
    return input;
}

function create_select_item(selectText, selectName, selectId) {

    let select = document.createElement("select");
    select.name = selectName;
    select.className = "qtybrs form-select-sm form-select " + selectId;
    select.required = true;
    select.style.width = "130px";
    return select;
}


$("#add_item_btn").on("click", function (e) {

    create_order_item_row_for_add();
});



async function create_order_item_row_for_add() {

    //CompanyName
    let CompanyNameInput = create_select_item("CompanyName", "CompanyName_det", "CompanyName_id");
    let CompanyNameCell = $("<td>").append(CompanyNameInput);

    //TeamName
    let TeamNameInput = create_select_item("TeamName", "TeamName_det", "TeamName_id");
    let TeamNameCell = $("<td>").append(TeamNameInput);

    //Position
    let PositionInput = create_select_item("Position", "Position_det", "Position_id");
    for (let i = 1; i <= 20; i++) {
        let option = document.createElement('option');
        option.value = i.toString();
        option.innerHTML = `${i}${i === 1 ? "st" : i === 2 ? "nd" : i === 3 ? "rd" : "th"}`;
        PositionInput.appendChild(option);
    }

    let PositionCell = $("<td>").append(PositionInput);



    //Remarks
    let RemarksInput = create_input_element("Remarks", "Remarks_det", "Remarks_id");
    RemarksInput.maxLength = 100;
    let RemarksCell = $("<td>").append(RemarksInput);

    //Close
    let closeBtn = $("<button>").attr({ "type": "button", "class": "btn btn-danger", style: "font-family: auto;" }).append('<i class="bi bi-x-square"></i>');
    let closeBtnCell = $("<td>").append(closeBtn);


    var row = $("<tr>").attr("class", "text-center added-item").append(CompanyNameCell, TeamNameCell, PositionCell, RemarksCell, closeBtnCell);

    $('#ord_order_table_tbody').prepend(row);

    (function ($) {

        LoadTeamOnCompanyAuto(CompanyNameInput, TeamNameInput, team_for_dropdown_Table);

        CompanyNameInput.onchange = function () {
            LoadTeamOnCompanyAuto(CompanyNameInput, TeamNameInput, team_for_dropdown_Table);
        }

        closeBtn.on("click", function (e) {
            e.preventDefault();
            if ($('#ord_order_table_tbody tr.added-item').length <= 1) {
                iziToast.warning({
                    title: 'Warning!',
                    message: "You cannot delete this row.Please keep at least one row.",
                    position: 'bottomRight'
                });
                return;
            }
            row.remove();
        });

    })(jQuery);
}


//Save

$("#ls_add_compit_modal_form").on("submit", function (e) {
    e.preventDefault();

    let details = getOrderQuantitiesArr();
    if (details.length === 0) {
        iziToast.warning({
            title: 'Warning!',
            message: "Please add at least one competition detail row.",
            position: 'bottomRight'
        });
        return;
    }

    json = {

        OrganizerId: $("#ls_add_compit_org").val(), 
        Information: $("#ls_rp_EmpInfo_filter_info").val(),
        Remarks: $("#ls_rp_EmpInfo_filter_remarks").val(), 
        CompitionActiveStatus: $("#ls_compit_add_status").val(),
        CompititionDetailses: details

    };

    //console.log("json", json);

        $.ajax({
            url: '/Compitition/AddCompitition',
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(json),
            beforeSend: function () {
                $("#ls_compit_loading_spinner").show();
            },
            success: function (resp) {
                if (resp.error) {
                    iziToast.error({
                        title: 'error!',
                        message: resp.message,
                        position: 'bottomRight'
                    });
                }

                else {

                    $("#ls_add_compit_modal").modal("hide");

                    iziToast.success({
                        title: 'Saved Successfully!',
                        message: resp.message,
                        position: 'bottomRight'
                    });

                    load_compititions_table(1);

                    $("#ls_add_compit_modal_form")[0].reset();
                    $("#ls_add_compit_modal_form").removeClass('was-validated');
                    $("#ord_order_table_tbody tr.added-item").remove();
                    $("#ls_add_Organizer_venue").val('');
                    $("#ls_add_Organizer_titlee").val('');
                    $("#ls_add_Organizer_Date").val('');
                }
            },

            error: function (jqXHR, exception) {
                var msg = '';

                if (jqXHR.status == 0) {
                    msg = 'Not Connected.\nVerify Network.';
                }

                else if (jqXHR.status == 404) {
                    msg = 'Requested Page not FOUND. [ERROR:404]';
                }

                else if (jqXHR.status == 500) {
                    msg = 'Internal Server Error. [ERROR:500]';
                }

                else if (exception == 'parseerror') {
                    msg = 'Requested JSON parse failed.';
                }

                else if (exception == 'timeout') {
                    msg = 'Time Out Error.';
                }

                else if (exception == 'abort') {
                    msg = 'Ajax request aborted.';
                }

                else {
                    msg = 'Uncaught Error.\n + jqXHR.responseText';
                }

                iziToast.error({
                    title: 'error!',
                    message: msg,
                    position: 'bottomRight'
                });

            },

            complete: function () {
                $("#ls_compit_loading_spinner").hide();
            }

        });
});

function getOrderQuantitiesArr() {
    let OrderQuantitiesArr = [];

    $('#ord_order_table_tbody tr.added-item').each(function () {
        let CompanyId = $(this).find(".CompanyName_id option:selected").val();
        let TeamId = $(this).find(".TeamName_id option:selected").val();
        let Position = $(this).find(".Position_id option:selected").val();
        let Remarks = $(this).find(".Remarks_id").val();

        if (CompanyId && TeamId && Position) {
            OrderQuantitiesArr.push({
                CompanyId: CompanyId,
                TeamId: TeamId,
                Position: Position,
                Remarks: Remarks || null
            });
        }
    });

    return OrderQuantitiesArr;
}


load_compititions_table(1);

function load_compititions_table() {

    json = {

        OrganizerId: $("#ls_filter_compit_org").val() || -1,
        //TeamId: $("#ls_compit_filter_teamName").val() || -1,
        CompitionActiveStatus: $("#ls_compit_filter_status").val(),
        limit: $("#ls_filter_limit").val() || 10
    };

    //console.log("testjson", json);

    $.ajax({
        type: "POST",
        url: "/Compitition/ShowCompitition",
        data: JSON.stringify(json),
        contentType: "application/json; charset-utf-8",

        beforeSend: function () {
            $("#ls_compit_loading_spinner").show();
        },

        success: function (resp) {
            if (resp.error) {
                iziToast.error({
                    title: 'ERROR!',
                    message: resp.message,
                    position: 'bottomRight'
                });
            }
            else {
                 //console.log("test", resp);
                 show_compititions_list(resp);
            }
        },

        error: function (jqXHR, exception) {

            var msg = '';

            if (jqXHR.status == 0) {
                msg = 'Not Connected.\nVerify Network.';
            }

            else if (jqXHR.status == 404) {
                msg = 'Requested Page not FOUND. [ERROR:404]';
            }

            else if (jqXHR.status == 500) {
                msg = 'Internal Server Error. [ERROR:500]';
            }

            else if (exception == 'parseerror') {
                msg = 'Requested JSON parse failed.';
            }

            else if (exception == 'timeout') {
                msg = 'Time Out Error.';
            }

            else if (exception == 'abort') {
                msg = 'Ajax request aborted.';
            }

            else {
                msg = 'Uncaught Error.\n + jqXHR.responseText';
            }

            iziToast.error({
                title: 'error!',
                message: msg,
                position: 'bottomRight'
            });
        },

        complete: function () {
            $("#ls_compit_loading_spinner").hide();
        }
    });
}


function show_compititions_list(resp) {

    $("#ls_compit_table_tbody").empty();

    if (resp.data.length <= 0) {
        iziToast.warning({
            title: 'Warning!',
            message: "Data Not Available",
            position: 'bottomRight'
        });
    }

    $.each(resp.data, function (index, value) {
        var slnocell = $("<td>").append(index + 1);
        var OrgName = $("<td>").append(value.OrganizerName);
        var Venue = $("<td>").append(value.Venue);
        var EventName = $("<td>").append(value.EventName);
        var EventDate = $("<td>").append(convertJsonDate(value.EventDate));
        var Information = $("<td>").append(value.Information);
        var Remarks = $("<td>").append(value.Remarks);
        var CompitionActiveStatus = $("<td>");

        if (value.CompitionActiveStatus == 1) {
            $("<div>").attr("class", "badge bg-success").append("Active").appendTo(CompitionActiveStatus);
        }
        else if (value.CompitionActiveStatus == 0) {
            $("<div>").attr("class", "badge bg-danger").append("Inactive").appendTo(CompitionActiveStatus);
        }
        else {
            $("<div>").attr("class", "badge bg-danger").append("-").appendTo(CompitionActiveStatus);
        }

        var iconcell = $("<td>");
        var icondiv = $("<div>").attr("class", "d-flex justify-content-center").appendTo(iconcell);
        var editicon = $("<i>").attr({
            "class": "e-btn bi-pen-fill text-white bg-warning rounded-circle shadow",
            "style": "font-size: 18px; padding:10px; cursor: pointer; border: 2px solid white;",
            "title": "Edit Section"
        }).appendTo(icondiv);
        var deleteicon = $("<i>").attr({
            "class": "e-btn bi-trash-fill text-white bg-danger rounded-circle shadow",
            "style": "font-size: 18px; padding:10px; cursor: pointer; border: 2px solid white;",
            "title": "Delete Section"
        }).appendTo(icondiv);

        $("<tr>").attr("class", "text-center").append(slnocell, OrgName, Venue, EventName, EventDate, Information,
            Remarks, CompitionActiveStatus, iconcell).appendTo("#ls_compit_table_tbody");

        (function ($) {
            editicon.on("click", function (e) {
                e.preventDefault();
                //console.log(value);
                $("#ls_edit_compit_modal").modal("show");
                $("#ls_edit_compit_org").data("Id", value.Id);
                $("#ls_edit_compit_org").val(value.OrganizerId);

                $("#ls_edit_Organizer_venue").val(value.Venue);
                $("#ls_edit_Organizer_titlee").val(value.EventName);
                $("#ls_edit_Organizer_Date").val(convertJsonDate(value.EventDate));

                $("#ls_edit_compit_org").off("change").on("change", function (e) {
                    e.preventDefault();

                    var selectedOrgId = $(this).val();
                    var selectedOrg = orgs.find(org => org.Id == selectedOrgId);

                    if (selectedOrg) {
                        $("#ls_edit_Organizer_venue").val(selectedOrg.Venue);
                        $("#ls_edit_Organizer_titlee").val(selectedOrg.EventName);
                        $("#ls_edit_Organizer_Date").val(convertJsonDate(selectedOrg.EventDate));
                    } else {
                        $("#ls_edit_Organizer_venue").val('');
                        $("#ls_edit_Organizer_titlee").val('');
                        $("#ls_edit_Organizer_Date").val('');
                    }
                });

                $("#ls_edit_EmpInfo_filter_info").val(value.Information);
                $("#ls_edit_EmpInfo_filter_remarks").val(value.Remarks);
                $("#ls_compit_edit_status").val(value.CompitionActiveStatus);


                $("#ord_order_table_tbody_edit tr.added-item").remove();
                $.each(value.totissue, async function (index, _value) {
                    create_order_item_row_for_edit(_value);
                });


            });
            deleteicon.on("click", function (e) {
                e.preventDefault();

                $("#ls_delete_compit_modal").modal("show");
                $("#ls_delete_compit_id_hidden").data("Id", value.Id);
            });
        })(jQuery);
    });
}

$("#edit_item_btn").on("click", function (e) {

    create_order_item_row_for_edit();
});


async function create_order_item_row_for_edit(rowdata) {

    //console.log("rowdata", rowdata);

    //CompanyName
    let CompanyNameInput = create_select_item("CompanyName", "CompanyName_det", "CompanyName_id");
    let CompanyNameCell = $("<td>").append(CompanyNameInput);

    //TeamName
    let TeamNameInput = create_select_item("TeamName", "TeamName_det", "TeamName_id");
    let TeamNameCell = $("<td>").append(TeamNameInput);

    //Position
    let PositionInput = create_select_item("Position", "Position_det", "Position_id");
    for (let i = 1; i <= 20; i++) {
        let option = document.createElement('option');
        option.value = i.toString();
        option.innerHTML = `${i}${i === 1 ? "st" : i === 2 ? "nd" : i === 3 ? "rd" : "th"}`;
        PositionInput.appendChild(option);
    }

    let PositionCell = $("<td>").append(PositionInput);



    //Remarks
    let RemarksInput = create_input_element("Remarks", "Remarks_det", "Remarks_id");
    RemarksInput.maxLength = 100;
    let RemarksCell = $("<td>").append(RemarksInput);

    //Close
    let closeBtn = $("<button>").attr({ "type": "button", "class": "btn btn-danger", style: "font-family: auto;" }).append('<i class="bi bi-x-square"></i>');
    let closeBtnCell = $("<td>").append(closeBtn);


    let row = $("<tr>").attr("class", "text-center added-item").append(CompanyNameCell, TeamNameCell, PositionCell, RemarksCell, closeBtnCell);

    $('#ord_order_table_tbody_edit tr.add-item').before(row);


    (function ($) {

        LoadTeamOnCompanyAuto(CompanyNameInput, TeamNameInput, team_for_dropdown_Table);


        CompanyNameInput.onchange = function () {
            $(TeamNameInput).empty();
            LoadTeamOnCompanyAuto(CompanyNameInput, TeamNameInput, team_for_dropdown_Table);
        }

        try {
            load_data_select_items_for_edit(CompanyNameInput, TeamNameInput, PositionInput, RemarksInput, rowdata);
        }
        catch {

        }

        closeBtn.on("click", function (e) {
            e.preventDefault();
            if ($('#ord_order_table_tbody_edit tr.added-item').length <= 1) {
                iziToast.warning({
                    title: 'Warning!',
                    message: "You cannot delete this row.Please keep at least one row.",
                    position: 'bottomRight'
                });
                return;
            }
            row.remove();
        });

    })(jQuery);
}


function load_data_select_items_for_edit(CompanyNameInput, TeamNameInput, PositionInput, RemarksInput, rowdata) {

    //console.log(rowdata);

    CompanyNameInput.value = rowdata.CompanyId;
    var event = new Event('change');
    CompanyNameInput.dispatchEvent(event);

    TeamNameInput.value = rowdata.TeamId;

    PositionInput.value = rowdata.Position;

    RemarksInput.value = rowdata.Remarks;
}




$("#ls_rp_compit_filter_form").on('keyup keypress', function (e) {
    var keyCode = e.keyCode || e.which;
    if (keyCode == 13) {
        e.preventDefault();
        return false;
    }
})

$("#ls_filter_btn").on("click", function (e) {
    e.preventDefault();
    load_compititions_table(1);
});





$("#ls_edit_compit_modal_form").on("submit", function (e) {

    e.preventDefault();

    if ($("#ls_edit_compit_modal_form")[0].checkValidity() == false) {
        e.stopPropagation();
    }

    else {

        json =
        {
            OrganizerId: $("#ls_edit_compit_org").val(),
            Information: $("#ls_edit_EmpInfo_filter_info").val(),
            Remarks: $("#ls_edit_EmpInfo_filter_remarks").val(),
            CompitionActiveStatus: $("#ls_compit_edit_status").val(),
            Id: $("#ls_edit_compit_org").data("Id"),
            CompititionDetailses: getOrderQuantitiesArrEdit()
        };

        //console.log("jsonEdit", json);

        $.ajax({
            type: "POST",
            url: "/Compitition/EditCompitition",
            contentType: "application/json; charset-utf-8",
            data: JSON.stringify(json),


            success: function (resp) {
                if (resp.error) {
                    iziToast.error({
                        title: 'ERROR!',
                        message: resp.message,
                        position: 'bottomRight'
                    });
                }

                else {
                    $("#ls_edit_compit_modal").modal("hide");

                    iziToast.success({
                        title: 'Updated Successfully!',
                        message: resp.message,
                        position: 'bottomRight'
                    });

                    load_compititions_table();

                }
            },

            error: function (jqXHR, exception) {

                var msg = '';

                if (jqXHR.status == 0) {
                    msg = 'Not Connected.\nVerify Network.';
                }

                else if (jqXHR.status == 404) {
                    msg = 'Requested Page not FOUND. [ERROR:404]';
                }

                else if (jqXHR.status == 500) {
                    msg = 'Internal Server Error. [ERROR:500]';
                }

                else if (exception == 'parseerror') {
                    msg = 'Requested JSON parse failed.';
                }

                else if (exception == 'timeout') {
                    msg = 'Time Out Error.';
                }

                else if (exception == 'abort') {
                    msg = 'Ajax request aborted.';
                }

                else {
                    msg = 'Uncaught Error.\n + jqXHR.responseText';
                }

                iziToast.error({
                    title: 'error!',
                    message: msg,
                    position: 'bottomRight'
                });
            },

            beforeSend: function () {
                $("#ls_EmpInfo_loading_spinner").show();
            },

            complete: function () {
                $("#ls_EmpInfo_loading_spinner").hide();
            }
        });
    }
});


function getOrderQuantitiesArrEdit() {
    let OrderQuantitiesArr = [];

    $('#ord_order_table_tbody_edit tr.added-item').each(function () {

        let CompanyId = $(this).find(".CompanyName_id option:selected").val();
        let TeamId = $(this).find(".TeamName_id option:selected").val();
        let Position = $(this).find(".Position_id option:selected").val();
        let Remarks = $(this).find(".Remarks_id").val();

        {
            if (CompanyId !== "" || TeamId !== "" || Position !== "") {

                let obj = {

                    CompanyId: CompanyId,
                    TeamId: TeamId,
                    Position: Position,
                    Remarks: Remarks || null
                };
                OrderQuantitiesArr.push(obj);
            }
        }
    });

    return OrderQuantitiesArr;
}



$("#ls_delete_compit_modal_form").on("submit", function (e) {
    e.preventDefault();

    if ($("#ls_delete_compit_modal_form")[0].checkValidity() == false) {
        e.stopPropagation();
    }

    else {
        json = {
            id: $("#ls_delete_compit_id_hidden").data("Id"),
        };

        $.ajax({
            type: "POST",
            url: "/Compitition/DeleteCompitition",
            contentType: "application/json; charset-utf-8",
            data: JSON.stringify(json),

            success: function (resp) {
                if (resp.error) {
                    iziToast.error({
                        title: 'ERROR!',
                        message: resp.message,
                        position: 'bottomRight'
                    });
                }

                else {
                    $("#ls_delete_compit_modal").modal("hide");
                    iziToast.success({
                        title: 'Deleted!',
                        message: resp.message,
                        position: 'bottomRight'
                    });

                    load_compititions_table();
                }
            },

            error: function (jqXHR, exception) {
                var msg = '';

                if (jqXHR.status == 0) {
                    msg = 'Not Connected.\nVerify Network.';
                }

                else if (jqXHR.status == 404) {
                    msg = 'Requested Page not FOUND. [ERROR:404]';
                }

                else if (jqXHR.status == 500) {
                    msg = 'Internal Server Error. [ERROR:500]';
                }

                else if (exception == 'parseerror') {
                    msg = 'Requested JSON parse failed.';
                }

                else if (exception == 'timeout') {
                    msg = 'Time Out Error.';
                }

                else if (exception == 'abort') {
                    msg = 'Ajax request aborted.';
                }

                else {
                    msg = 'Uncaught Error.\n + jqXHR.responseText';
                }

                iziToast.error({
                    title: 'error!',
                    message: msg,
                    position: 'bottomRight'
                });
            },
            beforeSend: function () {
                $("#ls_compit_loading_spinner").show();
            },

            complete: function () {
                $("#ls_compit_loading_spinner").hide();
            }

        });
    }
});
