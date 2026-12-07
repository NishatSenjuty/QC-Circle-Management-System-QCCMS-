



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

    let statusInput = create_select_item("Status", "status_det", "status");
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
            $("#ls_add_MachineList_modal").modal("show");
            $("#ls_add_MachineList_modal_form").trigger("reset");
            $("#ls_add_MachineList_modal_form").removeClass('was-validated');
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
        });



    })(jQuery);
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


        $("<tr>").attr("class", "text-center").append(iconcell, slnocell, EmpId, empName, company, deptName, designationName, sectionName, gender, Email, contactno).appendTo("#ls_MachineList_table_tbody");

        selecticon.on("click", function (e) {
            e.preventDefault();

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
            }

        });
    });
}


//Save

$("#ls_add_EmpForTeam_modal_form").on("submit", function (e) {
    e.preventDefault();

    json = {

        CompanyId: $("#ls_add_team_Company").val() || -1,
        TeamId: $("#ls_add_team_name").val() || -1,
        ProjectTitle: $("#ls_add_project_title").val(),
        SectionId: $("#ls_add_team_section").val() || -1,
        StartDateStr: $("#filter_from_date").val(),
        EndDateStr: $("#filter_to_date").val(),
        ProjectActiveStatus: $("#ls_project_add_status").val(),
        Remarks: $("#ls_add_project_remarks").val(),
        ProjectDetailses: getOrderQuantitiesArr()
    }

    var formData = new FormData();

    formData.append("CompanyId", json.CompanyId);
    formData.append("TeamId", json.TeamId);
    formData.append("ProjectTitle", json.ProjectTitle);
    formData.append("SectionId", json.SectionId);
    formData.append("StartDateStr", json.StartDateStr);
    formData.append("EndDateStr", json.EndDateStr);
    formData.append("ProjectActiveStatus", json.ProjectActiveStatus);
    formData.append("Remarks", json.Remarks);
    //formData.append("ProjectDetailses", json.ProjectDetailses);

    for (let i = 0; i < json.ProjectDetailses.length; i++) {
        formData.append("ProjectDetailses[" + i + "].EmployeeId", json.ProjectDetailses[i].EmployeeId);
        formData.append("ProjectDetailses[" + i + "].TeamEmpActiveStatus", json.ProjectDetailses[i].TeamEmpActiveStatus);
    }

    for (let i = 0; i < $("#ls_add_project_attachment")[0].files.length; i++) {
        formData.append("Files", $("#ls_add_project_attachment")[0].files[i]);
    }

    //console.log("json", json);

    $.ajax({
        url: '/Project/AddProject',
        type: "POST",
        data: formData,
        contentType: false,
        processData: false,
        beforeSend: function () {
            $("#ls_project_loading_spinner").show();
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
            $("#ls_project_loading_spinner").hide();
        }
    });
});


function getOrderQuantitiesArr() {
    let OrderQuantitiesArr = [];

    $('#ord_order_table_tbody tr.added-item').each(function () {

        let EmpIdDet = $(this).find(".EmployeeId_id").val();
        let TeamEmpActiveStatus = $(this).find(".status").val();

        let obj = {
            EmployeeId: EmpIdDet,
            TeamEmpActiveStatus: TeamEmpActiveStatus

        }
        OrderQuantitiesArr.push(obj);
    });

    //console.log("ordersdet", OrderQuantitiesArr);
    return OrderQuantitiesArr;
}




$("#ls_MachineMaintenance_filter_form").on('keyup keypress', function (e) {
    var keyCode = e.keyCode || e.which;
    if (keyCode == 13) {
        e.preventDefault();
        return false;
    }
})

$("#ls_filter_btn").on("click", function (e) {
    e.preventDefault();
    load_projects_table(1);
});

load_projects_table(1);

