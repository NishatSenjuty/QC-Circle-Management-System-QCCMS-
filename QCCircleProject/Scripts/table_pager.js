// Shows 10 rows at a time on the Team and Tracking lists.
$(function () {
    var pageSize = 10;
    var tables = {
        ls_team: "team_table_tbody",
        ls_ProjTracking: "ls_ProjTracking_table_tbody"
    };

    // A class is used instead of inline style so Excel Download still gets every row.
    $("head").append("<style>.pager-hidden{display:none}</style>");

    $.each(tables, function (prefix, tbodyId) {
        var number = $("#" + prefix + "_pagination_page_no");
        var input = $("#" + prefix + "_pagination_page_no_input");
        var tbody = document.getElementById(tbodyId);
        if (!number.length || !tbody) return;

        var page = 1;

        function show(wanted) {
            var rows = $(tbody).children("tr");
            var pages = Math.max(1, Math.ceil(rows.length / pageSize));
            page = Math.min(Math.max(parseInt(wanted, 10) || 1, 1), pages);
            rows.addClass("pager-hidden").slice((page - 1) * pageSize, page * pageSize).removeClass("pager-hidden");
            number.text(page);
        }

        $("#" + prefix + "_previous_list_click").on("click", function (e) { e.preventDefault(); show(page - 1); });
        $("#" + prefix + "_next_list_click").on("click", function (e) { e.preventDefault(); show(page + 1); });

        number.on("click", function (e) {
            e.preventDefault();
            number.addClass("display-none");
            input.val("").removeClass("display-none").focus();
        });

        function closeInput() {
            input.addClass("display-none");
            number.removeClass("display-none");
        }

        input.on("blur", closeInput).on("keydown", function (e) {
            if (e.keyCode === 13) { e.preventDefault(); show(input.val()); closeInput(); }
            else if (e.keyCode === 27) { closeInput(); }
        });

        // Start again from page 1 whenever the list is reloaded.
        new MutationObserver(function () { show(1); }).observe(tbody, { childList: true });
        show(1);
    });
});