// 網站主要 JavaScript 功能

$(document).ready(function() {
    // 圖片載入錯誤處理
    $('img').on('error', function() {
        if (!$(this).hasClass('error-handled')) {
            $(this).addClass('error-handled');
            $(this).attr('src', 'https://via.placeholder.com/300x450?text=No+Image');
        }
    });

    // 表單驗證增強
    $('form').on('submit', function(e) {
        var $form = $(this);
        var isValid = true;

        $form.find('input[required], textarea[required], select[required]').each(function() {
            if (!$(this).val()) {
                isValid = false;
                $(this).addClass('is-invalid');
            } else {
                $(this).removeClass('is-invalid');
            }
        });

        if (!isValid) {
            e.preventDefault();
            alert('請填寫所有必填欄位');
        }
    });

    // 移除驗證錯誤樣式
    $('input, textarea, select').on('input change', function() {
        $(this).removeClass('is-invalid');
    });

    // 平滑滾動
    $('a[href^="#"]').on('click', function(e) {
        var target = $(this.getAttribute('href'));
        if (target.length) {
            e.preventDefault();
            $('html, body').stop().animate({
                scrollTop: target.offset().top - 70
            }, 1000);
        }
    });

    // 確認對話框樣式
    $('form[onsubmit*="confirm"]').on('submit', function(e) {
        if (!confirm('確定要執行此操作嗎？')) {
            e.preventDefault();
        }
    });
});
