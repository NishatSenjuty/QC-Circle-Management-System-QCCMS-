let G_Data = null;

// ---- Loader (toggles d-none on the spinner under the table) ----
function ShowTableOverlay() { $("#tableOverlayLoader").removeClass("d-none"); }
function HideTableOverlay() { $("#tableOverlayLoader").addClass("d-none"); }

// ---- Toast wrapper: point this at whatever toast your template uses ----
function ShowToast(type, message) {
    if (typeof toastr !== "undefined") {
        toastr[type](message);   // type: success | error | warning
    } else {
        alert(message);
    }
}

function EscapeHtml(value) {
    return $("<div>").text(value == null ? "" : value).html();
}

// ---- Preview ----
$("#btnPreview").on("click", function () {

    const fileInput = document.getElementById("Employee_file");

    if (fileInput.files.length == 0) {
        ShowToast("warning", "Please select a file to preview");
        return;
    }

    $("#tblView tbody").empty();
    ShowTableOverlay();

    const formData = new FormData();
    formData.append("file", fileInput.files[0]);

    fetch("/api/peoplesHR/excel/data/preview", {
        method: "POST",
        body: formData
    })
             .then(async response => {
                     const data = await response.json().catch(() => null);
                    if (!response.ok) {
                             throw new Error(data && data.message ? data.message : "Request failed (HTTP " + response.status + ")");
                         }
                    return data;
                 })
        .then(data => {
            G_Data = data.data;
            ShowData(data.data);
            fileInput.value = "";
        })
        .catch(err => {
            HideTableOverlay();
            ShowToast("error", err.message);
        });
});

function ShowData(response) {

    if (!response || response.length == 0) {
        HideTableOverlay();
        ShowToast("warning", "No data found.");
        return;
    }

    const statusMap = {
        Active: "bg-secondary",
        Inactive: "bg-light text-dark",
        Delete: "bg-danger"
    };

    const syncStatusMap = {
        NEW: "bg-primary",
        UPDATE: "bg-warning",
        EXISTING: "bg-danger"
    };

    let html = "";

    response.forEach((x, i) => {

        const status = (x.status || "").trim();
        const syncStatus = (x.syncStatus || "").trim();
        const joinDate = x.joinDate ? new Date(x.joinDate).toLocaleDateString("en-GB") : "";

        html += `
        <tr>
            <td>${i + 1}</td>
            <td>${EscapeHtml(x.sourceName)}</td>
            <td>${EscapeHtml(x.companyName)}</td>
            <td>${EscapeHtml(x.departmentName)}</td>
            <td>${EscapeHtml(x.empId)}</td>
            <td>${EscapeHtml(x.name)}</td>
            <td>${EscapeHtml(x.phone)}</td>
            <td>${joinDate}</td>
            <td><span class="badge rounded-pill ${statusMap[status] || "bg-secondary"}">${EscapeHtml(status)}</span></td>
            <td><span class="badge rounded-pill ${syncStatusMap[syncStatus] || "bg-secondary"}">${EscapeHtml(syncStatus)}</span></td>
        </tr>`;
    });

    $("#tblView tbody").html(html);
    HideTableOverlay();
    ShowToast("success", "Data previewed successfully!");
}

// ---- Sync ----
$("#btnSync").on("click", function () {

    if (G_Data == null || G_Data.length == 0) {
        ShowToast("warning", "Please preview a file before syncing");
        return;
    }

    ShowTableOverlay();

    fetch("/api/peoplesHR/excel/data/sync", {
        method: "POST",
        headers: {
            "Content-Type": "application/json; charset=utf-8"
        },
        body: JSON.stringify({ Data: G_Data })
    })
        .then(response => {
            if (!response.ok) {
                throw new Error("Failed to submit");
            }
            return response.json();
        })
        .then(data => {
            HideTableOverlay();
            if (data.success) {
                G_Data = null;
                $("#tblView tbody").empty();
                ShowToast("success", data.message);
            } else {
                ShowToast("error", data.message || "Sync failed");
            }
        })
        .catch(() => {
            HideTableOverlay();
            ShowToast("error", "Something went wrong");
        });
});