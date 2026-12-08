

$("#ls_add_ProjTracking_btn").on("click", function () {
    $("#ls_add_ProjTracking_modal").modal("show");
    $("#ls_add_ProjTracking_modal_form").trigger("reset");
    $("#ls_add_project_attachment").val("");
    $("#ls_add_ProjTracking_modal_form").removeClass('was-validated');

    $("#ls_add_ProjTracking_Location").empty().append('<option value="-1">Select Location</option>');
    $("#ls_add_ProjTracking_team").empty().append('<option value="-1">Select Team</option>');
    $("#ls_add_ProjTracking_project").empty().append('<option value="-1">Select Project</option>');

    $("#ls_add_ProjTracking_Company").change();
});


$("#ls_add_ProjTracking_project").on("change", function () {
    var id = $(this).val();
    var p = (trkProjects.add || []).find(function (x) { return x.ProjectId == id; });
    $("#ls_ProjTracking_add_sdate").val(p ? convertJsonDate(p.StartDate) : "");
    $("#ls_ProjTracking_add_edate").val(p ? convertJsonDate(p.EndDate) : "");
});

function validate_tracking_form(companyId, locationId, teamId, projectId, sectionId, statusVal) {
    var msg = "";
    if (!companyId || companyId == -1) msg = "Please select a Company.";
    else if (!locationId || locationId == -1) msg = "Please select a Location.";
    else if (!teamId || teamId == -1) msg = "Please select a Team.";
    else if (!projectId || projectId == -1) msg = "Please select a Project.";
    else if (!sectionId || sectionId == -1) msg = "Please select a Section.";
    else if (statusVal !== "0" && statusVal !== "1") msg = "Please select Active Status.";

    if (msg) {
        iziToast.warning({ title: 'Warning!', message: msg, position: 'bottomRight' });
        return false;
    }
    return true;
}


function getCurrDate() {

    var today = new Date();
    var dd = String(today.getDate()).padStart(2, '0');
    var mm = String(today.getMonth() + 1).padStart(2, '0'); //January is 0!
    var yyyy = today.getFullYear();

    return dd + '/' + mm + '/' + yyyy;
}

function convertJsonDate(date) {
    if (!date || $.trim(date) === "") return "";

    var fullDate = new Date(parseInt(date.substr(6)));
    var twoDigitMonth = (fullDate.getMonth() + 1) + ""; if (twoDigitMonth.length == 1) twoDigitMonth = "0" + twoDigitMonth;

    var twoDigitDate = fullDate.getDate() + ""; if (twoDigitDate.length == 1) twoDigitDate = "0" + twoDigitDate;
    return twoDigitDate + "/" + twoDigitMonth + "/" + fullDate.getFullYear();

}

$("#ls_ProjTracking_add_sdate").datepicker({
    dateFormat: 'dd/mm/yy',
    changeMonth: true,
    changeYear: true,
    //minDate: new Date(),
    //maxDate: new Date(),
    //alert();

});

$("#ls_ProjTracking_add_edate").datepicker({
    dateFormat: 'dd/mm/yy',
    changeMonth: true,
    changeYear: true,
    //minDate: new Date(),
    //maxDate: new Date(),
    //alert();

});

$("#ls_ProjTracking_add_auditedOn, #ls_ProjTracking_edit_auditedOn, #ls_ProjTracking_edit_sdate, #ls_ProjTracking_edit_edate").datepicker({
    dateFormat: 'dd/mm/yy',
    changeMonth: true,
    changeYear: true
});

load_Company_location_for_dropdown();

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

                $("#ls_filter_ProjTracking_Company").empty();
                $("#ls_add_ProjTracking_Company").empty();
                $("#ls_edit_ProjTracking_Company").empty();


                $("#ls_filter_ProjTracking_Company").append('<option value="-1">All Company</option>');
                $("#ls_add_ProjTracking_Company").append('<option value="-1">Select Company</option>');
                $("#ls_edit_ProjTracking_Company").append('<option value="-1">Select Company</option>');

                $.each(companies, function (index, value) {
                    $("#ls_filter_ProjTracking_Company").append('<option value="' + value.Id + '">' + value.CompanyName + '</option>');
                    $("#ls_add_ProjTracking_Company").append('<option value="' + value.Id + '">' + value.CompanyName + '</option>');
                    $("#ls_edit_ProjTracking_Company").append('<option value="' + value.Id + '">' + value.CompanyName + '</option>');
                });

                $("#ls_filter_ProjTracking_Company").change();
                $("#ls_add_ProjTracking_Company").change();
                //$("#ls_edit_ProjTracking_Company").change();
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

