
var ls_EmpInfo_totalRecords = 0;

load_Company_location_for_dropdown();

load_Designation_for_dropdown();

load_Departments_for_dropdown();

load_Sections_for_dropdown();

$("#ls_add_EmpInfo_btn").on("click", function () {
    $("#ls_add_EmpInfo_modal").modal("show");
    $("#ls_add_EmpInfo_modal_form").trigger("reset");
    $("#ls_add_EmpInfo_modal_form").removeClass('was-validated');

    $("#ls_add_EmpInfo_location").empty().append('<option value="-1">Select Location...</option>');
    $("#ls_add_EmpInfo_JoinDate").val(getCurrDate());
});

function convertJsonDate(date) {

    var fullDate = new Date(parseInt(date.substr(6)));
    var twoDigitMonth = (fullDate.getMonth() + 1) + ""; if (twoDigitMonth.length == 1) twoDigitMonth = "0" + twoDigitMonth;

    var twoDigitDate = fullDate.getDate() + ""; if (twoDigitDate.length == 1) twoDigitDate = "0" + twoDigitDate;
    return twoDigitDate + "/" + twoDigitMonth + "/" + fullDate.getFullYear();

}

function show_EmpInfo_table_info(tableRecords) {
    ls_EmpInfo_totalRecords = tableRecords;

    var limit = parseInt($("#ls_filter_limit").val(), 10);
    var totalPage = limit > 0 ? Math.ceil(tableRecords / limit) : 1;

    $("#ls_EmpInfo_table_info").empty();
    $("#ls_EmpInfo_table_info").append('TotalRecords: ' + tableRecords + ' | TotalPage: ' + totalPage);
}

$("#ls_EmpInfo_next_list_click").on("click", function () {
    var currentPage = parseInt($("#ls_EmpInfo_pagination_page_no").text());
    var limit = parseInt($("#ls_filter_limit").val(), 10);

    // ✅ When "All" is selected, there's only 1 page
    if (limit <= 0) {
        iziToast.warning({ title: 'Warning!', message: "You are viewing all records.", position: 'bottomRight' });
        return;
    }

    var totalPages = Math.ceil(ls_EmpInfo_totalRecords / limit);
    if (currentPage >= totalPages) {
        iziToast.warning({ title: 'Warning!', message: "You are on the last page.", position: 'bottomRight' });
        return;
    }
    load_EmpInfo_table(currentPage + 1);
});

$("#ls_EmpInfo_pagination_page_no").on("click", function () {
    // $("#$ls_EmpInfo_pagination_page_no").addClass("display-none");
    // $("#$ls_EmpInfo_pagination_page_no_input").removeClass("display-none");
    // $("#$ls_EmpInfo_pagination_page_no_input").focus();

    $("#ls_EmpInfo_pagination_page_no").addClass("display-none");
    $("#ls_EmpInfo_pagination_page_no_input").removeClass("display-none");
    $("#ls_EmpInfo_pagination_page_no_input").focus();
});

$("#ls_EmpInfo_pagination_page_no_input").blur(function () {
    // $("#$ls_EmpInfo_pagination_page_no_input").addClass("display-none");
    // $("#$ls_EmpInfo_pagination_page_no").removeClass("display-none");

     $("#ls_EmpInfo_pagination_page_no_input").addClass("display-none");
     $("#ls_EmpInfo_pagination_page_no").removeClass("display-none");
});

$("#ls_EmpInfo_previous_list_click").on("click", function () {
    var currentPage = parseInt($("#ls_EmpInfo_pagination_page_no").text());
    if (currentPage == 1) {
        iziToast.warning({
            title: 'Warning!',
            message: "You are in page 1.",
            position: 'bottomRight'
        });
    }
    else {
        // load_company_table(currentPage - 1);
        // $("#$ls_EmpInfo_pagination_page_no").test(currentPage - 1);
        load_EmpInfo_table(currentPage - 1);
    }
});

