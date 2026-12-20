// ================================================================
//  TrendSepet - Kullanıcı arayüzü AJAX işlemleri (jQuery)
// ================================================================

// Tüm AJAX isteklerine anti-forgery token ekle
var afToken = $('#__AjaxAntiForgeryForm input[name="__RequestVerificationToken"]').val();
$.ajaxSetup({ headers: { "RequestVerificationToken": afToken } });

// Sağ altta bildirim (toast) göster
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
    var toast = new bootstrap.Toast($toast[0], { delay: 3000 });
    toast.show();
    $toast.on("hidden.bs.toast", function () { $toast.remove(); });
}

function setCartCount(count) {
    var $badge = $("#cartCount");
    $badge.text(count);
    $badge.toggleClass("d-none", !count);
    $badge.addClass("bump");
    setTimeout(function () { $badge.removeClass("bump"); }, 300);
}

$(function () {
    // Sayfa açılınca sepet adedini getir
    $.get("/Cart/Count", function (res) { setCartCount(res.count); });

    // ---------- Sepete ekle ----------
    $(document).on("click", ".btn-add-cart", function () {
        var $btn = $(this);
        var qty = 1;
        var qtyInput = $btn.data("qty-input");
        if (qtyInput) qty = parseInt($(qtyInput).val() || "1");

        $btn.prop("disabled", true);
        $.post("/Cart/Add", { productId: $btn.data("id"), quantity: qty })
            .done(function (res) {
                if (res.success) {
                    showToast(res.message, "success");
                    setCartCount(res.count);
                } else if (res.requireLogin) {
                    showToast(res.message, "info");
                    setTimeout(function () { window.location.href = res.loginUrl; }, 1200);
                } else {
                    showToast(res.message, "danger");
                }
            })
            .fail(function () { showToast("Bir hata oluştu, lütfen tekrar deneyin.", "danger"); })
            .always(function () { $btn.prop("disabled", false); });
    });

    // ---------- Favoriye ekle / çıkar (kart ve detay sayfası) ----------
    $(document).on("click", ".btn-fav, .btn-fav-detail", function (e) {
        e.preventDefault();
        var $btn = $(this);
        $.post("/Favorite/Toggle", { productId: $btn.data("id") })
            .done(function (res) {
                if (res.requireLogin) {
                    showToast(res.message, "info");
                    setTimeout(function () { window.location.href = res.loginUrl; }, 1200);
                    return;
                }
                if (!res.success) { showToast(res.message, "danger"); return; }

                $btn.toggleClass("active", res.isFavorite);
                $btn.find("i").toggleClass("bi-heart-fill", res.isFavorite).toggleClass("bi-heart", !res.isFavorite);
                showToast(res.message, res.isFavorite ? "success" : "info");

                // Favorilerim sayfasındaysak kartı listeden kaldır
                if (!res.isFavorite && $("#favoriteList").length) {
                    $btn.closest(".fav-col").fadeOut(250, function () { $(this).remove(); });
                }
            })
            .fail(function () { showToast("Bir hata oluştu.", "danger"); });
    });

    // ---------- Sepet sayfası ----------
    function updateSummary(res) {
        $("#subTotal").text(res.subTotal);
        $("#shipping").text(res.shipping);
        $("#total").text(res.total);
        setCartCount(res.count);
        if (res.isEmpty) {
            $("#cartContent").remove();
            $("#emptyCart").removeClass("d-none");
        }
    }

    $(document).on("change", ".cart-qty", function () {
        var $input = $(this);
        var $row = $input.closest("tr");
        $.post("/Cart/UpdateQuantity", { id: $input.data("id"), quantity: $input.val() })
            .done(function (res) {
                if (!res.success) { showToast(res.message, "danger"); return; }
                $input.val(res.quantity);
                $row.find(".line-total").text(res.lineTotal);
                updateSummary(res);
                if (res.message) showToast(res.message, "info");
            })
            .fail(function () { showToast("Bir hata oluştu.", "danger"); });
    });

    $(document).on("click", ".cart-remove", function () {
        var $btn = $(this);
        if (!confirm("Ürünü sepetten çıkarmak istiyor musunuz?")) return;
        $.post("/Cart/Remove", { id: $btn.data("id") })
            .done(function (res) {
                if (!res.success) { showToast(res.message, "danger"); return; }
                $btn.closest("tr").fadeOut(250, function () { $(this).remove(); });
                updateSummary(res);
                showToast(res.message, "success");
            })
            .fail(function () { showToast("Bir hata oluştu.", "danger"); });
    });
});

// ================================================================
//  SignalR - üyeye kişisel canlı bildirimler
//  (ör: yönetici siparişin durumunu değiştirince anında toast çıkar)
// ================================================================
(function () {
    if (typeof signalR === "undefined") return;

    var connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/notification")
        .withAutomaticReconnect()
        .build();

    connection.on("ReceiveUserNotification", function (n) {
        showToast(n.title + ": " + n.message, "info");
        // Sipariş detay sayfasındaysak sayfayı yenile ki yeni durum görünsün
        if (n.url && location.pathname.toLowerCase() === n.url.toLowerCase()) {
            setTimeout(function () { location.reload(); }, 1500);
        }
    });

    connection.start().catch(function (err) { console.warn("SignalR bağlantısı kurulamadı:", err); });
})();