function load_projects_table() {

    json = {

        CompanyId: $("#ls_project_filter_company").val() || -1,
        EmployeeId: $("#ls_project_filter_empId").val(),
        ProjectId: $("#ls_project_filter_title").val() || -1,
        TeamId: $("#ls_project_filter_teamName").val() || -1,
        ProjectActiveStatus: $("#ls_project_filter_status").val(),
        StartDate: $("#filter_from_date1").val(),
        EndDate: $("#filter_to_date1").val()     

    };

    //console.log("testjson", json);

    $.ajax({
        type: "POST",
        url: "/Project/ShowProject",
        data: JSON.stringify(json),
        contentType: "application/json; charset-utf-8",

        beforeSend: function () {
            $("#ls_project_loading_spinner").show();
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
                show_projects_list(resp);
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
            $("#ls_project_loading_spinner").hide();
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


function show_projects_list(resp) {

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
        var compName = $("<td>").append(value.CompanyName);
        var projectName = $("<td>").append(value.ProjectTitle);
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

        $.each(value.totissue, function (index, per) {
            if (per && per.EmployeeId && per.Name && per.DesignationName && per.ContactNo) {
                var memberInfo = per.EmployeeId + ' - ' + per.Name + ' - ' + per.DesignationName + ' - ' + per.ContactNo;
                _collapse.append($("<div>").attr("class", "badge bg-info m-1").append(memberInfo));
            }
        });


        var sectionName = $("<td>").append(value.SectionName);
        var stDate = $("<td>").append(convertJsonDate(value.StartDate));
        var eDate = $("<td>").append(convertJsonDate(value.EndDate));
        var Remarks = $("<td>").append(value.Remarks);

        var ActiveStatus = $("<td>");

        if (value.ProjectActiveStatus == 1) {
            $("<div>").attr("class", "badge bg-success").append("Active").appendTo(ActiveStatus);
        }
        else if (value.ProjectActiveStatus == 0) {
            $("<div>").attr("class", "badge bg-danger").append("Inactive").appendTo(ActiveStatus);
        }
        else {
            $("<div>").attr("class", "badge bg-danger").append("-").appendTo(ActiveStatus);
        }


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


        let row = $("<tr>").attr("class", "text-center").append(slnocell, compName, projectName, teamName, TeamMember, sectionName, stDate, eDate, Remarks, ActiveStatus,
            iconcell).appendTo("#team_table_tbody");


        (function ($) {
            editicon.on("click", function (e) {
                e.preventDefault();

                //console.log("data_singular", value);

                $("#ord_order_table_tbody_edit").empty();

                $("#ls_edit_EmpForTeam_modal").modal("show");

                $("#ls_project_edit_name").data("ProTitleId", value.Id);
                $("#ls_edit_project_Company").val(value.CompanyId).change();
                $("#ls_project_edit_teamname").val(value.TeamId);
                $("#ls_project_edit_name").val(value.ProjectTitle);
                $("#ls_project_edit_sectionname").val(value.SectionId);

                $("#filter_from_date_edit").val(convertJsonDate(value.StartDate)); 
                $("#filter_to_date_edit").val(convertJsonDate(value.EndDate)); 

                $("#ls_edit_project_status").val(value.ProjectActiveStatus);
                $("#ls_team_edit_remarks").val(value.Remarks);


                // file show
                $(".uploaded-design").empty();

                //alert(value.location);

                let btnGroupDiv = $("<div>").attr({ "class": "btn-group m-1", role: "group", id: "fileId-" + value.location });
                let btnGroupAnc = $("<a>").attr({ "class": "btn btn-primary", href: value.location, target: "_blank" }).appendTo(btnGroupDiv);
                let btnGroupAncIcon = $("<i>").attr({ "class": "bi bi-eye" }).appendTo(btnGroupAnc);
                //let fileNameSpan = $("<span>").text(value.location).appendTo(btnGroupAnc);
                $(".uploaded-design").append(btnGroupDiv);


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

                $("#ls_delete_project_modal").modal("show");
                $("#ls_delete_project_id_hidden").data("Id", value.Id);
            });

        })(jQuery);
    });
}


$("#add_item_btn_edit").on("click", function (e) {

    create_order_item_row_for_edit();
});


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


    $('#ord_order_table_tbody_edit').prepend(row);


    (function ($) {

        GetTr = row;
        DetectFunction = 0;

        EmployeeIdInput.ondblclick = function (e) {
            e.preventDefault();
            $("#ls_edit_MachineList_modal").modal("show");
            $("#ls_edit_MachineList_modal_form").trigger("reset");
            $("#ls_edit_MachineList_modal_form").removeClass('was-validated');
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
    $("#ls_edit_MachineList_modal").modal("show");
    $("#ls_edit_MachineList_modal_form").trigger("reset");
    $("#ls_edit_MachineList_modal_form").removeClass('was-validated');

});


$("#ls_filter_btn1_edit").on("click", function (e) {
    e.preventDefault();
    load_employee_table1(1);
});

function load_employee_table1() {

    json = {

        CompanyId: $("#ls_filter_MachineList_Company_edit").val() || -1,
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


        $("<tr>").attr("class", "text-center").append(iconcell, slnocell, EmpId, empName, company, deptName, designationName, sectionName, gender, Email, contactno).appendTo("#ls_MachineList_table_tbody_edit");

        selecticon.on("click", function (e) {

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
            }

        });
    });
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

    // $('#ord_order_table_tbody_edit tr.add-item').before(row);

    $('#ord_order_table_tbody_edit').prepend(row);



    (function ($) {

        DetectFunction = 0;
        GetTr = row;

        EmployeeIdInput.ondblclick = function (e) {
            e.preventDefault();
            $("#ls_add_MachineList_modal").modal("show");
            $("#ls_add_MachineList_modal_form").trigger("reset");
            $("#ls_add_MachineList_modal_form").removeClass('was-validated');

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
        });
    })(jQuery);
}


