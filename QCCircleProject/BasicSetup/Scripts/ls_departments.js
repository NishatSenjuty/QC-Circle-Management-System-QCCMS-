

//Function For Departments Page - Add Department Button - Show Add Department Modal Page *

$("#ls_add_department_btn").on("click", function () {
    $("#ls_add_department_modal").modal("show");
    $("#ls_add_department_modal_form").trigger("reset");
    $("#ls_add_department_modal_form").removeClass('was-validated');
});


// Function For Departments Page - Saving New Departments in database *

$("#ls_add_department_modal_form").on("submit", function (e)
{
    e.preventDefault();

    if ($('#ls_add_department_modal_form')[0].checkValidity() == false) {
        event.stopPropagation();
    }

    else {
        json = {
            Name: $("#ls_add_department_name").val(),
            ActiveStatus: $("#ls_add_department_status").val(),

        };
        $.ajax({
            url: '/Departments/AddDepartment',
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(json),
            beforeSend: function () {
                $("#ls_department_loading_spinner").show();
            },
            success: function (resp) {
              //  alert('ok1');
                if (resp.error) {
                    iziToast.error({
                        title: 'error!',
                        message: resp.message,
                        position: 'bottomRight'
                    });
                }

                else {
                    //console.log("test", resp);

                    $("#ls_add_department_modal").modal("hide");
                    iziToast.success({
                        title: 'Saved Successfully!',
                        message: resp.message,
                        position: 'bottomRight'
                    });

                    load_department_table(1);

                    $("#ls_add_department_modal_form").removeClass('was-validated');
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
                $("#ls_department_loading_spinner").hide();
            }

        });
    }

});

//Function For Departments Page - Showing department Table View
load_department_table(1);

function load_department_table() {
    //alert('ok1');

    $.ajax({
        type: "POST",
        url: "/Departments/ShowDepartments",
        contentType: "application/json; charset-utf-8",

        beforeSend: function () {
            $("#ls_department_loading_spinner").show()
        },

        success: function (resp) {
            //alert('ok2');
            if (resp.error) {
                iziToast.error({
                    title: 'ERROR!',
                    message: resp.message,
                    position: 'bottomRight'
                });
            }
            else {
                //console.log("test", resp);
                show_department_list(resp);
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
            $("#ls_department_loading_spinner").hide();
        }
    });
}

//Function For Departments Page - Shows data on designation table

function show_department_list(resp) {
    //alert('ok5');
    $("#ls_department_table_tbody").empty();
    $("#ls_department_table").DataTable().clear().destroy();

    if (resp.data.length <= 0) {
        iziToast.warning({
            title: 'Warning!',
            message: "Data Not Available",
            position: 'bottomRight'
        });
    }

    $.each(resp.data, function (index, value) {
        var slnocell = $("<td>").append(index + 1);
        //var slnocell = $("<td>").attr("scope", "row").append(sl += 1);

        var Name = $("<td>").append(value.Name);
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
            "title": "Edit Department"
        }).appendTo(icondiv);
        var deleteicon = $("<i>").attr({
            "class": "e-btn bi-trash-fill text-white bg-danger rounded-circle shadow",
            "style": "font-size: 18px; padding:10px; cursor: pointer; border: 2px solid white;",
            "title": "Delete Department"
        }).appendTo(icondiv);

        $("<tr>").attr("class", "text-center").append(slnocell, Name, ActiveStatus, iconcell).appendTo("#ls_department_table_tbody");

        (function ($) {
            editicon.on("click", function (e) {
                e.preventDefault();
                //console.log(value);
                $("#ls_edit_department_modal").modal("show");
                $("#ls_edit_department_name").data("Id", value.Id);
                $("#ls_edit_department_name").val(value.Name);
                $("#ls_edit_department_Id").val(value.Id);
                $("#ls_edit_department_status").val(value.ActiveStatus);
            });
            deleteicon.on("click", function (e) {
                e.preventDefault();

                $("#ls_delete_department_modal").modal("show");
                $("#ls_delete_department_id_hidden").data("Id", value.Id);
            });
        })(jQuery);
    });

    let jquery_datatable = $("#ls_department_table").DataTable();
}

//Function for Departments Page - Delete Department by Delete Button Icon in Action on Department List Table *

$("#ls_delete_department_modal_form").on("submit", function (e) {
    e.preventDefault();

    if ($("#ls_delete_department_modal_form")[0].checkValidity() == false) {
        event.stopPropagation();
    }

    else {
        //alert('ok1');
        json = {
            id: $("#ls_delete_department_id_hidden").data("Id"),
        };

        $.ajax({
            type: "POST",
            url: "/Departments/DeleteDepartment",
            contentType: "application/json; charset-utf-8",
            data: JSON.stringify(json),

            success: function (resp) {
                //alert('ok2');
                if (resp.error) {
                    iziToast.error({
                        title: 'ERROR!',
                        message: resp.message,
                        position: 'bottomRight'
                    });
                }

                else {
                    $("#ls_delete_department_modal").modal("hide");
                    iziToast.success({
                        title: 'Deleted!',
                        message: resp.message,
                        position: 'bottomRight'
                    });

                    load_department_table();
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
                $("#ls_department_loading_spinner").show();
            },

            complete: function () {
                $("#ls_department_loading_spinner").hide();
            }

        });
    }
});

//Function for Departments Page - Edit Department by Edit Button Icon in Action on Department List Table *
$("#ls_edit_department_modal_form").on("submit", function (e) {
    e.preventDefault();

    if ($("#ls_edit_department_modal_form")[0].checkValidity() == false) {
        event.stopPropagation();
    }

    else {
        // alert('ok1');
        json = {

            Id: $("#ls_edit_department_Id").val(),
            Name: $("#ls_edit_department_name").val(),
            ActiveStatus: $("#ls_edit_department_status").val(),

        };

        //console.log(json);

        $.ajax({
            type: "POST",
            url: "/Departments/EditDepartment",
            contentType: "application/json; charset-utf-8",
            data: JSON.stringify(json),


            success: function (resp) {
                //alert('ok2');
                if (resp.error) {
                    iziToast.error({
                        title: 'ERROR!',
                        message: resp.message,
                        position: 'bottomRight'
                    });
                }

                else {
                    $("#ls_edit_department_modal").modal("hide");
                    iziToast.success({
                        title: 'Updated Successfully!',
                        message: resp.message,
                        position: 'bottomRight'
                    });

                    load_department_table();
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
                $("#ls_department_loading_spinner").show();
            },

            complete: function () {
                $("#ls_department_loading_spinner").hide();
            }
        });
    }
});