var TRK = {
    filter: {
        company: "#ls_filter_ProjTracking_Company",
        location: "#ls_filter_ProjTracking_Location",
        team: "#ls_project_filter_teamName",
        project: "#ls_project_filter_title",
        locationText: "All Location",
        teamText: "All Team",
        projectText: "All Project"
    },
    add: {
        company: "#ls_add_ProjTracking_Company",
        location: "#ls_add_ProjTracking_Location",
        team: "#ls_add_ProjTracking_team",
        project: "#ls_add_ProjTracking_project",
        locationText: "Select Location",
        teamText: "Select Team",
        projectText: "Select Project"
    },
    edit: {
        company: "#ls_edit_ProjTracking_Company",
        location: "#ls_edit_ProjTracking_Location",
        team: "#ls_edit_ProjTracking_team",
        project: "#ls_edit_ProjTracking_project",
        locationText: "Select Location",
        teamText: "Select Team",
        projectText: "Select Project"
    }
};
var trkProjects = { add: [], edit: [], filter: [] };

function trk_load_locations(k, preselect, done) {
    var c = TRK[k];
    var companyId = parseInt($(c.company).val(), 10);
    var $loc = $(c.location).empty().append('<option value="-1">' + c.locationText + '</option>');

    if (!(companyId > 0)) { if (done) done(); return; }

    $.ajax({
        type: "POST",
        url: "/EmployeeInformations/GetLocationsByCompany",
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify({ companyId: companyId }),
        success: function (resp) {
            if (resp.error) return;

            // // For filter, add "All Location" as a real option
            // if (k === "filter") {
            //     $loc.append('<option value="-1">All Location</option>');
            // }

            $.each(resp.data, function (i, v) {
                $loc.append('<option value="' + v.Id + '">' + v.LocationName + '</option>');
            });
            if (preselect) $loc.val(preselect);
        },
        complete: function () { if (done) done(); }
    });
}

function trk_load_teams(k, preselect, done) {
    var c = TRK[k];
    var $team = $(c.team).empty().append('<option value="-1">' + c.teamText + '</option>');

    var companyId = parseInt($(c.company).val(), 10);
    var locationId = parseInt($(c.location).val(), 10);

    // Require BOTH Company and Location for all modes.
    // If either is missing (or -1), don't load teams.
    if (!(companyId > 0) || !(locationId > 0)) {
        if (done) done();
        return;
    }

    $.ajax({
        type: "POST",
        url: "/Project/ShowTeamOnCompany",
        contentType: "application/json; charset-utf-8",
        data: JSON.stringify({
            CompanyId: companyId,
            LocationId: locationId
        }),
        success: function (resp) {
            if (resp.error) {
                iziToast.error({ title: 'ERROR!', message: resp.message, position: 'bottomRight' });
                return;
            }
            $.each(resp.data, function (i, t) {
                $team.append($('<option>', { value: t.TeamId, text: t.TeamName }));
            });
            if (preselect) $team.val(preselect);
        },
        complete: function () { if (done) done(); }
    });
}

function trk_load_projects(k, preselect, done) {
    var c = TRK[k];
    var $p = $(c.project).empty().append('<option value="-1">' + c.projectText + '</option>');
    if (k === "add") $("#ls_ProjTracking_add_sdate, #ls_ProjTracking_add_edate").val("");

    var teamId = parseInt($(c.team).val(), 10);

    // Require Team for all modes.
    if (!(teamId > 0)) {
        if (done) done();
        return;
    }

    $.ajax({
        type: "POST",
        url: "/Project/ShowProjectForDropDownOnTeam",
        contentType: "application/json; charset-utf-8",
        data: JSON.stringify({
            TeamId: teamId,
            CompanyId: $(c.company).val() || -1,
            LocationId: $(c.location).val() || -1
        }),
        success: function (resp) {
            if (resp.error) {
                iziToast.error({ title: 'ERROR!', message: resp.message, position: 'bottomRight' });
                return;
            }
            trkProjects[k] = resp.data;
            $.each(resp.data, function (i, p) {
                $p.append($('<option>', { value: p.ProjectId, text: p.ProjectTitle }));
            });
            if (preselect) $p.val(preselect);
        },
        complete: function () { if (done) done(); }
    });
}