$("#ls_edit_EmpForTeam_modal_form").on("submit", function (e) {
    e.preventDefault();

    json = {

        CompanyId: $("#ls_edit_project_Company").val() || -1,
        TeamId: $("#ls_project_edit_teamname").val() || -1,
        ProjectTitle: $("#ls_project_edit_name").val(),
        SectionId: $("#ls_project_edit_sectionname").val() || -1,
        StartDateStr: $("#filter_from_date_edit").val(),
        EndDateStr: $("#filter_to_date_edit").val(),
        ProjectActiveStatus: $("#ls_edit_project_status").val(),
        Remarks: $("#ls_team_edit_remarks").val(),
        Id: $("#ls_project_edit_name").data('ProTitleId'),
        ProjectDetailses: getOrderQuantitiesArr1()
    }

    var formData = new FormData();

    formData.append("CompanyId", json.CompanyId);
    formData.append("TeamId", json.TeamId);
    formData.append("ProjectTitle", json.ProjectTitle);
    formData.append("SectionId", json.SectionId);
    formData.append("StartDateStr", json.StartDateStr);
    formData.append("EndDateStr", json.EndDateStr);
    formData.append("ProjectActiveStatus", json.ProjectActiveStatus);
    formData.append("Remarks", json.Remarks);
    formData.append("Id", json.Id);

    for (let i = 0; i < json.ProjectDetailses.length; i++) {
        formData.append("ProjectDetailses[" + i + "].EmployeeId", json.ProjectDetailses[i].EmployeeId);
        formData.append("ProjectDetailses[" + i + "].TeamEmpActiveStatus", json.ProjectDetailses[i].TeamEmpActiveStatus);
    }

    for (let i = 0; i < $("#ls_edit_project_attachment")[0].files.length; i++) {
        formData.append("Files", $("#ls_edit_project_attachment")[0].files[i]);
    }

    //console.log("json", json);

    $.ajax({
       url: '/Project/UpdateProject',
        type: "POST",
        data: formData,
        contentType: false,
        processData: false,
        beforeSend: function () {
            $("#ls_project_loading_spinner").show();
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
            $("#ls_project_loading_spinner").hide();
        }
    });
});


