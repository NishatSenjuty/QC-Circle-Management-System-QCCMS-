
$("#ls_Organizer_loading_spinner").hide();

//Date Picker JS part

function getCurrDate() {

    var today = new Date();
    var dd = String(today.getDate()).padStart(2, '0');
    var mm = String(today.getMonth() + 1).padStart(2, '0'); //January is 0!
    var yyyy = today.getFullYear();

    return dd + '/' + mm + '/' + yyyy;
}


$("#ls_add_Organizer_Date").datepicker({
    dateFormat: 'dd/mm/yy',
    changeMonth: true,
    changeYear: true,
    //minDate: new Date(),
    //maxDate: new Date(),
    //alert();

});

$("#ls_edit_Organizer_Date").datepicker({
    dateFormat: 'dd/mm/yy',
    changeMonth: true,
    changeYear: true,
    //minDate: new Date(),
    //maxDate: new Date(),
    //alert();

});



function convertJsonDate(date) {
    if (!date) return "";

    var fullDate = new Date(parseInt(date.substr(6)));
    var twoDigitMonth = (fullDate.getMonth() + 1) + ""; if (twoDigitMonth.length == 1) twoDigitMonth = "0" + twoDigitMonth;

    var twoDigitDate = fullDate.getDate() + ""; if (twoDigitDate.length == 1) twoDigitDate = "0" + twoDigitDate;
    return twoDigitDate + "/" + twoDigitMonth + "/" + fullDate.getFullYear();

}


$("#ls_add_Organizer_btn").on("click", function () {
    $("#ls_add_Organizer_modal").modal("show");
    $("#ls_add_Organizer_modal_form").trigger("reset");
    $("#ls_add_Organizer_modal_form").removeClass('was-validated');

    $("#ls_add_Organizer_Date").val(getCurrDate());
});


    load_organizer_table(1);

    function load_organizer_table() {

        $.ajax({
            type: "POST",
            url: "/Organizers/ShowOrganizers",
            contentType: "application/json; charset-utf-8",

            beforeSend: function () {
                $("#ls_Organizer_loading_spinner").show();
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
                    show_organizers_list(resp);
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
                $("#ls_Organizer_loading_spinner").hide();
            }
        });
}


function show_organizers_list(resp) {
    $("#ls_Organizer_table_tbody").empty();
    $("#ls_Organizer_table").DataTable().clear().destroy();

    if (resp.data.length <= 0) {
        iziToast.warning({
            title: 'Warning!',
            message: "Data Not Available",
            position: 'bottomRight'
        });
    }

    $.each(resp.data, function (index, value) {

        //console.log("test", resp.data);

        var slnocell = $("<td>").append(index + 1);
        var OrganizerName = $("<td>").append(value.OrganizerName);
        var Venue = $("<td>").append(value.Venue);
        var EventName = $("<td>").append(value.EventName);
        var EventDate = $("<td>").append(convertJsonDate(value.EventDate));

        let OrganizerType1 = value.OrganizerType;

        if (OrganizerType1 == 1) {
            OrganizerType1 = "External";
        }
        else if (OrganizerType1 == 2) {
            OrganizerType1 = "Internal";
        }

        var OrganizerType = $("<td>").append(OrganizerType1);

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
            "title": "Edit Company"
        }).appendTo(icondiv);
        var deleteicon = $("<i>").attr({
            "class": "e-btn bi-trash-fill text-white bg-danger rounded-circle shadow",
            "style": "font-size: 18px; padding:10px; cursor: pointer; border: 2px solid white;",
            "title": "Delete Company"
        }).appendTo(icondiv);

        $("<tr>").attr("class", "text-center").append(slnocell, OrganizerName, Venue, EventName, EventDate, OrganizerType, ActiveStatus, iconcell).appendTo("#ls_Organizer_table_tbody");

        (function ($) {
            editicon.on("click", function (e) {
                e.preventDefault();

                $("#ls_edit_Organizer_modal").modal("show");
                $("#ls_edit_Organizer_name").data("Id", value.Id);
                $("#ls_edit_Organizer_name").val(value.OrganizerName);

                $("#ls_edit_Organizer_venue").val(value.Venue);
                $("#ls_edit_Organizer_titlee").val(value.EventName);

                $("#ls_edit_Organizer_Date").val(convertJsonDate(value.EventDate)); 
                $("#ls_edit_Organizer_event").val(value.OrganizerType);
                $("#ls_edit_Organizer_status").val(value.ActiveStatus);
            });
            deleteicon.on("click", function (e) {
                e.preventDefault();

                $("#ls_delete_Organizer_modal").modal("show");
                $("#ls_delete_Organizer_id_hidden").data("Id", value.Id);
            });
        })(jQuery);
    });

    let jquery_datatable = $("#ls_Organizer_table").DataTable();
}