$.each(["filter", "add", "edit"], function (i, k) {
    var c = TRK[k];

    $(c.company).on("change", function () {
        // Clear children immediately so stale options don't linger
        $(c.location).empty().append('<option value="-1">' + c.locationText + '</option>');
        $(c.team).empty().append('<option value="-1">' + c.teamText + '</option>');
        $(c.project).empty().append('<option value="-1">' + c.projectText + '</option>');

        trk_load_locations(k, null, function () {
            trk_load_teams(k, null, function () { trk_load_projects(k); });
        });
    });

    $(c.location).on("change", function () {
        $(c.team).empty().append('<option value="-1">' + c.teamText + '</option>');
        $(c.project).empty().append('<option value="-1">' + c.projectText + '</option>');

        trk_load_teams(k, null, function () { trk_load_projects(k); });
    });

    $(c.team).on("change", function () {
        $(c.project).empty().append('<option value="-1">' + c.projectText + '</option>');
        trk_load_projects(k);
    });
});


//DropDown for Section

load_Sections_for_dropdown();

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
                $("#ls_add_ProjTracking_section").empty();
                $("#ls_edit_ProjTracking_section").empty();

                $("#ls_add_ProjTracking_section").append('<option value="-1">Select Section</option>');
                $("#ls_edit_ProjTracking_section").append('<option value="-1">Select Section</option>');

                $.each(resp.data, function (index, value) {
                    $("#ls_add_ProjTracking_section").append('<option value="' + value.Id + '">' + value.SectionName + '</option>');
                    $("#ls_edit_ProjTracking_section").append('<option value="' + value.Id + '">' + value.SectionName + '</option>');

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
            $("#ls_add_ProjTracking_section").attr("disabled", true);
            $("#ls_edit_ProjTracking_section").attr("disabled", true);
        },

        complete: function () {
            $("#ls_add_ProjTracking_section").attr("disabled", false);
            $("#ls_edit_ProjTracking_section").attr("disabled", false);
        }
    });
}

//DropDown for Teams

//load_teams_for_dropdown();

//function load_teams_for_dropdown() {
//    $.ajax({
//        type: "POST",
//        url: "/Team/ShowTeamForDropDown",
//        contentType: "application/json; charset-utf-8",
//        success: function (resp) {
//            if (resp.error) {
//                iziToast.error({
//                    title: 'ERROR!',
//                    message: resp.message,
//                    position: 'bottomRight'
//                });
//            }
//            else {
//                $("#ls_edit_ProjTracking_team").empty();

//                $("#ls_edit_ProjTracking_team").append('<option value="">Select Section</option>');

//                $.each(resp.data, function (index, value) {
//                    $("#ls_edit_ProjTracking_team").append('<option value="' + value.Id + '">' + value.TeamName + '</option>');

//                });
//            }
//        },

//        error: function (jqXHR, exception) {

//            var msg = '';
//            if (jqXHR.status == 0) {
//                msg = 'Not Connected.\nVerify Network.';
//            }
//            else if (jqXHR.status == 404) {
//                msg = 'Requested Page not FOUND. [ERROR:404]';
//            }
//            else if (jqXHR.status == 500) {
//                msg = 'Internal Server Error. [ERROR:500]';
//            }
//            else if (exception == 'parseerror') {
//                msg = 'Requested JSON parse failed.';
//            }
//            else if (exception == 'timeout') {
//                msg = 'Time Out Error.';
//            }
//            else if (exception == 'abort') {
//                msg = 'Ajax request aborted.';
//            }
//            else {
//                msg = 'Uncaught Error.\n + jqXHR.responseText';
//            }

//            iziToast.error({
//                title: 'error!',
//                message: msg,
//                position: 'bottomRight'
//            });
//        },
//    });
//}


//DropDown for Projects

//load_projects_for_dropdown();

