// ================================================================
//  TrendSepet - Yönetim paneli AJAX işlemleri (jQuery)
// ================================================================

var afToken = $('#__AjaxAntiForgeryForm input[name="__RequestVerificationToken"]').val();
$.ajaxSetup({ headers: { "RequestVerificationToken": afToken } });

function showToast(message, type) {
    type = type || "success";
    var icon = { success: "bi-check-circle-fill", danger: "bi-x-circle-fill", warning: "bi-exclamation-triangle-fill" }[type] || "bi-info-circle-fill";
    var $toast = $(
        '<div class="toast align-items-center text-bg-' + type + ' border-0" role="alert">' +
        '  <div class="d-flex">' +
        '    <div class="toast-body"><i class="bi ' + icon + ' me-2"></i></div>' +
        '    <button type="button" class="btn-close me-2 m-auto" data-bs-dismiss="toast"></button>' +
        '  </div>' +
        '</div>');
    $toast.find(".toast-body").append(document.createTextNode(message));
    $("#toastContainer").append($toast);
    var toast = new bootstrap.Toast($toast[0], { delay: 3500 });
    toast.show();
    $toast.on("hidden.bs.toast", function () { $toast.remove(); });
}

$(function () {

    // ---------- Aktif / Pasif / Öne çıkan anahtarları (AJAX) ----------
    $(document).on("change", ".js-toggle", function () {
        var $chk = $(this);
        var previous = !$chk.is(":checked");
        $chk.prop("disabled", true);

        $.post($chk.data("url"))
            .done(function (res) {
                if (res.success) {
                    showToast(res.message, "success");
                    var label = $chk.closest("td").find(".toggle-label");
                    if (label.length) label.text($chk.is(":checked") ? label.data("on") : label.data("off"));
                } else {
                    $chk.prop("checked", previous);
                    showToast(res.message, "danger");
                }
            })
            .fail(function () {
                $chk.prop("checked", previous);
                showToast("İşlem sırasında bir hata oluştu.", "danger");
            })
            .always(function () { $chk.prop("disabled", false); });
    });

    // ---------- Basit AJAX butonu (ör: kullanıcı kilidini aç) ----------
    $(document).on("click", ".js-post", function () {
        var $btn = $(this);
        if ($btn.data("confirm") && !confirm($btn.data("confirm"))) return;
        $.post($btn.data("url"))
            .done(function (res) {
                showToast(res.message, res.success ? "success" : "danger");
                if (res.success && $btn.data("remove-on-success")) $btn.fadeOut(200);
            })
            .fail(function () { showToast("İşlem sırasında bir hata oluştu.", "danger"); });
    });

    // ---------- Silme (AJAX) ----------
    $(document).on("click", ".js-delete", function () {
        var $btn = $(this);
        if (!confirm("'" + $btn.data("name") + "' silinecektir. Onaylıyor musunuz?")) return;

        $.post($btn.data("url"))
            .done(function (res) {
                if (res.success) {
                    $($btn.data("row")).fadeOut(300, function () { $(this).remove(); });
                    showToast(res.message, "success");
                } else {
                    showToast(res.message, "danger");
                }
            })
            .fail(function () { showToast("Silme sırasında bir hata oluştu.", "danger"); });
    });

    // ---------- Sipariş durumu değiştirme (AJAX) ----------
    $(document).on("change", ".js-order-status", function () {
        var $sel = $(this);
        var previous = $sel.data("current");
        var newText = $sel.find("option:selected").text();

        if (!confirm("Sipariş durumu '" + newText + "' olarak değiştirilsin mi?")) {
            $sel.val(previous);
            return;
        }

        $.post($sel.data("url"), { status: $sel.val() })
            .done(function (res) {
                if (res.success) {
                    $sel.data("current", $sel.val());
                    var badge = $sel.data("badge");
                    if (badge) {
                        $(badge).attr("class", "badge " + res.badgeClass).text(res.statusText);
                    }
                    showToast(res.message, "success");
                } else {
                    $sel.val(previous);
                    showToast(res.message, "danger");
                }
            })
            .fail(function () {
                $sel.val(previous);
                showToast("Durum güncellenemedi.", "danger");
            });
    });

    // ---------- Tablo içinde anlık arama ----------
    $("#tableSearch").on("keyup", function () {
        var term = $(this).val().toLocaleLowerCase("tr-TR");
        $("#dataTable tbody tr").each(function () {
            $(this).toggle($(this).text().toLocaleLowerCase("tr-TR").indexOf(term) > -1);
        });
    });
});