//Saving in database

$("#ls_add_Organizer_modal_form").on("submit", function (e) {
    e.preventDefault();

    json = {

        OrganizerName: $("#ls_add_Organizer_name").val(),
        Venue: $("#ls_add_Organizer_venue").val(),
        EventName: $("#ls_add_Organizer_titlee").val(),
        EventDateStr: $("#ls_add_Organizer_Date").val(),
        OrganizerType: $("#ls_add_Organizer_event").val(),
        ActiveStatus: $("#ls_add_Organizer_status").val()

        };
    //console.log("showjson", json);

        $.ajax({
            url: '/Organizers/SaveOrganizers',
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(json),
            beforeSend: function () {
                $("#ls_Organizer_loading_spinner").show();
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
                    $("#ls_add_Organizer_modal").modal("hide");
                    iziToast.success({
                        title: 'Saved Successfully!',
                        message: resp.message,
                        position: 'bottomRight'
                    });

                    load_organizer_table(1);

                    $("#ls_add_Organizer_modal_form").removeClass('was-validated');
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
                $("#ls_Organizer_loading_spinner").hide();
            }

        });
});


//Delete

$("#ls_delete_Organizer_modal_form").on("submit", function (e) {
    e.preventDefault();

        // alert('ok1');

        json = {
            id: $("#ls_delete_Organizer_id_hidden").data("Id"),
        };

        $.ajax({
            type: "POST",
            url: "/Organizers/DeleteOrganizers",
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
                    $("#ls_delete_Organizer_modal").modal("hide");
                    iziToast.success({
                        title: 'Deleted!',
                        message: resp.message,
                        position: 'bottomRight'
                    });

                    load_organizer_table();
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
                $("#ls_Organizer_loading_spinner").show();
            },

            complete: function () {
                $("#ls_Organizer_loading_spinner").hide();
            }

        });
});


$("#ls_edit_Organizer_modal_form").on("submit", function (e) {
    e.preventDefault();

        // alert('ok1');

    json = {

        id: $("#ls_edit_Organizer_name").data("Id"),
        OrganizerName: $("#ls_edit_Organizer_name").val(),
        Venue: $("#ls_edit_Organizer_venue").val(),
        EventName: $("#ls_edit_Organizer_titlee").val(),
        EventDateStr: $("#ls_edit_Organizer_Date").val(),
        OrganizerType: $("#ls_edit_Organizer_event").val(),
        ActiveStatus: $("#ls_edit_Organizer_status").val()

    };

     //console.log("showjson", json);

    $.ajax({
        type: "POST",
        url: "/Organizers/EditOrganizers",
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

                $("#ls_edit_Organizer_modal").modal("hide");
                iziToast.success({
                    title: 'Updated Successfully!',
                    message: resp.message,
                    position: 'bottomRight'
                });

                load_organizer_table();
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
            $("#ls_Organizer_loading_spinner").show();
        },

        complete: function () {
            $("#ls_Organizer_loading_spinner").hide();
        }
    });
});