//function load_projects_for_dropdown() {
//    $.ajax({
//        type: "POST",
//        url: "/Project/ShowProjectForDropDown",
//        contentType: "application/json; charset-utf-8",
//        success: function (resp) {
//            if (resp.error) {
//                iziToast.error({
//                    title: 'ERROR!',
//                    message: resp.message,
//                    position: 'bottomRight'
//                });
//            }
//            else {
//                $("#ls_edit_ProjTracking_project").empty();

//                $("#ls_edit_ProjTracking_project").append('<option value="">Select Section</option>');

//                $.each(resp.data, function (index, value) {
//                    $("#ls_edit_ProjTracking_project").append('<option value="' + value.Id + '">' + value.ProjectTitle + '</option>');

//                });
//            }
//        },

//        error: function (jqXHR, exception) {

//            var msg = '';
//            if (jqXHR.status == 0) {
//                msg = 'Not Connected.\nVerify Network.';
//            }
//            else if (jqXHR.status == 404) {
//                msg = 'Requested Page not FOUND. [ERROR:404]';
//            }
//            else if (jqXHR.status == 500) {
//                msg = 'Internal Server Error. [ERROR:500]';
//            }
//            else if (exception == 'parseerror') {
//                msg = 'Requested JSON parse failed.';
//            }
//            else if (exception == 'timeout') {
//                msg = 'Time Out Error.';
//            }
//            else if (exception == 'abort') {
//                msg = 'Ajax request aborted.';
//            }
//            else {
//                msg = 'Uncaught Error.\n + jqXHR.responseText';
//            }

//            iziToast.error({
//                title: 'error!',
//                message: msg,
//                position: 'bottomRight'
//            });
//        },

//        beforeSend: function () {
//            $("#ls_add_EmpInfo_section").attr("disabled", true);
//            $("#ls_edit_EmpInfo_section").attr("disabled", true);

//        },

//        complete: function () {
//            $("#ls_add_EmpInfo_section").attr("disabled", false);
//            $("#ls_edit_EmpInfo_section").attr("disabled", false);
//        }
//    });
//}



//Save

$("#ls_add_ProjTracking_modal_form").on("submit", function (e) {
    e.preventDefault();

    if (!validate_tracking_form($("#ls_add_ProjTracking_Company").val(), $("#ls_add_ProjTracking_Location").val(), $("#ls_add_ProjTracking_team").val(), $("#ls_add_ProjTracking_project").val(), $("#ls_add_ProjTracking_section").val(), $("#ls_ProjTracking_add_status").val())) return;

        json = {

            CompanyId: $("#ls_add_ProjTracking_Company").val() || -1,
            TeamId: $("#ls_add_ProjTracking_team").val() || -1,
            ProjectMasterId: $("#ls_add_ProjTracking_project").val() || -1,
            SectionId: $("#ls_add_ProjTracking_section").val() || -1,
            Remarks: $("#ls_ProjTracking_add_Remarks").val(),
            ProjectActiveStatus: $("#ls_ProjTracking_add_status").val(),
            StartDateStr: $("#ls_ProjTracking_add_sdate").val(),
            EndDateStr: $("#ls_ProjTracking_add_edate").val(),
            DataCollecting: $("#ls_add_ProjTracking_dataColl").val(),
            TargetSetting: $("#ls_add_ProjTracking_target").val(),
            SOPformalization: $("#ls_add_ProjTracking_sopF").val(),
            SOPactivation: $("#ls_add_ProjTracking_sopAct").val(),
            ProjectImprovmentBefore: $("#ls_add_ProjTracking_before").val(),
            ProjectImprovmentAfter: $("#ls_add_ProjTracking_after").val(),

            //New
             DevelopedSituation: $("#ls_add_ProjTracking_devSituation").val(),
             AuditVerifiedTangibleProfit: $("#ls_add_ProjTracking_auditProfit").val(),
             AuditedOnStr: $("#ls_ProjTracking_add_auditedOn").val(),
             TargetVsAchievement: $("#ls_add_ProjTracking_targetVsAch").val(),
             Achieved: $("#ls_add_ProjTracking_achieved").val()
    }

    var formData = new FormData();

        $.each(["DevelopedSituation", "AuditVerifiedTangibleProfit", "AuditedOnStr", "TargetVsAchievement", "Achieved"], function (i, k) {
                formData.append(k, json[k]);
            });

    formData.append("CompanyId", json.CompanyId);
    formData.append("TeamId", json.TeamId);
    formData.append("ProjectMasterId", json.ProjectMasterId);
    formData.append("SectionId", json.SectionId);
    formData.append("Remarks", json.Remarks);
    formData.append("ProjectActiveStatus", json.ProjectActiveStatus );
    formData.append("StartDateStr", json.StartDateStr);
    formData.append("EndDateStr", json.EndDateStr);
    formData.append("DataCollecting", json.DataCollecting );
    formData.append("TargetSetting", json.TargetSetting );
    formData.append("SOPformalization", json.SOPformalization );
    formData.append("SOPactivation", json.SOPactivation );
    formData.append("ProjectImprovmentBefore", json.ProjectImprovmentBefore );
    formData.append("ProjectImprovmentAfter", json.ProjectImprovmentAfter );

    for (let i = 0; i < $("#ls_add_project_attachment")[0].files.length; i++) {
        formData.append("Files", $("#ls_add_project_attachment")[0].files[i]);
    }

    $.ajax({
        url: '/ProjectTracking/AddProjectTracking',
        type: "POST",
        data: formData,
        contentType: false,
        processData: false,
        beforeSend: function ()
        {
            $("#ls_ProjTracking_loading_spinner").show();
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
            $("#ls_ProjTracking_loading_spinner").hide();
        }
    });
});


