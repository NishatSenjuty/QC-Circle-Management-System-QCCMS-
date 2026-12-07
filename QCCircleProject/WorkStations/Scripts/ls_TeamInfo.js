

var GetTr = "";
let DetectFunction = 0;

$("#ls_team_loading_spinner").hide();

function open_employee_popup(isEdit) {
    var s = isEdit ? "_edit" : "";
    var modal = isEdit ? "#ls_edit_MachineList_modal" : "#ls_add_MachineList_modal";
    var companyId = $(isEdit ? "#ls_edit_team_Company" : "#ls_add_team_Company").val();
    var locationId = $(isEdit ? "#ls_edit_team_Location" : "#ls_add_team_Location").val();

    $(modal).modal("show");
    $(modal + "_form").trigger("reset").removeClass("was-validated");
    $("#ls_filter_MachineList_Company" + s).val(companyId);
    load_locations_by_company(companyId, ["ls_filter_Location_pop" + s], locationId);
}

load_company_for_dropdown();

function load_company_for_dropdown() {
    $.ajax({
        type: "POST",
        url: "/EmployeeInformations/ShowCompaniesAccordingToUserPermission",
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
                $("#ls_add_team_Company").empty();
                $("#ls_team_filter_company").empty();
                $("#ls_filter_MachineList_Company").empty();
                $("#ls_edit_team_Company").empty();
                $("#ls_filter_MachineList_Company_edit").empty();


                $("#ls_add_team_Company").append('<option value="">Select Company</option>');
                $("#ls_team_filter_company").append('<option value="">Select Company</option>');
                $("#ls_filter_MachineList_Company").append('<option value="">Select Company</option>');
                $("#ls_edit_team_Company").append('<option value="">Select Company</option>');
                $("#ls_filter_MachineList_Company_edit").append('<option value="">Select Company</option>');


                $.each(resp.data, function (index, value) {
                    $("#ls_team_filter_company").append('<option value="' + value.Id + '">' + value.CompanyName + '</option>');
                    $("#ls_add_team_Company").append('<option value="' + value.Id + '">' + value.CompanyName + '</option>');
                    $("#ls_filter_MachineList_Company").append('<option value="' + value.Id + '">' + value.CompanyName + '</option>');
                    $("#ls_edit_team_Company").append('<option value="' + value.Id + '">' + value.CompanyName + '</option>');
                    $("#ls_filter_MachineList_Company_edit").append('<option value="' + value.Id + '">' + value.CompanyName + '</option>');

                });

                $("#ls_add_team_Company").change();
                $("#ls_team_filter_company").change();
                $("#ls_filter_MachineList_Company").change();
                $("#ls_edit_team_Company").change();
                $("#ls_filter_MachineList_Company_edit").change();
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


function load_locations_by_company(companyId, targetIds, preselectValue) {
    if (!companyId || parseInt(companyId, 10) <= 0) {
        $.each(targetIds, function (i, id) {
            $("#" + id).empty().append('<option value="-1">Select Location</option>');
        });
        return;
    }

    $.ajax({
        type: "POST",
        url: "/EmployeeInformations/GetLocationsByCompany",  
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({ companyId: parseInt(companyId, 10) }),
        success: function (resp) {
            if (resp.error) return;

            $.each(targetIds, function (i, id) {
                var $sel = $("#" + id);
                $sel.empty().append('<option value="-1">Select Location</option>');
                $.each(resp.data, function (idx, v) {
                    $sel.append('<option value="' + v.Id + '">' + v.LocationName + '</option>');
                });
                if (preselectValue) $sel.val(preselectValue);
            });
        }
    });
}


$("#ls_team_filter_company").on("change", function () {
    load_locations_by_company($(this).val(), ["ls_team_filter_Location"]);
});

$("#ls_add_team_Company").on("change", function () {
    load_locations_by_company($(this).val(), ["ls_add_team_Location"]);
});

$("#ls_edit_team_Company").on("change", function () {
    load_locations_by_company($(this).val(), ["ls_edit_team_Location"]);
});


//DropDown for Designation

load_Designation_for_dropdown();

function load_Designation_for_dropdown() {
    $.ajax({
        type: "POST",
        url: "/Designations/ShowDesignationsForDropDownInEmpInfo",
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

                $("#ls_filter_Designation_pop").empty();
                $("#ls_filter_Designation_pop_edit").empty();

                $("#ls_filter_Designation_pop").append('<option value="">Select Designation</option>');
                $("#ls_filter_Designation_pop_edit").append('<option value="">Select Designation</option>');

                $.each(resp.data, function (index, value) {
                    $("#ls_filter_Designation_pop").append('<option value="' + value.Id + '">' + value.DesignationName + '</option>');
                    $("#ls_filter_Designation_pop_edit").append('<option value="' + value.Id + '">' + value.DesignationName + '</option>');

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

//DropDown for Departments

load_Departments_for_dropdown();

function load_Departments_for_dropdown() {
    $.ajax({
        type: "POST",
        url: "/Departments/ShowDepartmentsForDropDownInEmpInfo",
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
                $("#ls_filter_Dept_pop").empty();
                $("#ls_filter_Dept_pop_edit").empty();

                $("#ls_filter_Dept_pop").append('<option value="">Select Department</option>');
                $("#ls_filter_Dept_pop_edit").append('<option value="">Select Department</option>');

                $.each(resp.data, function (index, value) {
                    $("#ls_filter_Dept_pop").append('<option value="' + value.Id + '">' + value.Name + '</option>');
                    $("#ls_filter_Dept_pop_edit").append('<option value="' + value.Id + '">' + value.Name + '</option>');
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

        beforeSend: function () {
            $("#ls_add_EmpInfo_department").attr("disabled", false);
            $("#ls_edit_EmpInfo_department").attr("disabled", false);

        },

        complete: function () {

            $("#ls_add_EmpInfo_department").attr("disabled", false);
            $("#ls_edit_EmpInfo_department").attr("disabled", false);
        }
    });
}


$("#ls_team_filter_company").on("change", function () {
    load_team_Company_for_dropdown();
});

$("#ls_filter_MachineList_Company").on("change", function () {
    load_locations_by_company($(this).val(), ["ls_filter_Location_pop"]);
});

$("#ls_filter_MachineList_Company_edit").on("change", function () {
    load_locations_by_company($(this).val(), ["ls_filter_Location_pop_edit"]);
});

function load_team_Company_for_dropdown() {

        $("#ls_team_filter_teamName").empty().append('<option value="-1">Select Team</option>');
    
        var companyId = $("#ls_team_filter_company").val();
        if (!companyId || companyId === "-1") {
            return;
        }

    json = {

        CompanyId: $("#ls_team_filter_company").val() || -1,
        CompanyId: companyId
    };

    //console.log("testjson", json);

    $.ajax({
        type: "POST",
        url: "/Project/ShowTeamOnCompany",
        data: JSON.stringify(json),
        contentType: "application/json; charset-utf-8",

        beforeSend: function () {
            $("#ls_team_loading_spinner").show();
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

            var teamDropdown = $("#ls_team_filter_teamName");
            $.each(resp.data, function (index, team) {
                teamDropdown.append($('<option>', {
                    value: team.TeamId,
                    text: team.TeamName
                }));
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

        complete: function () {
            $("#ls_team_loading_spinner").hide();
        }
    });
}

//ADD

$("#ls_add_team_btn").on("click", function () {
    $("#ls_add_EmpForTeam_modal").modal("show");
    $("#ls_add_EmpForTeam_modal_form").trigger("reset");
    $("#ls_add_EmpForTeam_modal_form").removeClass('was-validated');
    $("#ord_order_table_tbody tr.added-item").remove();
    $("#ls_add_team_Company").change();
});

//Add - Pop Up

$("#ls_add_project_meh").on("dblclick", function (e) {
    e.preventDefault();

    DetectFunction = 0;
    open_employee_popup(false);
    //GetTr = row;
    // $("#ls_add_MachineList_modal").modal("show");
    // $("#ls_add_MachineList_modal_form").trigger("reset");
    // $("#ls_add_MachineList_modal_form").removeClass('was-validated');

});

$("#ls_MachineEntry_filter_Machine_No_pop").on('keyup keypress', function (e) {
    var keyCode = e.keyCode || e.which;
    if (keyCode == 13) {
        load_employee_table(1);
        e.preventDefault();
        return false;
    }
});

$("#ls_filter_btn1").on("click", function (e) {
    e.preventDefault();
    load_employee_table(1);
});

function load_employee_table() {

    json = {

        CompanyId: $("#ls_filter_MachineList_Company").val() || -1,
        LocationId: $("#ls_filter_Location_pop").val() || -1,
        DepartmentId: $("#ls_filter_Dept_pop").val() || -1,
        DesignationId: $("#ls_filter_Designation_pop").val() || -1,
        EmployeeId: $("#ls_filter_EmpId_pop").val(),
        Name: $("#ls_filter_EmpName_pop").val()
    };

    //console.log("parameter",json);

    $.ajax({
        type: "POST",
        url: "/Team/ShowTeamForEmployee",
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
                //console.log("EmpList", resp);
                show_employee_list(resp);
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


let GetMachineNoFromPopUp = "";

function show_employee_list(resp) {

    $("#ls_MachineList_table_tbody").empty();

    if (resp.data.length <= 0) {
        iziToast.warning({
            title: 'Warning!',
            message: "Data Not Available",
            position: 'bottomRight'
        });
        return;
    }

    var sl = 0;

    $.each(resp.data, function (index, value) {
        // console.log("testtttttt", resp.data);

        var slnocell = $("<td>").attr("scope", "row").append(sl += 1);

        var EmpId = $("<td>").append(value.EmployeeId);
        var empName = $("<td>").append(value.Name);
        var company = $("<td>").append(value.CompanyName);
        var deptName = $("<td>").append(value.Departmentname);
        var designationName = $("<td>").append(value.DesignationName);

        let sectName1 = value.SectionName;

        if (sectName1 == null) {
            sectName1 = "N/A";
        }
        else {
            sectName1 = value.SectionName;
        }

        var sectionName = $("<td>").append(sectName1);

        let Gender1 = value.Gender;

        if (Gender1 == 1) {
            Gender1 = "Male";
        }
        else if (Gender1 == 2) {
            Gender1 = "Female";
        }
        else if (Gender1 == 3) {
            Gender1 = "Others";
        }
        else {
            Gender1 = "N/A";
        }
        var gender = $("<td>").append(Gender1);

        var Email = $("<td>").append(value.Email);

        var contactno = $("<td>").append(value.ContactNo);

        var iconcell = $("<td>");
        var icondiv = $("<div>").attr("class", "d-flex justify-content-center").appendTo(iconcell);
        var selecticon = $("<i>").attr({
            "class": "bi-hand-index btn icon btn-primary rounded-circle shadow",
            "style": "font-size: 12px; cursor: pointer; border: 2px solid white;",
            "title": "Select Requisition"
        }).appendTo(icondiv);

        let row = $("<tr>").attr("class", "text-center").append(iconcell, slnocell, EmpId, empName, company, deptName, designationName,
            sectionName, gender, Email, contactno).appendTo("#ls_MachineList_table_tbody");

        selecticon.on("click", function (e) {
            e.preventDefault();

            //row.attr("style", "background: #ffcacf;");


            var MachineSelect = 0;
            var sMachineNo = value.EmployeeId;
            var selectedEmployee = resp.data[index];
            var isDuplicate = false;


            $('#ord_order_table_tbody tr.added-item').each(function () {
                let machineNoIdDet = $(this).find(".EmployeeId_id").val();
                //console.log("machineNoIdDet", machineNoIdDet);

                if (machineNoIdDet == sMachineNo) {

                    MachineSelect = 1;
                    isDuplicate = true;

                    iziToast.warning({
                        title: 'Warning!',
                        message: "This employee is already selected.",
                        position: 'bottomRight'
                    });

                    return false;
                }
            });


            if (!isDuplicate) {

                if ((DetectFunction == 0) && (MachineSelect == 0)) {
                    create_order_item_row_for_add();
                }

                GetMachineNoFromPopUp = value.EmployeeId;

                try {

                    //alert();
                    //console.log("&&", GetTr);

                    $(GetTr).find('input:eq(0)').val(selectedEmployee.CompanyName);
                    $(GetTr).find('input:eq(0)').attr('disabled', true);

                    $(GetTr).find('input:eq(1)').val(GetMachineNoFromPopUp).change();
                    $(GetTr).find('input:eq(1)').val(selectedEmployee.EmployeeId);
                    $(GetTr).find('input:eq(1)').attr('disabled', true);

                    $(GetTr).find('input:eq(2)').val(selectedEmployee.Name);
                    $(GetTr).find('input:eq(2)').attr('disabled', true);

                    $(GetTr).find('input:eq(3)').val(selectedEmployee.Departmentname);
                    $(GetTr).find('input:eq(3)').attr('disabled', true);

                    $(GetTr).find('input:eq(4)').val(selectedEmployee.DesignationName);
                    $(GetTr).find('input:eq(4)').attr('disabled', true);

                    $(GetTr).find('input:eq(5)').val(selectedEmployee.SectionName || "");
                    $(GetTr).find('input:eq(5)').attr('disabled', true);

                    let Gender1 = selectedEmployee.Gender;

                    if (Gender1 == 1) {
                        Gender1 = "Male";
                    }
                    else if (Gender1 == 2) {
                        Gender1 = "Female";
                    }
                    else if (Gender1 == 3) {
                        Gender1 = "Others";
                    }
                    else {
                        Gender1 = "N/A";
                    }

                    $(GetTr).find('input:eq(6)').val(Gender1 || "");
                    $(GetTr).find('input:eq(6)').attr('disabled', true);

                    $(GetTr).find('input:eq(7)').val(selectedEmployee.Email);
                    $(GetTr).find('input:eq(7)').attr('disabled', true);

                    $(GetTr).find('input:eq(8)').val(selectedEmployee.ContactNo);
                    $(GetTr).find('input:eq(8)').attr('disabled', true);
                }
                catch
                {
                }

                refresh_employee_popup_colors();
                if (DetectFunction == 1) {
                    DetectFunction = 0;
                    $("#ls_add_MachineList_modal").modal("hide");
                }
            }

        });
    });
    refresh_employee_popup_colors();
}



$("#add_item_btn").on("click", function (e) {

    create_order_item_row_for_add();
});



function create_order_item_row_for_add() {

    //CompanyName
    let CompanyNameInput = create_input_element("CompanyName", "CompanyName_det", "CompanyName_id");
    let CompanyNameCell = $("<td>").append(CompanyNameInput);

    //EmployeeId
    let EmployeeIdInput = create_input_element("EmployeeId", "EmployeeId_det", "EmployeeId_id");
    let EmployeeIdCell = $("<td>").append(EmployeeIdInput);

    //EmployeeName
    let EmpNameInput = create_input_element("EmpName", "EmpName_det", "EmpName_id");
    let EmpNameCell = $("<td>").append(EmpNameInput);

    //Department
    let DeptInput = create_input_element("Dept", "Dept_det", "Dept_id");
    let DeptCell = $("<td>").append(DeptInput);

    //Designation
    let DesignationInput = create_input_element("Designation", "Designation_det", "Designation_id");
    let DesignationCell = $("<td>").append(DesignationInput);

    //SectionName
    let SectionInput = create_input_element("SectionName", "Section_det", "Section_id");
    let SectionCell = $("<td>").append(SectionInput);

    //Gender
    let GenderInput = create_input_element("Gender", "Gender_det", "Gender_id");
    let GenderCell = $("<td>").append(GenderInput);

    //Email
    let EmailInput = create_input_element("Email", "Email_det", "Email_id");
    let EmailCell = $("<td>").append(EmailInput);

    //Contact No
    let ContactNoInput = create_input_element("ContactNo", "ContactNo_det", "ContactNo_id");
    let ContactNoCell = $("<td>").append(ContactNoInput);

    //Active Status
    let statusInput = create_select_item("Status", "status_det", "status_id");
    var option = document.createElement('option');
    option.value = "1";
    option.innerHTML = "Active";
    statusInput.appendChild(option);
    var option1 = document.createElement('option');
    option1.value = "0";
    option1.innerHTML = "InActive";
    statusInput.appendChild(option1);
    var statusCell = $("<td>").append(statusInput);

    let closeBtn = $("<button>").attr({ "type": "button", "class": "btn btn-danger", style: "font-family: auto;" }).append('<i class="bi bi-x-square"></i>');
    let closeBtnCell = $("<td>").append(closeBtn);

    var row = $("<tr>").attr("class", "text-center added-item").append(CompanyNameCell, EmployeeIdCell, EmpNameCell, DeptCell,
        DesignationCell, SectionCell, GenderCell, EmailCell, ContactNoCell, statusCell, closeBtnCell);

    $('#ord_order_table_tbody tr.add-item').before(row);


    (function ($) {

        DetectFunction = 0;
        GetTr = row;

        EmployeeIdInput.ondblclick = function (e) {
            e.preventDefault();
            // $("#ls_add_MachineList_modal").modal("show");
            // $("#ls_add_MachineList_modal_form").trigger("reset");
            // $("#ls_add_MachineList_modal_form").removeClass('was-validated');
            open_employee_popup(false);

            DetectFunction = 1;
            GetTr = row;
        };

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
            refresh_employee_popup_colors();
        });
    })(jQuery);
    // refresh_employee_popup_colors();
}

function create_input_element(placeholderText, inputName, inputClassId) {

    let input = document.createElement("input");
    input.name = inputName;
    input.className = "qtybri form-control form-control-sm " + inputClassId;

    input.placeholder = placeholderText;

    //input.style.width = "80px";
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


$("#ls_add_EmpForTeam_modal_form").on("submit", function (e) {
    e.preventDefault();

        var teamName = $.trim($("#ls_team_add_name").val());
        if (teamName === "") {
                iziToast.warning({ title: 'Warning!', message: "Team Name is required.", position: 'bottomRight' });
                $("#ls_team_add_name").focus();
               return;
            }

    json = {

        CompanyId: $("#ls_add_team_Company").val() || -1,
        LocationId: $("#ls_add_team_Location").val() || -1,
        TeamName: $("#ls_team_add_name").val(),
        TeamName: teamName,
        TeamActiveStatus: $("#ls_add_team_status").val(),
        Remarks: $("#ls_team_add_remarks").val(),
        TeamDetailses: getOrderQuantitiesArr()
    };

    //console.log("*",json);

    $.ajax({
        url: '/Team/AddTeam',
        type: "POST",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify(json),
        beforeSend: function () {
            $("#ls_team_loading_spinner").show();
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

                iziToast.success({
                    title: 'Saved Successfully!',
                    message: resp.message,
                    position: 'bottomRight',
                });

                setTimeout(function () {
                    location.reload();
                }, 2500);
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
            $("#ls_team_loading_spinner").hide();
        }

    });
});


function getOrderQuantitiesArr() {
    let OrderQuantitiesArr = [];

    $('#ord_order_table_tbody tr.added-item').each(function () {

        let EmpIdDet = $(this).find(".EmployeeId_id").val();
        let EmpActiveStatusDet = $(this).find(".status_id").val();

        let obj = {
            EmployeeId: EmpIdDet,
            TeamEmpActiveStatus: EmpActiveStatusDet

        }
        OrderQuantitiesArr.push(obj);
    });
    //console.log("ordersdet", OrderQuantitiesArr);
    return OrderQuantitiesArr;
}


//Load Team View

$("#ls_team_filter_form").on('keyup keypress', function (e) {
    var keyCode = e.keyCode || e.which;
    if (keyCode == 13) {
        e.preventDefault();
        return false;
    }
})

$("#ls_filter_btn").on("click", function (e) {
    e.preventDefault();
    load_teams_table(1);
});


setTimeout(function () {
    load_teams_table(1);
}, 1500);

function load_teams_table() {

    json = {

        CompanyId: $("#ls_team_filter_company").val() || -1,
        LocationId: $("#ls_team_filter_Location").val() || -1,
        TeamId: $("#ls_team_filter_teamName").val() || -1,
        TeamActiveStatus: $("#ls_team_filter_status").val(),
        EmployeeId: $("#ls_team_filter_empId").val(),

    };

    //console.log("testjson", json);

    $.ajax({
        type: "POST",
        url: "/Team/ShowTeam",
        data: JSON.stringify(json),
        contentType: "application/json; charset-utf-8",

        beforeSend: function () {
            $("#ls_team_loading_spinner").show();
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
                show_teams_list(resp);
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
            $("#ls_team_loading_spinner").hide();
        }
    });
}


var groupBy = function (xs, key) {
    return xs.reduce(function (rv, x) {
        (rv[x[key]] = rv[x[key]] || []).push(x);
        // console.log("rv", rv);
        return rv;
    }, {});
};


function show_teams_list(resp) {

    $("#team_table_tbody").empty();

    if (resp.data.length <= 0) {
        iziToast.warning({
            title: 'Warning!',
            message: "Data Not Available",
            position: 'bottomRight'
        });
    }

    var sl = 0;

    $.each(resp.data, function (index, value) {

        //console.log(value);

        var slnocell = $("<td>").attr("scope", "row").append(sl += 1);
        var companyName = $("<td>").append(value.CompanyName);
        var locationName = $("<td>").append(value.LocationName);
        var teamName = $("<td>").append(value.TeamName);
        

        var TeamMember = $("<td>");
        $("<a>").attr({
            "class": "btn btn-secondary m-2",
            "data-bs-toggle": "collapse",
            "href": "#COLP" + index,
            "role": "button",
            "aria-expanded": "false",
            "aria-controls": "COLP" + index
        }).append('Member List <i class="bi bi-arrows-expand"></i>').appendTo(TeamMember);

        var _collapse = $("<div>").attr({
            "class": "collapse",
            "id": "COLP" + index
        }).appendTo(TeamMember);

       $.each(value.totissue, function (i, per) {
            if (!per || !per.EmployeeId) return;
            var memberInfo = [per.EmployeeId, per.Name, per.DesignationName, per.ContactNo]
                    .filter(function (x) { return x; })
                .join(' - ');
            _collapse.append($("<div>").attr("class", "badge bg-info m-1").text(memberInfo));
        });


        var Remarks = $("<td>").append(value.Remarks);


        var iconcell = $("<td>");
        var icondiv = $("<div>").attr("class", "d-flex justify-content-center").appendTo(iconcell);

        var editicon = $("<i>").attr({
            "class": "e-btn bi-pen-fill text-white bg-warning rounded-circle shadow",
            "style": "font-size: 18px; padding:10px; cursor: pointer; border: 2px solid white;",
            "title": "Edit"
        }).appendTo(icondiv);

        var deleteicon = $("<i>").attr({
            "class": "e-btn bi-trash-fill text-white bg-danger rounded-circle shadow",
            "style": "font-size: 18px; padding:10px; cursor: pointer; border: 2px solid white;",
            "title": "Delete"
        }).appendTo(icondiv);


        let row = $("<tr>").attr("class", "text-center").append(slnocell, companyName, locationName, teamName, TeamMember, Remarks,
            iconcell).appendTo("#team_table_tbody");


        (function ($) {
            editicon.on("click", function (e) {
                e.preventDefault();

                //console.log("data_singular", value);

                $("#ord_order_table_tbody_edit tr.added-item").remove();

                $("#ls_edit_EmpForTeam_modal").modal("show");

                $("#ls_edit_team_status").data("remId", value.Id);
                $("#ls_edit_team_Company").val(value.CompanyId);
                load_locations_by_company(value.CompanyId, ["ls_edit_team_Location"], value.LocationId);
                $("#ls_team_edit_name").val(value.TeamName);
                $("#ls_edit_team_status").val(value.TeamActiveStatus);
                $("#ls_team_edit_remarks").val(value.Remarks);


                var MachineSelect = 0;
                var sMachineNo = value.EmployeeId;
                var isDuplicate = false;

                $('#ord_order_table_tbody_edit tr.added-item').each(function () {
                    let machineNoIdDet = $(this).find(".EmployeeId_id").val();
                    //console.log("machineNoIdDet", machineNoIdDet);

                    if (machineNoIdDet == sMachineNo) {

                        MachineSelect = 1;
                        isDuplicate = true;

                        iziToast.warning({
                            title: 'Warning!',
                            message: "This employee is already selected.",
                            position: 'bottomRight'
                        });
                        return false;
                    }
                });


                if (!isDuplicate) {

                    $.each(value.totissue, async function (index, _value) {
                        create_order_item_row_for_edit(_value);
                    });
                }


            });

            deleteicon.on("click", function (e) {
                e.preventDefault();

              //console.log("projectdetect", value.projectdetect);

                try {
                    if (value.projectdetect && value.projectdetect.Id !== 0 && value.projectdetect.ProjectActiveStatus !== 2) {
                        iziToast.error({
                            title: 'Warning!',
                            message: "A project is already allocated with the team. Deletion is not allowed.",
                            position: 'bottomRight'
                        });
                        return;
                    }
                }
                catch {

                }
                $("#ls_delete_team_reason").val("");
                    $("#ls_delete_project_modal").modal("show");
                    $("#ls_delete_project_id_hidden").data("Id", value.Id);

            });


        })(jQuery);
    });
}

$("#add_item_btn_edit").on("click", function (e) {
    create_order_item_row_for_add_edit();
});


function refresh_employee_popup_colors() {
    $('#ls_MachineList_table_tbody tr').each(function () {
        var $row = $(this);
        var empId = $row.find("td:eq(2)").text().trim();

        var isSelected = false;
        $('#ord_order_table_tbody tr.added-item').each(function () {
            if ($(this).find(".EmployeeId_id").val() === empId) {
                isSelected = true;
                return false;
            }
        });

        $row.children("td").css("background-color", isSelected ? "#ffcacf" : "");
    });

    $('#ls_MachineList_table_tbody_edit tr').each(function () {
        var $row = $(this);
        var empId = $row.find("td:eq(2)").text().trim();

        var isSelected = false;
        $('#ord_order_table_tbody_edit tr.added-item').each(function () {
            if ($(this).find(".EmployeeId_id").val() === empId) {
                isSelected = true;
                return false;
            }
        });

        $row.children("td").css("background-color", isSelected ? "#ffcacf" : "");
    });
}


function create_order_item_row_for_edit(rowdata) {

    //CompanyName
    let CompanyNameInput = create_input_element("CompanyName", "CompanyName_det", "CompanyName_id");
    CompanyNameInput.disabled = true;
    let CompanyNameCell = $("<td>").append(CompanyNameInput);

    //EmployeeId
    let EmployeeIdInput = create_input_element("EmployeeId", "EmployeeId_det", "EmployeeId_id");
    EmployeeIdInput.disabled = true;
    let EmployeeIdCell = $("<td>").append(EmployeeIdInput);

    //EmployeeName
    let EmpNameInput = create_input_element("EmpName", "EmpName_det", "EmpName_id");
    EmpNameInput.disabled = true;
    let EmpNameCell = $("<td>").append(EmpNameInput);

    //Department
    let DeptInput = create_input_element("Dept", "Dept_det", "Dept_id");
    DeptInput.disabled = true;
    let DeptCell = $("<td>").append(DeptInput);

    //Designation
    let DesignationInput = create_input_element("Designation", "Designation_det", "Designation_id");
    DesignationInput.disabled = true;
    let DesignationCell = $("<td>").append(DesignationInput);

    //SectionName
    let SectionInput = create_input_element("SectionName", "Section_det", "Section_id");
    SectionInput.disabled = true;
    let SectionCell = $("<td>").append(SectionInput);

    //Gender
    let GenderInput = create_input_element("Gender", "Gender_det", "Gender_id");
    GenderInput.disabled = true;
    let GenderCell = $("<td>").append(GenderInput);

    //Email
    let EmailInput = create_input_element("Email", "Email_det", "Email_id");
    EmailInput.disabled = true;
    let EmailCell = $("<td>").append(EmailInput);

    //Contact No
    let ContactNoInput = create_input_element("ContactNo", "ContactNo_det", "ContactNo_id");
    ContactNoInput.disabled = true;
    let ContactNoCell = $("<td>").append(ContactNoInput);

    //Active Status
    let statusInput = create_select_item("Status", "status_det", "status_id");
    var option = document.createElement('option');
    option.value = "1";
    option.innerHTML = "Active";
    statusInput.appendChild(option);
    var option1 = document.createElement('option');
    option1.value = "0";
    option1.innerHTML = "InActive";
    statusInput.appendChild(option1);
    var statusCell = $("<td>").append(statusInput);

    let closeBtn = $("<button>").attr({ "type": "button", "class": "btn btn-danger", style: "font-family: auto;" }).append('<i class="bi bi-x-square"></i>');
    let closeBtnCell = $("<td>").append(closeBtn);

    var row = $("<tr>").attr("class", "text-center added-item").append(CompanyNameCell, EmployeeIdCell, EmpNameCell, DeptCell,
        DesignationCell, SectionCell, GenderCell, EmailCell, ContactNoCell, statusCell, closeBtnCell);


    //$('#ord_order_table_tbody_edit').prepend(row);
    $('#ord_order_table_tbody_edit tr.add-item').before(row);


    (function ($) {

        GetTr = row;
        DetectFunction = 0;

        EmployeeIdInput.ondblclick = function (e) {
            e.preventDefault();
            // $("#ls_edit_MachineList_modal").modal("show");
            // $("#ls_edit_MachineList_modal_form").trigger("reset");
            // $("#ls_edit_MachineList_modal_form").removeClass('was-validated');
            open_employee_popup(true);
            DetectFunction = 1;
            GetTr = row;
        };


        load_data_select_items_for_edit(CompanyNameInput, EmployeeIdInput, EmpNameInput, DeptInput, DesignationInput, SectionInput,
            GenderInput, EmailInput, ContactNoInput, statusInput, rowdata);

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
            refresh_employee_popup_colors();
        });

    })(jQuery);
}


function load_data_select_items_for_edit(CompanyNameInput, EmployeeIdInput, EmpNameInput, DeptInput, DesignationInput, SectionInput,
    GenderInput, EmailInput, ContactNoInput, statusInput, rowdata) {

    //console.log("K", rowdata);

    CompanyNameInput.value = rowdata.CompanyName;
    EmployeeIdInput.value = rowdata.EmployeeId;
    EmpNameInput.value = rowdata.Name;
    DeptInput.value = rowdata.DepartmentName;
    DesignationInput.value = rowdata.DesignationName;
    SectionInput.value = rowdata.SectionName;

    let Gender1 = rowdata.Gender;

    if (Gender1 == 1) {
        Gender1 = "Male";
    }
    else if (Gender1 == 2) {
        Gender1 = "Female";
    }
    else if (Gender1 == 3) {
        Gender1 = "Others";
    }
    else {
        Gender1 = "N/A";
    }

    GenderInput.value = Gender1;
    EmailInput.value = rowdata.Email;
    ContactNoInput.value = rowdata.ContactNo;
    statusInput.value = rowdata.TeamEmpActiveStatus;
}


$("#ls_edit_project_meh").on("dblclick", function (e) {
    e.preventDefault();

    DetectFunction = 0;
    //GetTr = row;
    // $("#ls_edit_MachineList_modal").modal("show");
    // $("#ls_edit_MachineList_modal_form").trigger("reset");
    // $("#ls_edit_MachineList_modal_form").removeClass('was-validated');
    open_employee_popup(true);

});


//Edit

$("#ls_filter_btn1_edit").on("click", function (e) {
    e.preventDefault();
    load_employee_table1(1);
});

function load_employee_table1() {

    json = {

        CompanyId: $("#ls_filter_MachineList_Company_edit").val() || -1,
        LocationId: $("#ls_filter_Location_pop_edit").val() || -1,
        DepartmentId: $("#ls_filter_Dept_pop_edit").val() || -1,
        DesignationId: $("#ls_filter_Designation_pop_edit").val() || -1,
        EmployeeId: $("#ls_filter_EmpId_pop_edit").val(),
        Name: $("#ls_filter_EmpName_pop_edit").val()
    };

    //console.log("parameter",json);

    $.ajax({
        type: "POST",
        url: "/Team/ShowTeamForEmployee",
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
                //console.log("EmpList", resp);
                show_employee_list_edit(resp);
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

function show_employee_list_edit(resp) {

    $("#ls_MachineList_table_tbody_edit").empty();

    if (resp.data.length <= 0) {
        iziToast.warning({
            title: 'Warning!',
            message: "Data Not Available",
            position: 'bottomRight'
        });
        return;
    }

    var sl = 0;

    $.each(resp.data, function (index, value) {
        // console.log("testtttttt", resp.data);

        var slnocell = $("<td>").attr("scope", "row").append(sl += 1);

        var EmpId = $("<td>").append(value.EmployeeId);
        var empName = $("<td>").append(value.Name);
        var company = $("<td>").append(value.CompanyName);
        var deptName = $("<td>").append(value.Departmentname);
        var designationName = $("<td>").append(value.DesignationName);

        let sectName1 = value.SectionName;

        if (sectName1 == null) {
            sectName1 = "N/A";
        }
        else {
            sectName1 = value.SectionName;
        }

        var sectionName = $("<td>").append(sectName1);

        let Gender1 = value.Gender;

        if (Gender1 == 1) {
            Gender1 = "Male";
        }
        else if (Gender1 == 2) {
            Gender1 = "Female";
        }
        else if (Gender1 == 3) {
            Gender1 = "Others";
        }
        else {
            Gender1 = "N/A";
        }
        var gender = $("<td>").append(Gender1);

        var Email = $("<td>").append(value.Email);

        var contactno = $("<td>").append(value.ContactNo);

        var iconcell = $("<td>");
        var icondiv = $("<div>").attr("class", "d-flex justify-content-center").appendTo(iconcell);
        var selecticon = $("<i>").attr({
            "class": "bi-hand-index btn icon btn-primary rounded-circle shadow",
            "style": "font-size: 12px; cursor: pointer; border: 2px solid white;",
            "title": "Select Requisition"
        }).appendTo(icondiv);

        let row = $("<tr>").attr("class", "text-center").append(iconcell, slnocell, EmpId, empName, company, deptName,
            designationName, sectionName, gender, Email, contactno).appendTo("#ls_MachineList_table_tbody_edit");


        // var sMachineNo1 = value.EmployeeId;

        // $('#ord_order_table_tbody_edit tr.added-item').each(function () {
        //         let machineNoIdDet = $(this).find(".EmployeeId_id").val();

        //     if (machineNoIdDet == sMachineNo1) {
        //             row.attr("style", "background: #ffcacf;");
        //         }
        //     });


        selecticon.on("click", function (e) {

            //row.attr("style", "background: #ffcacf;");

            //alert();

            e.preventDefault();

            var MachineSelect = 0;
            var sMachineNo = value.EmployeeId;
            var selectedEmployee = resp.data[index];
            var isDuplicate = false;


            $('#ord_order_table_tbody_edit tr.added-item').each(function () {
                let machineNoIdDet = $(this).find(".EmployeeId_id").val();
                //console.log("machineNoIdDet", machineNoIdDet);

                if (machineNoIdDet == sMachineNo) {

                    MachineSelect = 1;
                    isDuplicate = true;

                    iziToast.warning({
                        title: 'Warning!',
                        message: "This employee is already selected.",
                        position: 'bottomRight'
                    });
                    return false;
                }
            });


            if (!isDuplicate) {



                if ((DetectFunction == 0) && (MachineSelect == 0)) {

                    //create_order_item_row_for_edit();

                    create_order_item_row_for_add_edit();
                }

                GetMachineNoFromPopUp = value.EmployeeId;

                try {

                    //alert();
                    //console.log("GetTr", GetTr);
                    //console.log("&&", GetMachineNoFromPopUp);


                    $(GetTr).find('input:eq(0)').val(selectedEmployee.CompanyName);
                    $(GetTr).find('input:eq(0)').attr('disabled', true);

                    $(GetTr).find('input:eq(1)').val(GetMachineNoFromPopUp).change();
                    $(GetTr).find('input:eq(1)').val(selectedEmployee.EmployeeId);
                    $(GetTr).find('input:eq(1)').attr('disabled', true);

                    $(GetTr).find('input:eq(2)').val(selectedEmployee.Name);
                    $(GetTr).find('input:eq(2)').attr('disabled', true);

                    $(GetTr).find('input:eq(3)').val(selectedEmployee.Departmentname);
                    $(GetTr).find('input:eq(3)').attr('disabled', true);

                    $(GetTr).find('input:eq(4)').val(selectedEmployee.DesignationName);
                    $(GetTr).find('input:eq(4)').attr('disabled', true);

                    $(GetTr).find('input:eq(5)').val(selectedEmployee.SectionName || "");
                    $(GetTr).find('input:eq(5)').attr('disabled', true);


                    let Gender1 = selectedEmployee.Gender;

                    if (Gender1 == 1) {
                        Gender1 = "Male";
                    }
                    else if (Gender1 == 2) {
                        Gender1 = "Female";
                    }
                    else if (Gender1 == 3) {
                        Gender1 = "Others";
                    }
                    else {
                        Gender1 = "N/A";
                    }

                    //GenderInput.value = Gender1;

                    $(GetTr).find('input:eq(6)').val(Gender1 || "");
                    $(GetTr).find('input:eq(6)').attr('disabled', true);

                    $(GetTr).find('input:eq(7)').val(selectedEmployee.Email);
                    $(GetTr).find('input:eq(7)').attr('disabled', true);

                    $(GetTr).find('input:eq(8)').val(selectedEmployee.ContactNo);
                    $(GetTr).find('input:eq(8)').attr('disabled', true);
                }
                catch
                {
                }
                refresh_employee_popup_colors();
                                if (DetectFunction == 1) {
                                       DetectFunction = 0;
                                       $("#ls_edit_MachineList_modal").modal("hide");
                                    }
            }

        });
    });
    refresh_employee_popup_colors();
}


    function create_order_item_row_for_add_edit() {


        //CompanyName
        let CompanyNameInput = create_input_element("CompanyName", "CompanyName_det", "CompanyName_id");
        let CompanyNameCell = $("<td>").append(CompanyNameInput);

        //EmployeeId
        let EmployeeIdInput = create_input_element("EmployeeId", "EmployeeId_det", "EmployeeId_id");
        let EmployeeIdCell = $("<td>").append(EmployeeIdInput);

        //EmployeeName
        let EmpNameInput = create_input_element("EmpName", "EmpName_det", "EmpName_id");
        let EmpNameCell = $("<td>").append(EmpNameInput);

        //Department
        let DeptInput = create_input_element("Dept", "Dept_det", "Dept_id");
        let DeptCell = $("<td>").append(DeptInput);

        //Designation
        let DesignationInput = create_input_element("Designation", "Designation_det", "Designation_id");
        let DesignationCell = $("<td>").append(DesignationInput);

        //SectionName
        let SectionInput = create_input_element("SectionName", "Section_det", "Section_id");
        let SectionCell = $("<td>").append(SectionInput);

        //Gender
        let GenderInput = create_input_element("Gender", "Gender_det", "Gender_id");
        let GenderCell = $("<td>").append(GenderInput);

        //Email
        let EmailInput = create_input_element("Email", "Email_det", "Email_id");
        let EmailCell = $("<td>").append(EmailInput);

        //Contact No
        let ContactNoInput = create_input_element("ContactNo", "ContactNo_det", "ContactNo_id");
        let ContactNoCell = $("<td>").append(ContactNoInput);

        //Active Status
        let statusInput = create_select_item("Status", "status_det", "status_id");
        var option = document.createElement('option');
        option.value = "1";
        option.innerHTML = "Active";
        statusInput.appendChild(option);
        var option1 = document.createElement('option');
        option1.value = "0";
        option1.innerHTML = "InActive";
        statusInput.appendChild(option1);
        var statusCell = $("<td>").append(statusInput);

        let closeBtn = $("<button>").attr({ "type": "button", "class": "btn btn-danger", style: "font-family: auto;" }).append('<i class="bi bi-x-square"></i>');
        let closeBtnCell = $("<td>").append(closeBtn);

        var row = $("<tr>").attr("class", "text-center added-item").append(CompanyNameCell, EmployeeIdCell, EmpNameCell, DeptCell,
            DesignationCell, SectionCell, GenderCell, EmailCell, ContactNoCell, statusCell, closeBtnCell);

        //$('#ord_order_table_tbody_edit').prepend(row);
        $('#ord_order_table_tbody_edit tr.add-item').before(row);

        (function ($) {

            DetectFunction = 0;
            GetTr = row;

            EmployeeIdInput.ondblclick = function (e) {
                e.preventDefault();
                // $("#ls_add_MachineList_modal").modal("show");
                // $("#ls_add_MachineList_modal_form").trigger("reset");
                // $("#ls_add_MachineList_modal_form").removeClass('was-validated');
                open_employee_popup(true);
                DetectFunction = 1;
                GetTr = row;
            };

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
                refresh_employee_popup_colors();
            });

        })(jQuery);
    }


//EditFunction


$("#ls_edit_EmpForTeam_modal_form").on("submit", function (e) {
    e.preventDefault();

        var teamName = $.trim($("#ls_team_edit_name").val());
        if (teamName === "") {
             iziToast.warning({ title: 'Warning!', message: "Team Name is required.", position: 'bottomRight' });
            $("#ls_team_edit_name").focus();
         return;
    }

    json = {
        Id: $("#ls_edit_team_status").data('remId'),
        CompanyId: $("#ls_edit_team_Company").val() || -1,
        LocationId: $("#ls_edit_team_Location").val() || -1,
        TeamName: $("#ls_team_edit_name").val(),
        TeamName: teamName,
        TeamActiveStatus: $("#ls_edit_team_status").val(),
        Remarks: $("#ls_team_edit_remarks").val(),
        TeamDetailses: getOrderQuantitiesArr1()

    };

    //console.log("json", json);

    $.ajax({
        url: '/Team/UpdateTeam',
        type: "POST",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify(json),
        beforeSend: function () {
            $("#ls_team_loading_spinner").show();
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
                iziToast.success({
                    title: 'Saved Successfully!',
                    message: resp.message,
                    position: 'bottomRight'
                });
                setTimeout(function () {
                    location.reload();
                }, 2000);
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
            $("#ls_team_loading_spinner").hide();
        }

    });
});


function getOrderQuantitiesArr1() {
    let OrderQuantitiesArr = [];

    $('#ord_order_table_tbody_edit tr.added-item').each(function () {

        let EmpIdDet = $(this).find(".EmployeeId_id").val();
        let EmpActiveStatusDet = $(this).find(".status_id").val();

        let obj = {
            EmployeeId: EmpIdDet,
            TeamEmpActiveStatus: EmpActiveStatusDet

        }
        OrderQuantitiesArr.push(obj);
    });
    //console.log("ordersdet", OrderQuantitiesArr);
    return OrderQuantitiesArr;
}


//Delete

$("#ls_delete_project_modal_form").on("submit", function (e) {
    e.preventDefault();

        var reason = $.trim($("#ls_delete_team_reason").val());
        if (reason === "") {
                iziToast.warning({ title: 'Warning!', message: "Please provide a reason for deletion.", position: 'bottomRight' });
                return;
           }

    json = {
        Id: $("#ls_delete_project_id_hidden").data('Id'),
        Reason: reason
    };
    $.ajax({
        type: "POST",
        url: "/Team/DeleteTeam",
        contentType: "application/json; charset-utf-8",
        data: JSON.stringify(json),


        beforeSend: function () {
            $("#ls_team_loading_spinner").show();
        },
        success: function (resp) {
            if (resp.error) {
                iziToast.error({
                    title: 'error!',
                    message: resp.message,
                    position: 'bottomRight'
                });

            } else {
                iziToast.success({
                    title: 'Deleted Successfully!',
                    message: resp.message,
                    position: 'bottomRight'
                });
                setTimeout(function () {
                    location.reload();
                }, 3000);
            }
        },
        error: function (jqXHR, exception) {
            var msg = '';

            if (jqXHR.status == 0) {
                msg = 'Not Connected.\nVerify Network.';
            } else if (jqXHR.status == 404) {
                msg = 'Requested Page not FOUND. [ERROR:404]';
            } else if (jqXHR.status == 500) {
                msg = 'Internal Server Error. [ERROR:500]';
            } else if (exception == 'parseerror') {
                msg = 'Requested JSON parse failed.';
            } else if (exception == 'timeout') {
                msg = 'Time Out Error.';
            } else if (exception == 'abort') {
                msg = 'Ajax request aborted.';
            } else {
                msg = 'Uncaught Error.\n + jqXHR.responseText';
            }

            iziToast.error({
                title: 'error!',
                message: msg,
                position: 'bottomRight'
            });
        },
        complete: function () {
            $("#ls_team_loading_spinner").hide();
        }
    });
});