function getOrderQuantitiesArr1() {
    let OrderQuantitiesArr = [];

    $('#ord_order_table_tbody_edit tr.added-item').each(function () {

        let EmpIdDet = $(this).find(".EmployeeId_id").val();
        let TeamEmpActiveStatus = $(this).find(".status_id").val();

        let obj = {
            EmployeeId: EmpIdDet,
            TeamEmpActiveStatus: TeamEmpActiveStatus

        }
        OrderQuantitiesArr.push(obj);
    });

    //console.log("ordersdet", OrderQuantitiesArr);
    return OrderQuantitiesArr;
}


//Delete

$("#ls_delete_project_modal_form").on("submit", function (e) {
    e.preventDefault();

    json = {
        Id: $("#ls_delete_project_id_hidden").data('Id'),
    };
    $.ajax({
        type: "POST",
        url: "/Project/DeleteProject",
        contentType: "application/json; charset-utf-8",
        data: JSON.stringify(json),


        beforeSend: function () {
            $("#ls_project_loading_spinner").show();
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
            $("#ls_project_loading_spinner").hide();
        }
    });
});







//function load_team_Company_for_dropdown_for_Add_modal() {
//    var json = {
//        CompanyId: $("#ls_add_team_Company").val() || -1
//    };

//    $.ajax({
//        type: "POST",
//        url: "/Project/ShowTeamWithEmployeeOnCompany",
//        data: JSON.stringify(json),
//        contentType: "application/json; charset-utf-8",
//        beforeSend: function () {
//            $("#ls_project_loading_spinner").show();
//        },
//        success: function (resp) {
//            $("#ls_project_loading_spinner").hide();

//            if (resp.error) {
//                iziToast.error({
//                    title: 'ERROR!',
//                    message: resp.message,
//                    position: 'bottomRight'
//                });
//            } else {
//                handleTeamDropdown(resp.data);
//            }
//        },
//        error: function (jqXHR, exception) {
//            var msg = getErrorMessage(jqXHR, exception);
//            iziToast.error({
//                title: 'error!',
//                message: msg,
//                position: 'bottomRight'
//            });
//        }
//    });
//}

//function handleTeamDropdown(data) {
//    var teamDropdown = $("#ls_add_team_name");
//    var compDropdown = $("#ls_add_team_Company").val();

//    if (compDropdown === "") {
//        teamDropdown.empty().append($('<option>', {
//            value: -1,
//            text: "Select a Company Name."
//        }));
//    } else {
//        teamDropdown.empty();

//        $.each(data, function (index, team) {
//            teamDropdown.append($('<option>', {
//                value: team.TeamId,
//                text: team.TeamName
//            }));
//        });

//        teamDropdown.on("change", function () {
//            var selectedTeamId = $(this).val();
//            if (selectedTeamId !== null) {
//                handleTeamChange(data, selectedTeamId);
//            }
//        });

//        teamDropdown.change(); // Trigger change event initially
//    }
//}

//function handleTeamChange(data, selectedTeamId) {
//    console.log("Selected Team ID: " + selectedTeamId);

//    // Find the selected team details
//    var selectedTeamDetails = data.find(function (team) {
//        return team.TeamId == selectedTeamId;
//    });

//    // Clear and populate the order table tbody
//    var orderTableBody = $("#ord_order_table_tbody");
//    orderTableBody.empty();

//    if (selectedTeamDetails && selectedTeamDetails.orderdetails) {
//        $.each(selectedTeamDetails.orderdetails, function (index, orderDetail) {
//            create_order_item_row_for_add_employee(orderDetail);
//        });
//    }
//}
