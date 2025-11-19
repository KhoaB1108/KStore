/* Event Popup JavaScript */

(function($) {
    'use strict';

    // Mở popup với animation
    function openEventPopup() {
        var overlay = $('#eventPopupOverlay');
        var modal = $('#eventPopupModal');

        if (overlay.length === 0 || modal.length === 0) {
            return; // Popup không tồn tại
        }

        // Thêm class active để hiển thị
        overlay.addClass('active');
        modal.addClass('active');
        
        // Khóa scroll body
        $('body').css('overflow', 'hidden');
    }

    // Đóng popup với animation
    function closeEventPopup() {
        var overlay = $('#eventPopupOverlay');
        var modal = $('#eventPopupModal');

        if (overlay.length === 0 || modal.length === 0) {
            return;
        }

        // Thêm class closing để animation
        overlay.addClass('closing');
        modal.addClass('closing');

        // Sau khi animation hoàn thành, xóa class active
        setTimeout(function() {
            overlay.removeClass('active closing');
            modal.removeClass('active closing');
            
            // Bỏ khóa scroll body
            $('body').css('overflow', '');
            
            // Lưu thời gian đóng vào localStorage (trừ khi vừa đăng nhập)
            if (!(window.eventPopupConfig && window.eventPopupConfig.showOnLogin === true)) {
                saveCloseTime();
            }
        }, 300); // Thời gian animation
    }

    // Kiểm tra localStorage để tránh hiển thị lại quá nhiều (cho người chưa đăng nhập)
    function shouldShowPopup() {
        // Nếu có flag showOnLogin, luôn hiển thị (bỏ qua localStorage)
        if (window.eventPopupConfig && window.eventPopupConfig.showOnLogin === true) {
            return true;
        }
        
        // Kiểm tra localStorage cho người chưa đăng nhập
        var storageKey = 'eventPopupClosed';
        var closedTime = localStorage.getItem(storageKey);
        
        if (!closedTime) {
            return true; // Chưa đóng lần nào, hiển thị
        }

        // Kiểm tra thời gian đã trôi qua (24 giờ)
        var now = new Date().getTime();
        var closedTimestamp = parseInt(closedTime, 10);
        var hoursPassed = (now - closedTimestamp) / (1000 * 60 * 60);

        // Nếu đã qua 24 giờ, hiển thị lại
        return hoursPassed >= 24;
    }

    // Lưu thời gian đóng popup vào localStorage
    function saveCloseTime() {
        var storageKey = 'eventPopupClosed';
        var now = new Date().getTime();
        localStorage.setItem(storageKey, now.toString());
    }

    // Khởi tạo popup khi trang load
    function initEventPopup() {
        // Kiểm tra xem popup có tồn tại trong DOM không
        var overlay = $('#eventPopupOverlay');
        var modal = $('#eventPopupModal');
        
        if (overlay.length === 0 || modal.length === 0) {
            // Popup không tồn tại trong DOM, có thể do shouldShow = false
            // Không làm gì cả
            return;
        }

        // Kiểm tra xem có nên hiển thị popup không
        if (!shouldShowPopup()) {
            // Không hiển thị nếu đã đóng trong 24h (trừ khi vừa đăng nhập)
            return;
        }

        // Đợi SweetAlert đóng trước (timer: 2000ms) rồi mới hiển thị popup
        // Thêm buffer time 500ms để đảm bảo SweetAlert đã đóng hoàn toàn
        setTimeout(function() {
            openEventPopup();
        }, 2500); // Hiển thị sau 2.5 giây (sau khi SweetAlert đóng)
    }

    // Document ready
    $(document).ready(function() {
        // Đợi một chút để đảm bảo tất cả scripts đã load
        setTimeout(function() {
            // Khởi tạo popup
            initEventPopup();
        }, 100);

        // Đóng popup khi click nút đóng
        $(document).on('click', '#eventPopupClose, #eventPopupCloseBtn', function(e) {
            e.preventDefault();
            closeEventPopup();
        });

        // Đóng popup khi click overlay (ngoài modal)
        $(document).on('click', '#eventPopupOverlay', function(e) {
            if (e.target === this) {
                closeEventPopup();
            }
        });

        // Đóng popup khi nhấn phím Escape
        $(document).on('keydown', function(e) {
            if (e.key === 'Escape' || e.keyCode === 27) {
                var modal = $('#eventPopupModal');
                if (modal.hasClass('active')) {
                    closeEventPopup();
                }
            }
        });

        // Xử lý click nút "Xem ngay" - cho phép điều hướng bình thường
        $(document).on('click', '.event-popup-btn-primary', function(e) {
            // Cho phép điều hướng bình thường
        });
    });

    // Expose functions globally nếu cần
    window.openEventPopup = openEventPopup;
    window.closeEventPopup = closeEventPopup;

})(jQuery);