load_projectStausTracking_table(1);

function load_projectStausTracking_table() {

    json = {

        CompanyId: $("#ls_filter_ProjTracking_Company").val() || -1,
        LocationId: $("#ls_filter_ProjTracking_Location").val() || -1,
        TeamId: $("#ls_project_filter_teamName").val() || -1,
        ProjectMasterId: $("#ls_project_filter_title").val() || -1,
        ProjectActiveStatus: $("#ls_project_filter_status").val()
    };

    //console.log("testjson", json);

    $.ajax({
        type: "POST",
        url: "/ProjectTracking/ShowProjectTracking",
        data: JSON.stringify(json),
        contentType: "application/json; charset-utf-8",

        beforeSend: function () {
            $("#ls_ProjTracking_loading_spinner").show();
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
                show_projectStausTracking_list(resp);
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
            $("#ls_ProjTracking_loading_spinner").hide();
        }
    });
}

function show_projectStausTracking_list(resp) {

    $("#ls_ProjTracking_table_tbody").empty();

    if (resp.data.length <= 0) {
        iziToast.warning({
            title: 'Warning!',
            message: "Data Not Available",
            position: 'bottomRight'
        });
    }

    $.each(resp.data, function (index, value) {
        var slnocell = $("<td>").append(index + 1);

        var companyName = $("<td>").append(value.CompanyName);
        var locationName = $("<td>").append(value.LocationName);
        var teamName = $("<td>").append(value.TeamName);
        var projectName = $("<td>").append(value.ProjectTitle);
        var sectName = $("<td>").append(value.SectionName);

        let sDate = value.StartDate;
        if (sDate == null) {
            sDate = " ";
        }
        else {
            sDate = value.StartDate;
        }
        var StartDate = $("<td>").append(convertJsonDate(sDate));

        let eDate = value.EndDate;
        if (eDate == null) {
            eDate = " ";
        }
        else {
            eDate = value.EndDate;
        }
        var EndDate = $("<td>").append(convertJsonDate(eDate));

        let DC1 = value.DataCollecting;
        if (DC1 == null) {
            DC1 = " ";
        }
        else {
            DC1 = value.DataCollecting;
        }
        var DC = $("<td>").append(DC1);

        let TS1 = value.TargetSetting;
        if (TS1 == null) {
            TS1 = " ";
        }
        else {
            TS1 = value.TargetSetting;
        }
        var TS = $("<td>").append(TS1);

        let SOPf1 = value.SOPformalization;
        if (SOPf1 == null) {
            SOPf1 = " ";
        }
        else {
            SOPf1 = value.SOPformalization;
        }
        var SOPf = $("<td>").append(SOPf1);

        let SOPa1 = value.SOPactivation;
        if (SOPa1 == null) {
            SOPa1 = " ";
        }
        else {
            SOPa1 = value.SOPactivation;
        }
        var SOPa = $("<td>").append(SOPa1);


        let PIb1 = value.ProjectImprovmentBefore;
        if (PIb1 == null) {
            PIb1 = " ";
        }
        else {
            PIb1 = value.ProjectImprovmentBefore;
        }
        var PIb = $("<td>").append(PIb1);


        let PIa1 = value.ProjectImprovmentAfter;
        if (PIa1 == null) {
            PIa1 = " ";
        }
        else {
            PIa1 = value.ProjectImprovmentAfter;
        }
        var PIa = $("<td>").append(PIa1);

        let rem = value.Remarks;
        if (rem == null) {
            rem = " ";
        }
        else {
            rem = value.Remarks;
        }
        var Remarks = $("<td>").append(rem);

        var ProjectActiveStatus = $("<td>");

        if (value.ProjectActiveStatus == 1) {
            $("<div>").attr("class", "badge bg-success").append("Active").appendTo(ProjectActiveStatus);
        }
        else if (value.ProjectActiveStatus == 0) {
            $("<div>").attr("class", "badge bg-danger").append("Inactive").appendTo(ProjectActiveStatus);
        }
        else {
            $("<div>").attr("class", "badge bg-danger").append("-").appendTo(ProjectActiveStatus);
        }

        var iconcell = $("<td>");
        var icondiv = $("<div>").attr("class", "d-flex justify-content-center").appendTo(iconcell);
        var editicon = $("<i>").attr({
            "class": "e-btn bi-pen-fill text-white bg-warning rounded-circle shadow",
            "style": "font-size: 18px; padding:10px; cursor: pointer; border: 2px solid white;",
            "title": "Edit Project Tracking"
        }).appendTo(icondiv);
        var deleteicon = $("<i>").attr({
            "class": "e-btn bi-trash-fill text-white bg-danger rounded-circle shadow",
            "style": "font-size: 18px; padding:10px; cursor: pointer; border: 2px solid white;",
            "title": "Delete Project Tracking"
        }).appendTo(icondiv);

        $("<tr>").attr("class", "text-center").append(slnocell, companyName, locationName, teamName, projectName, sectName,
            StartDate, EndDate, DC, TS, SOPf, SOPa, PIb, PIa,
            Remarks, ProjectActiveStatus, iconcell).appendTo("#ls_ProjTracking_table_tbody");

        (function ($) {
            editicon.on("click", function (e) {
                e.preventDefault();
                //console.log(value);

                $("#ls_edit_ProjTracking_modal_form").removeClass('was-validated');
                $("#ls_edit_project_attachment").val("");
                $("#ls_edit_ProjTracking_modal").modal("show");

                var ec = TRK.edit;
                $("#ls_edit_ProjTracking_Location").empty().append('<option value="-1">' + ec.locationText + '</option>');
                $("#ls_edit_ProjTracking_team").empty().append('<option value="-1">' + ec.teamText + '</option>');
                $("#ls_edit_ProjTracking_project").empty().append('<option value="-1">' + ec.projectText + '</option>');

                $(".uploaded-design").empty();

                $("#ls_ProjTracking_edit_status").data("Id", value.Id);
                $("#ls_edit_ProjTracking_Company").val(value.CompanyId);
                trk_load_locations("edit", value.LocationId, function () {
                        trk_load_teams("edit", value.TeamId, function () {
                                trk_load_projects("edit", value.ProjectMasterId);
                            });
                    });

                $("#ls_edit_ProjTracking_section").val(value.SectionId);
                $("#ls_ProjTracking_edit_sdate").val(convertJsonDate(value.StartDate));
                $("#ls_ProjTracking_edit_edate").val(convertJsonDate(value.EndDate));
                $("#ls_ProjTracking_edit_Remarks").val(value.Remarks);
                $("#ls_ProjTracking_edit_status").val(value.ProjectActiveStatus);
                $("#ls_edit_ProjTracking_dataColl").val(value.DataCollecting);
                $("#ls_edit_ProjTracking_target").val(value.TargetSetting);
                $("#ls_edit_ProjTracking_sopF").val(value.SOPformalization);
                $("#ls_edit_ProjTracking_sopAct").val(value.SOPactivation);
                $("#ls_edit_ProjTracking_before").val(value.ProjectImprovmentBefore);
                $("#ls_edit_ProjTracking_after").val(value.ProjectImprovmentAfter);


                $("#ls_edit_ProjTracking_devSituation").val(value.DevelopedSituation);
                $("#ls_edit_ProjTracking_auditProfit").val(value.AuditVerifiedTangibleProfit);
                $("#ls_ProjTracking_edit_auditedOn").val(convertJsonDate(value.AuditedOn));
               $("#ls_edit_ProjTracking_targetVsAch").val(value.TargetVsAchievement);
                $("#ls_edit_ProjTracking_achieved").val(value.Achieved);


                // new

                $(".uploaded-design").empty();

                $.each(value.FileAttData, function (index, _value)
                {

                    let btnGroupDiv = $("<div>").attr({ "class": "btn-group m-1", role: "group", id: "fileId-" + _value.Id });
                    let btnGroupAnc = $("<a>").attr({ "class": "btn btn-primary", href: _value.location, target: "_blank", "data-id": _value.Id }).appendTo(btnGroupDiv);
                    let btnGroupAncIcon = $("<i>").attr({ "class": "bi bi-file-earmark" }).appendTo(btnGroupAnc);

                    let btnGroupButton = $("<button>").attr({ "class": "btn btn-danger fileBtn", type: "button" }).appendTo(btnGroupDiv);
                    let btnGroupButtonIcon = $("<i>").attr({ "class": "bi bi-trash" }).appendTo(btnGroupButton);

                    $(".uploaded-design").append(btnGroupDiv);



                    (function ($) {
                        btnGroupButton.on('click', function () {
                                $("#delete_File_modal").modal("show");
                            $("#delete_File_id_hidden").data("Id", _value.Id);   
                            $("#delete_File_id_hidden").data("Files", value.FileAttData);
                        });
                    })(jQuery);
                });

            });

            deleteicon.on("click", function (e) {
                e.preventDefault();

                $("#ls_delete_ProjTracking_modal").modal("show");
                $("#ls_delete_ProjTracking_id_hidden").data("Id", value.Id);
            });

        })(jQuery);
    });

}