$("#ls_EmpInfo_pagination_page_no_input").keydown(function (e)
{
    if (e.keyCode == 13)
    {
        if ($("#ls_EmpInfo_pagination_page_no_input").val() > 0)
        {
            load_EmpInfo_table($("#ls_EmpInfo_pagination_page_no_input").val());
            $("#ls_EmpInfo_pagination_page_no_input").val("");
            $("#ls_EmpInfo_pagination_page_no").removeClass("display-none");
            $("#ls_EmpInfo_pagination_page_no_input").addClass("display-none");
        }

        else {
            $("#ls_EmpInfo_pagination_page_no_input").val("");
            iziToast.warning({
                title: 'Warning!',
                message: "Page no. should be greater than zero.",
                position: 'bottomRight'
            });
        }
    }
    else if (e.keyCode == 27) {
        $("#ls_EmpInfo_pagination_page_no").removeClass("display-none");
        $("#ls_EmpInfo_pagination_page_no_input").addClass("display-none");

    }
});

$("#ls_filter_limit").on("change", function () {
    load_EmpInfo_table(1);
});

function getCurrDate() {

    var today = new Date();
    var dd = String(today.getDate()).padStart(2, '0');
    var mm = String(today.getMonth() + 1).padStart(2, '0'); //January is 0!
    var yyyy = today.getFullYear();

    return dd + '/' + mm + '/' + yyyy;
}

$("#ls_add_EmpInfo_JoinDate").datepicker({
    dateFormat: 'dd/mm/yy',
    changeMonth: true,
    changeYear: true,
    //minDate: new Date(),
    //maxDate: new Date(),
    //alert();

});

$("#ls_add_EmpInfo_dob").datepicker({
    dateFormat: 'dd/mm/yy',
    changeMonth: true,
    changeYear: true,
    //minDate: new Date(),
    //maxDate: new Date(),
    //alert();

});

$("#ls_edit_EmpInfo_JoinDate").datepicker({
    dateFormat: 'dd/mm/yy',
    changeMonth: true,
    changeYear: true,
    //minDate: new Date(),
    //maxDate: new Date(),
    //alert();

});

$("#ls_edit_EmpInfo_dob").datepicker({
    dateFormat: 'dd/mm/yy',
    changeMonth: true,
    changeYear: true,
    //minDate: new Date(),
    //maxDate: new Date(),
    //alert();

});