// ================================================================
//  SignalR - Yönetim paneli canlı bildirimleri
// ================================================================
var notifIcons = {
    order: "bi-receipt text-success",
    user: "bi-person-plus text-primary",
    review: "bi-star-half text-warning",
    message: "bi-envelope text-danger",
    stock: "bi-exclamation-triangle text-danger",
    info: "bi-info-circle text-info"
};
var unreadNotifications = 0;

function addNotification(n) {
    $("#notifEmpty").addClass("d-none");
    var $item = $('<a class="notif-item"></a>').attr("href", n.url || "#");
    $item.append($('<i class="bi"></i>').addClass(notifIcons[n.type] || notifIcons.info));
    var $body = $('<div class="flex-grow-1"></div>');
    $body.append($("<strong></strong>").text(n.title));
    $body.append($('<div class="small text-muted"></div>').text(n.message));
    $item.append($body);
    $item.append($('<small class="text-muted text-nowrap"></small>').text(n.time));
    $("#notifList").prepend($item);

    unreadNotifications++;
    $("#bellCount").text(unreadNotifications).removeClass("d-none");
    $("#bellBtn").addClass("ring");
    setTimeout(function () { $("#bellBtn").removeClass("ring"); }, 1000);
}

// Sayaçları ve menü rozetlerini sunucudan (AJAX) yeniden çeker
function refreshStats() {
    if (!window.adminUrls) return;
    $.getJSON(window.adminUrls.stats, function (data) {
        $("[data-stat-badge]").each(function () {
            var val = data[$(this).data("stat-badge")];
            $(this).text(val).toggleClass("d-none", !val);
        });
        $("[data-stat]").each(function () {
            var key = $(this).data("stat");
            if (data[key] !== undefined && $(this).text() != data[key]) {
                $(this).text(data[key]).addClass("flash");
                var el = $(this);
                setTimeout(function () { el.removeClass("flash"); }, 1200);
            }
        });
        $("#onlineVisitors").text(data.onlineVisitors);
        // Dashboard sayfası grafikleri bu olayı dinler
        $(document).trigger("stats:updated", [data]);
    });
}

$(function () {
    refreshStats();

    $("#clearNotifications").on("click", function (e) {
        e.preventDefault();
        $("#notifList .notif-item").remove();
        $("#notifEmpty").removeClass("d-none");
        unreadNotifications = 0;
        $("#bellCount").addClass("d-none");
    });
    $("#bellBtn").on("click", function () {
        unreadNotifications = 0;
        $("#bellCount").addClass("d-none");
    });

    if (typeof signalR === "undefined" || !window.adminUrls) return;

    var connection = new signalR.HubConnectionBuilder()
        .withUrl(window.adminUrls.hub)
        .withAutomaticReconnect()
        .build();

    // Yeni sipariş / üye / yorum / mesaj / kritik stok bildirimi
    connection.on("ReceiveNotification", function (n) {
        addNotification(n);
        showToast(n.title + ": " + n.message, n.type === "stock" ? "warning" : "info");
    });

    // Veriler değişti -> sayaçları yenile
    connection.on("DashboardChanged", function () {
        refreshStats();
    });

    // Sitedeki anlık ziyaretçi sayısı
    connection.on("OnlineCount", function (c) {
        $("#onlineVisitors").text(c.visitors);
        $("[data-stat=onlineVisitors]").text(c.visitors);
        $("[data-stat=onlineMembers]").text(c.members);
    });

    function setLive(ok, text) {
        $("#liveDot").toggleClass("on", ok);
        $("#liveText").text(text);
    }
    connection.onreconnecting(function () { setLive(false, "Yeniden bağlanıyor..."); });
    connection.onreconnected(function () { setLive(true, "Canlı bağlantı aktif"); refreshStats(); });
    connection.onclose(function () { setLive(false, "Bağlantı kesildi"); });

    connection.start()
        .then(function () { setLive(true, "Canlı bağlantı aktif"); })
        .catch(function (err) { setLive(false, "Bağlantı kurulamadı"); console.error(err); });
});