//Delete File in Edit Mode

$("#delete_File_modal_form").on("submit", function (e) {
    e.preventDefault();

    json = {
        Id: $("#delete_File_id_hidden").data('Id'),
    };
    $.ajax({
        type: "POST",
        url: "/ProjectTracking/DeleteProjectTrackingFile",
        contentType: "application/json; charset-utf-8",
        data: JSON.stringify(json),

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
                    title: 'File Removed!',
                    message: resp.message,
                    position: 'bottomRight'
                });

                var deletedFileId = $("#delete_File_id_hidden").data('Id');
                var fileBtnGroup = $("#fileId-" + deletedFileId);

                fileBtnGroup.remove();
                var files = $("#delete_File_id_hidden").data("Files") || [];
                var position = files.findIndex(function (f) { return f.Id == deletedFileId; });
                if (position >= 0) files.splice(position, 1);

                $("#delete_File_modal").modal('hide');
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
        }
    });
});


//Filter

$("#ls_ProjTracking_filter_form").on('keyup keypress', function (e) {
    var keyCode = e.keyCode || e.which;
    if (keyCode == 13) {
        e.preventDefault();
        return false;
    }
})

$("#ls_filter_btn").on("click", function (e) {
    e.preventDefault();
    load_projectStausTracking_table(1);
});



