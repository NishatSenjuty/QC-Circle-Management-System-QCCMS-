

//Function For Sections Page - Add Section Button - Show Add Section Modal Page *

$("#ls_add_Section_btn").on("click", function () {
    $("#ls_add_Section_modal").modal("show");
    $("#ls_add_Section_modal_form").trigger("reset");
    $("#ls_add_Section_modal_form").removeClass('was-validated');
});


// Function For Sections Page - Saving New Section in database *

$("#ls_add_Section_modal_form").on("submit", function (e) {
    e.preventDefault();

    if ($('#ls_add_Section_modal_form')[0].checkValidity() == false) {
        event.stopPropagation();
    }

    else {
        json = {
            SectionName: $("#ls_add_Section_name").val(),
            SectionActiveStatus: $("#ls_add_Section_status").val(),
        };
        $.ajax({
            url: '/Sections/AddSection',
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(json),
            beforeSend: function () {
                $("#ls_Section_loading_spinner").show();
            },
            success: function (resp) {
                //alert('ok1');
                if (resp.error) {
                    iziToast.error({
                        title: 'error!',
                        message: resp.message,
                        position: 'bottomRight'
                    });
                }

                else {
                    //console.log("test", resp);

                    $("#ls_add_Section_modal").modal("hide");
                    iziToast.success({
                        title: 'Saved Successfully!',
                        message: resp.message,
                        position: 'bottomRight'
                    });

                    load_Section_table(1);

                    $("#ls_add_Section_modal_form").removeClass('was-validated');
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
                $("#ls_Section_loading_spinner").hide();
            }

        });
    }

});

//Function For Sections Page - Showing Section Table View

load_Section_table(1);

function load_Section_table() {
    //alert();

    $.ajax({
        type: "POST",
        url: "/Sections/ShowSections",
        contentType: "application/json; charset-utf-8",

        beforeSend: function () {
            $("#ls_Section_loading_spinner").show()
        },

        success: function (resp) {
            //alert('ok');
            if (resp.error) {
                iziToast.error({
                    title: 'ERROR!',
                    message: resp.message,
                    position: 'bottomRight'
                });
            }
            else {
                //console.log("test", resp);
                show_Section_list(resp);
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
            $("#ls_Section_loading_spinner").hide();
        }
    });
}


//Function For Sections Page - Shows data on Section table

function show_Section_list(resp) {
    // alert('ok1');
    $("#ls_Section_table_tbody").empty();
    $("#ls_Section_table").DataTable().clear().destroy();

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
        var SectionName = $("<td>").append(value.SectionName);
        var SectionActiveStatus = $("<td>");

        if (value.SectionActiveStatus == 1) {
            $("<div>").attr("class", "badge bg-success").append("Active").appendTo(SectionActiveStatus);
        }
        else if (value.SectionActiveStatus == 0) {
            $("<div>").attr("class", "badge bg-danger").append("Inactive").appendTo(SectionActiveStatus);
        }
        else {
            $("<div>").attr("class", "badge bg-danger").append("-").appendTo(SectionActiveStatus);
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

        $("<tr>").attr("class", "text-center").append(slnocell, SectionName, SectionActiveStatus, iconcell).appendTo("#ls_Section_table_tbody");

        (function ($) {
            editicon.on("click", function (e) {
                e.preventDefault();
                //console.log(value);
                $("#ls_edit_Section_modal").modal("show");
                $("#ls_edit_Section_name").data("Id", value.Id);
                $("#ls_edit_Section_name").val(value.SectionName);
                $("#ls_edit_Section_Id").val(value.Id);
                $("#ls_edit_Section_status").val(value.SectionActiveStatus);
            });
            deleteicon.on("click", function (e) {
                e.preventDefault();

                $("#ls_delete_Section_modal").modal("show");
                $("#ls_delete_Section_id_hidden").data("Id", value.Id);
            });
        })(jQuery);
    });

    let jquery_datatable = $("#ls_Section_table").DataTable();
}


//Function for Sections Page - Delete Section by Delete Button Icon in Action on Section List Table *

$("#ls_delete_Section_modal_form").on("submit", function (e) {
    e.preventDefault();

    if ($("#ls_delete_Section_modal_form")[0].checkValidity() == false) {
        event.stopPropagation();
    }

    else {
        //alert('ok1');
        json = {
            id: $("#ls_delete_Section_id_hidden").data("Id"),
        };

        $.ajax({
            type: "POST",
            url: "/Sections/DeleteSection",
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
                    //alert('ok3');
                    $("#ls_delete_Section_modal").modal("hide");
                    iziToast.success({
                        title: 'Deleted!',
                        message: resp.message,
                        position: 'bottomRight'
                    });

                    load_Section_table();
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
                $("#ls_Section_loading_spinner").show();
            },

            complete: function () {
                $("#ls_Section_loading_spinner").hide();
            }

        });
    }
});



//Function for Sections Page - Edit Section by Edit Button Icon in Action on Section List Table *

$("#ls_edit_Section_modal_form").on("submit", function (e) {
    e.preventDefault();

    if ($("#ls_edit_Section_modal_form")[0].checkValidity() == false) {
        event.stopPropagation();
    }

    else {
        // alert('ok1');
        json = {
            Id: $("#ls_edit_Section_Id").val(),
            SectionName: $("#ls_edit_Section_name").val(),
            SectionActiveStatus: $("#ls_edit_Section_status").val(),
        };

        //console.log(json);

        $.ajax({
            type: "POST",
            url: "/Sections/EditSection",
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
                    $("#ls_edit_Section_modal").modal("hide");
                    iziToast.success({
                        title: 'Updated Successfully!',
                        message: resp.message,
                        position: 'bottomRight'
                    });

                    load_Section_table();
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
                $("#ls_Section_loading_spinner").show();
            },

            complete: function () {
                $("#ls_Section_loading_spinner").hide();
            }
        });
    }
});