function load_Company_location_for_dropdown() {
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

                var companies = resp.data;
                //console.log("company", companies);

                $("#ls_add_EmpInfo_company").empty();
                $("#ls_edit_EmpInfo_company").empty();
                $("#ls_filter_MachineEntry_Company").empty();

                $("#ls_add_EmpInfo_company").append('<option value="-1">Select Company...</option>');
                $("#ls_edit_EmpInfo_company").append('<option value="-1">Select Company...</option>');
                $("#ls_filter_MachineEntry_Company").append('<option value="-1">Select All</option>');

                $.each(companies, function (index, value) {
                    $("#ls_filter_MachineEntry_Company").append('<option value="' + value.Id + '">' + value.CompanyName + '</option>');
                    $("#ls_add_EmpInfo_company").append('<option value="' + value.Id + '">' + value.CompanyName + '</option>');
                    $("#ls_edit_EmpInfo_company").append('<option value="' + value.Id + '">' + value.CompanyName + '</option>');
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


function load_Locations_for_dropdown(companyId, targetSelectIds, keepSelection) {

    if (!companyId || companyId <= 0) {
        $.each(targetSelectIds, function (i, id) {
            $("#" + id).empty().append('<option value="-1">Select All</option>');
        });
        return;
    }

    $.ajax({
        type: "POST",
        url: "/EmployeeInformations/GetLocationsByCompany",
        contentType: "application/json; charset-utf-8",
        data: JSON.stringify({ companyId: parseInt(companyId, 10) }),
        success: function (resp) {
            if (resp.error) {
                iziToast.error({ title: 'ERROR!', message: resp.message, position: 'bottomRight' });
                return;
            }

            $.each(targetSelectIds, function (i, id) {
                var $sel = $("#" + id);
                var previousValue = keepSelection ? $sel.val() : "-1";

                $sel.empty();
                $sel.append('<option value="-1">Select All</option>');

                $.each(resp.data, function (index, value) {
                    $sel.append('<option value="' + value.Id + '">' + value.LocationName + '</option>');
                });

                if (previousValue && $sel.find("option[value='" + previousValue + "']").length > 0) {
                    $sel.val(previousValue);
                }
            });
        },
        error: function (jqXHR, exception) {
            iziToast.error({ title: 'Error!', message: 'Failed to load locations.', position: 'bottomRight' });
        }
    });
}

$("#ls_add_EmpInfo_company").on("change", function () {
    var companyId = parseInt($(this).val(), 10);
    load_Locations_for_dropdown(companyId, ["ls_add_EmpInfo_location"], false);
});

$("#ls_edit_EmpInfo_company").on("change", function () {
    var companyId = parseInt($(this).val(), 10);
    load_Locations_for_dropdown(companyId, ["ls_edit_EmpInfo_location"], true);
});

$("#ls_filter_MachineEntry_Company").on("change", function () {
    var companyId = parseInt($(this).val(), 10);
    load_Locations_for_dropdown(companyId, ["ls_filter_MachineEntry_Location"], false);
});

//DropDown for Designation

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
                $("#ls_add_EmpInfo_designation").empty();
                $("#ls_edit_EmpInfo_designation").empty();
                $("#ls_filter_rp_EmpInfo_designation").empty();

                $("#ls_add_EmpInfo_designation").append('<option value="">Select Designation</option>');
                $("#ls_edit_EmpInfo_designation").append('<option value="">Select Designation</option>');
                $("#ls_filter_rp_EmpInfo_designation").append('<option value="-1">Select All</option>');

                $.each(resp.data, function (index, value) {
                    $("#ls_add_EmpInfo_designation").append('<option value="' + value.Id + '">' + value.DesignationName + '</option>');
                    $("#ls_edit_EmpInfo_designation").append('<option value="' + value.Id + '">' + value.DesignationName + '</option>');
                    $("#ls_filter_rp_EmpInfo_designation").append('<option value="' + value.Id + '">' + value.DesignationName + '</option>');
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
            else
            {
                msg = 'Uncaught Error.\n + jqXHR.responseText';
            }

            iziToast.error({
                title: 'error!',
                message: msg,
                position: 'bottomRight'
            });
        },

        beforeSend: function () {
            //$("#ls_location_loading_spinner").show()

            $("#ls_add_EmpInfo_designation").attr("disabled", true);
            $("#ls_edit_EmpInfo_designation").attr("disabled", true);
            $("#ls_filter_rp_EmpInfo_designation").attr("disabled", true);

        },

        complete: function () {
            // $("#ls_location_loading_spinner").hide();

            $("#ls_add_EmpInfo_designation").attr("disabled", false);
            $("#ls_edit_EmpInfo_designation").attr("disabled", false);
            $("#ls_filter_rp_EmpInfo_designation").attr("disabled", false);

        }
    });
}

//DropDown for Departments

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
                $("#ls_add_EmpInfo_department").empty();
                $("#ls_edit_EmpInfo_department").empty();
                $("#ls_filter_rp_EmpInfo_department").empty();

                $("#ls_add_EmpInfo_department").append('<option value="">Select Department</option>');
                $("#ls_edit_EmpInfo_department").append('<option value="">Select Department</option>');
                $("#ls_filter_rp_EmpInfo_department").append('<option value="-1">Select All</option>');

                $.each(resp.data, function (index, value) {
                    $("#ls_filter_rp_EmpInfo_department").append('<option value="' + value.Id + '">' + value.Name + '</option>');
                    $("#ls_add_EmpInfo_department").append('<option value="' + value.Id + '">' + value.Name + '</option>');
                    $("#ls_edit_EmpInfo_department").append('<option value="' + value.Id + '">' + value.Name + '</option>');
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


//DropDown for Section

function load_Sections_for_dropdown() {
    $.ajax({
        type: "POST",
        url: "/Sections/ShowSectionsForDropDownInEmpInfo",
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
                $("#ls_add_EmpInfo_section").empty();
                $("#ls_edit_EmpInfo_section").empty();

                $("#ls_add_EmpInfo_section").append('<option value="">Select Section</option>');
                $("#ls_edit_EmpInfo_section").append('<option value="">Select Section</option>');

                $.each(resp.data, function (index, value) {
                    $("#ls_add_EmpInfo_section").append('<option value="' + value.Id + '">' + value.SectionName + '</option>');
                    $("#ls_edit_EmpInfo_section").append('<option value="' + value.Id + '">' + value.SectionName + '</option>');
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
            $("#ls_add_EmpInfo_section").attr("disabled", true);
            $("#ls_edit_EmpInfo_section").attr("disabled", true);

        },

        complete: function () {
            $("#ls_add_EmpInfo_section").attr("disabled", false);
            $("#ls_edit_EmpInfo_section").attr("disabled", false);
        }
    });
}


//Save

$("#ls_add_EmpInfo_modal_form").on("submit", function (e) {
    e.preventDefault();

        json = {
            CompanyId: $("#ls_add_EmpInfo_company").val(),
            LocationId: $("#ls_add_EmpInfo_location").val(), 
            DepartmentId: $("#ls_add_EmpInfo_department").val(),
            DesignationId: $("#ls_add_EmpInfo_designation").val(),
            SectionId: $("#ls_add_EmpInfo_section").val(),
            EmployeeId: $("#ls_add_EmpInfo_id").val(),
            Name: $("#ls_add_EmpInfo_name").val(),
            JDStr: $("#ls_add_EmpInfo_JoinDate").val(),
            Grade: $("#ls_add_EmpInfo_grade").val(),
            Gender: $("#ls_add_EmpInfo_gender").val(),
            Religion: $("#ls_add_EmpInfo_religion").val(),
            Email: $("#ls_add_EmpInfo_email").val(),
            Remarks: $("#ls_add_EmpInfo_remarks").val(),
            ContactNo: $("#ls_add_EmpInfo_ContactNo").val(),
            ActiveStatus: $("#ls_add_EmpInfo_status").val()
        };

        //console.log("showjson", json);

        $.ajax({
            url: '/EmployeeInformations/AddEmployeeInformation',
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(json),
            beforeSend: function () {
                $("#ls_EmpInfo_loading_spinner").show();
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
                    $("#ls_add_EmpInfo_modal").modal("hide");
                    iziToast.success({
                        title: 'Saved Successfully!',
                        message: resp.message,
                        position: 'bottomRight'
                    });

                    load_EmpInfo_table(1);

                    $("#ls_add_EmpInfo_modal_form").removeClass('was-validated');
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
                $("#ls_EmpInfo_loading_spinner").hide();
            }

        });
});



//Filter

setTimeout(function () {
    load_EmpInfo_table(1);
}, 1500);

function load_EmpInfo_table(page) {

    json = {

        CompanyId: parseInt($("#ls_filter_MachineEntry_Company").val(), 10) || -1,
        LocationId: parseInt($("#ls_filter_MachineEntry_Location").val(), 10) || -1,
        DepartmentId: parseInt($("#ls_filter_rp_EmpInfo_department").val(), 10) || -1,
        DesignationId: parseInt($("#ls_filter_rp_EmpInfo_designation").val(), 10) || -1,
        EmployeeId: $("#ls_rp_EmpInfo_filter_Id").val(),
        Name: $("#ls_rp_EmpInfo_filter_Name").val(),
        ActiveStatus: $("#ls_filter_MachineEntry_Status").val(),
        page: page,
        limit: parseInt($("#ls_filter_limit").val(), 10) || 10

    };

    //console.log("jsonshow", json);

    $.ajax({
        type: "POST",
        url: "/EmployeeInformations/ShowEmpInfo",
        contentType: "application/json; charset-utf-8",
        data: JSON.stringify(json),

        beforeSend: function () {
            $("#ls_EmpInfo_loading_spinner").show()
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
                     var pageNo = parseInt(page, 10) || 1;
                     var limit = parseInt($("#ls_filter_limit").val(), 10);
                     var totalPages = limit > 0 ? Math.max(1, Math.ceil(resp.tableRecords / limit)) : 1;
                
                         if (pageNo > totalPages) {
                                 load_EmpInfo_table(totalPages);
                                 return;
                            }
                
                         $("#ls_EmpInfo_pagination_page_no").text(pageNo);
                     show_EmpInfo_list(resp);
                     show_EmpInfo_table_info(resp.tableRecords);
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
            $("#ls_EmpInfo_loading_spinner").hide();
        }
    });
}


function show_EmpInfo_list(resp) {

    $("#ls_EmpInfo_table_tbody").empty();

    if (resp.data.length <= 0) {
        iziToast.warning({
            title: 'Warning!',
            message: "Data Not Available",
            position: 'bottomRight'
        });
    }

    // var sl = parseInt((($("#ls_filter_limit").val() * $("#ls_EmpInfo_pagination_page_no").text()) - $("#ls_filter_limit").val()));
    // var sl = 0;


    var limit = parseInt($("#ls_filter_limit").val(), 10);
    var sl = limit > 0
        ? limit * (parseInt($("#ls_EmpInfo_pagination_page_no").text()) - 1)
        : 0;
    //console.log("testtable", resp.data);

    $.each(resp.data, function (index, value) {
        console.log(value);
        var slnocell = $("<td>").attr("scope", "row").append(sl += 1);
        var EmployeeId = $("<td>").append(value.EmployeeId);
        var EmployeeName = $("<td>").append(value.Name);
        var companyName = $("<td>").append(value.CompanyName);
        var locationName = $("<td>").append(value.LocationName || "N/A");
        var departmentName = $("<td>").append(value.DepartmentName);

        let sectName1 = value.SectionName;

        if (sectName1 == null) {
            sectName1 = "N/A";
        }
        else {
            sectName1 = value.SectionName;
        }

        var sectName = $("<td>").append(sectName1);
        var designationName = $("<td>").append(value.DesignationName);
        var Grade = $("<td>").append(value.Grade);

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
        var Gender = $("<td>").append(Gender1);

        //var JoinDate = $("<td>").append(convertJsonDate(value.JD));
        var JoinDate = $("<td>").append(value.JD ? convertJsonDate(value.JD) : "N/A");

        let Religion1 = value.Religion;

        if (Religion1 == 1) {
            Religion1 = "Islam";
        }
        else if (Religion1 == 2) {
            Religion1 = "Hinduism";
        }
        else if (Religion1 == 3) {
            Religion1 = "Christianity";
        }
        else if (Religion1 == 4) {
            Religion1 = "Buddhism";
        }
        else if (Religion1 == 5) {
            Religion1 = "Other";
        }
        else {
            Religion1 = "N/A";
        }
        var Religion = $("<td>").append(Religion1);

        var Email = $("<td>").append(value.Email);
        var ContactNo = $("<td>").append(value.ContactNo);
        var ActiveStatus = $("<td>");

        if (value.ActiveStatus == 1) {
            $("<div>").attr("class", "badge bg-success").append("Active").appendTo(ActiveStatus);
        }
        else if (value.ActiveStatus == 0) {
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
            "title": "Edit Employee Information"
        }).appendTo(icondiv);
        var deleteicon = $("<i>").attr({
            "class": "e-btn bi-trash-fill text-white bg-danger rounded-circle shadow",
            "style": "font-size: 18px; padding:10px; cursor: pointer; border: 2px solid white;",
            "title": "Delete Employee Information"
        }).appendTo(icondiv);
        
        $("<tr>").attr("class", "text-center").append(slnocell, EmployeeId, EmployeeName, companyName, locationName, departmentName, sectName, designationName,
            Grade, Gender, JoinDate, Religion, Email, ContactNo, ActiveStatus, iconcell).appendTo("#ls_EmpInfo_table_tbody");

        (function ($) {
            editicon.on("click", function (e) {
                e.preventDefault();
                //console.log(value);
                $("#ls_edit_EmpInfo_modal").modal("show");
                $("#ls_edit_EmpInfo_id").val(value.EmployeeId);
                $("#ls_edit_EmpInfo_name").data("Id", value.Id);
                $("#ls_edit_EmpInfo_name").val(value.Name);
                $("#ls_edit_EmpInfo_grade").val(value.Grade);
                $("#ls_edit_EmpInfo_religion").val(value.Religion);
                $("#ls_edit_EmpInfo_company").val(value.CompanyId);

                load_Locations_for_dropdown(value.CompanyId, ["ls_edit_EmpInfo_location"], false);
                setTimeout(function () {
                    $("#ls_edit_EmpInfo_location").val(value.LocationId);
                }, 300);

                $("#ls_edit_EmpInfo_department").val(value.DepartmentId);  
                $("#ls_edit_EmpInfo_designation").val(value.DesignationId);
                $("#ls_edit_EmpInfo_section").val(value.SectionId);
                $("#ls_edit_EmpInfo_status").val(value.ActiveStatus); 
                $("#ls_edit_EmpInfo_gender").val(value.Gender);
                $("#ls_edit_EmpInfo_ContactNo").val(value.ContactNo);
                //$("#ls_edit_EmpInfo_JoinDate").val(convertJsonDate(value.JD));
                $("#ls_edit_EmpInfo_JoinDate").val(value.JD ? convertJsonDate(value.JD) : "");
                $("#ls_edit_EmpInfo_email").val(value.Email);
                $("#ls_edit_EmpInfo_remarks").val(value.Remarks);

            });
            deleteicon.on("click", function (e) {
                e.preventDefault();

                $("#ls_delete_EmpInfo_modal").modal("show");
                $("#ls_delete_EmpInfo_id_hidden").data("Id", value.Id);
            });
        })(jQuery);
    });
}


//Filter

$("#ls_rp_EmpInfo_filter_form").on('keyup keypress', function (e) {
    var keyCode = e.keyCode || e.which;
    if (keyCode == 13) {
        e.preventDefault();
        if (e.type == "keypress") load_EmpInfo_table(1);
        return false;
    }
})

$("#ls_filter_btn").on("click", function (e) {
    e.preventDefault();
    load_EmpInfo_table(1);
});



//Delete EmpInfo

$("#ls_delete_EmpInfo_modal_form").on("submit", function (e) {
    e.preventDefault();

    if ($("#ls_delete_EmpInfo_modal_form")[0].checkValidity() == false) {
        event.stopPropagation();
    }

    else {
        json = {
            id: $("#ls_delete_EmpInfo_id_hidden").data("Id"),
        };

        $.ajax({
            type: "POST",
            url: "/EmployeeInformations/DeleteEmployee",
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
                    $("#ls_delete_EmpInfo_modal").modal("hide");
                    iziToast.success({
                        title: 'Deleted!',
                        message: resp.message,
                        position: 'bottomRight'
                    });

                    load_EmpInfo_table($("#ls_EmpInfo_pagination_page_no").text());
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


//Edit EmpInfo

$("#ls_edit_EmpInfo_modal_form").on("submit", function (e) {
    e.preventDefault();

    if ($("#ls_edit_EmpInfo_modal_form")[0].checkValidity() == false) {
        event.stopPropagation();
    }

    else {

        json =
        {
            CompanyId: $("#ls_edit_EmpInfo_company").val(),
            LocationId: $("#ls_edit_EmpInfo_location").val(),
            DepartmentId: $("#ls_edit_EmpInfo_department").val(),
            DesignationId: $("#ls_edit_EmpInfo_designation").val(),
            SectionId: $("#ls_edit_EmpInfo_section").val(),
            EmployeeId: $("#ls_edit_EmpInfo_id").val(),
            Name: $("#ls_edit_EmpInfo_name").val(),
            JDStr: $("#ls_edit_EmpInfo_JoinDate").val(),
            Grade: $("#ls_edit_EmpInfo_grade").val(),
            Gender: $("#ls_edit_EmpInfo_gender").val(),
            Religion: $("#ls_edit_EmpInfo_religion").val(),
            Email: $("#ls_edit_EmpInfo_email").val(),
            Remarks: $("#ls_edit_EmpInfo_remarks").val(),
            ContactNo: $("#ls_edit_EmpInfo_ContactNo").val(),
            ActiveStatus: $("#ls_edit_EmpInfo_status").val(),
            Id: $("#ls_edit_EmpInfo_name").data("Id")

        };

        //console.log("jsonEdit", json);

        $.ajax({
            type: "POST",
            url: "/EmployeeInformations/EditEmpInfo",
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
                    $("#ls_edit_EmpInfo_modal").modal("hide");
                    iziToast.success({
                        title: 'Updated Successfully!',
                        message: resp.message,
                        position: 'bottomRight'
                    });

                    load_EmpInfo_table($("#ls_EmpInfo_pagination_page_no").text());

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