//Delete

$("#ls_delete_ProjTracking_modal_form").on("submit", function (e) {
    e.preventDefault();

    if ($("#ls_delete_ProjTracking_modal_form")[0].checkValidity() == false) {
        event.stopPropagation();
    }

    else {
        json = {
            id: $("#ls_delete_ProjTracking_id_hidden").data("Id"),
        };

        $.ajax({
            type: "POST",
            url: "/ProjectTracking/DeleteProjectTracking",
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
                    $("#ls_delete_ProjTracking_modal").modal("hide");
                    iziToast.success({
                        title: 'Deleted!',
                        message: resp.message,
                        position: 'bottomRight'
                    });

                    load_projectStausTracking_table();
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
                $("#ls_ProjTracking_loading_spinner").show();
            },

            complete: function () {
                $("#ls_ProjTracking_loading_spinner").hide();
            }

        });
    }
});




//Edit

$("#ls_edit_ProjTracking_modal_form").on("submit", function (e) {

    e.preventDefault();

    if (!validate_tracking_form($("#ls_edit_ProjTracking_Company").val(), $("#ls_edit_ProjTracking_Location").val(), $("#ls_edit_ProjTracking_team").val(), $("#ls_edit_ProjTracking_project").val(), $("#ls_edit_ProjTracking_section").val(), $("#ls_ProjTracking_edit_status").val())) {
                return;
         }

    else {

        json = {

            CompanyId: $("#ls_edit_ProjTracking_Company").val() || -1,
            TeamId: $("#ls_edit_ProjTracking_team").val() || -1,
            ProjectMasterId: $("#ls_edit_ProjTracking_project").val() || -1,
            SectionId: $("#ls_edit_ProjTracking_section").val() || -1,
            Remarks: $("#ls_ProjTracking_edit_Remarks").val(),
            ProjectActiveStatus: $("#ls_ProjTracking_edit_status").val(),
            StartDateStr: $("#ls_ProjTracking_edit_sdate").val(),
            EndDateStr: $("#ls_ProjTracking_edit_edate").val(),
            DataCollecting: $("#ls_edit_ProjTracking_dataColl").val(),
            TargetSetting: $("#ls_edit_ProjTracking_target").val(),
            SOPformalization: $("#ls_edit_ProjTracking_sopF").val(),
            SOPactivation: $("#ls_edit_ProjTracking_sopAct").val(),
            ProjectImprovmentBefore: $("#ls_edit_ProjTracking_before").val(),
            ProjectImprovmentAfter: $("#ls_edit_ProjTracking_after").val(),
            Id: $("#ls_ProjTracking_edit_status").data("Id"),

            DevelopedSituation: $("#ls_edit_ProjTracking_devSituation").val(),
            AuditVerifiedTangibleProfit: $("#ls_edit_ProjTracking_auditProfit").val(),
            AuditedOnStr: $("#ls_ProjTracking_edit_auditedOn").val(),
            TargetVsAchievement: $("#ls_edit_ProjTracking_targetVsAch").val(),
            Achieved: $("#ls_edit_ProjTracking_achieved").val()
        }

        var formData = new FormData();

            $.each(["DevelopedSituation", "AuditVerifiedTangibleProfit", "AuditedOnStr", "TargetVsAchievement", "Achieved"], function (i, k) {
                    formData.append(k, json[k]);
                });

        formData.append("CompanyId", json.CompanyId);
        formData.append("TeamId", json.TeamId);
        formData.append("ProjectMasterId", json.ProjectMasterId);
        formData.append("SectionId", json.SectionId);
        formData.append("Remarks", json.Remarks);
        formData.append("ProjectActiveStatus", json.ProjectActiveStatus);
        formData.append("StartDateStr", json.StartDateStr);
        formData.append("EndDateStr", json.EndDateStr);
        formData.append("DataCollecting", json.DataCollecting);
        formData.append("TargetSetting", json.TargetSetting);
        formData.append("SOPformalization", json.SOPformalization);
        formData.append("SOPactivation", json.SOPactivation);
        formData.append("ProjectImprovmentBefore", json.ProjectImprovmentBefore);
        formData.append("ProjectImprovmentAfter", json.ProjectImprovmentAfter);
        formData.append("Id", json.Id);

        for (let i = 0; i < $("#ls_edit_project_attachment")[0].files.length; i++) {
            formData.append("Files", $("#ls_edit_project_attachment")[0].files[i]);
        }

        //console.log("jsonEdit", json);

        $.ajax({
            type: "POST",
            url: "/ProjectTracking/UpdateProjectTracking",
            data: formData,
            contentType: false,
            processData: false,

            success: function (resp) {
                if (resp.error) {
                    iziToast.error({
                        title: 'ERROR!',
                        message: resp.message,
                        position: 'bottomRight'
                    });
                }

                else {
                    $("#ls_edit_ProjTracking_modal").modal("hide");

                    iziToast.success({
                        title: 'Updated Successfully!',
                        message: resp.message,
                        position: 'bottomRight'
                    });

                    load_projectStausTracking_table();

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
                $("#ls_ProjTracking_loading_spinner").show();
            },

            complete: function () {
                $("#ls_ProjTracking_loading_spinner").hide();
            }
        });
    }
});

