/* Size Guide Popup JavaScript */

(function($) {
    'use strict';

    // Open popup
    function openSizeGuide() {
        var overlay = $('#sizeGuideOverlay');
        var modal = $('#sizeGuideModal');
        
        overlay.addClass('active');
        modal.addClass('active');
        $('body').css('overflow', 'hidden');
    }

    // Close popup
    function closeSizeGuide() {
        var overlay = $('#sizeGuideOverlay');
        var modal = $('#sizeGuideModal');
        
        overlay.removeClass('active');
        modal.removeClass('active');
        $('body').css('overflow', '');
        
        // Reset recommendation form
        $('#userHeight').val('');
        $('#userWeight').val('');
        $('#recommendationResult').removeClass('active');
    }

    // Tab switching
    function switchTab(tabName) {
        // Remove active class from all tabs and contents
        $('.size-guide-tab').removeClass('active');
        $('.size-guide-tab-content').removeClass('active');
        
        // Add active class to selected tab and content
        $('.size-guide-tab[data-tab="' + tabName + '"]').addClass('active');
        $('#tab-' + tabName).addClass('active');
    }

    // Get size recommendation based on height and weight
    function getSizeRecommendation(height, weight) {
        if (!window.currentCategory || !window.currentCategory.recommendationRules) {
            return null;
        }

        var rules = window.currentCategory.recommendationRules;
        
        // Find matching rule
        for (var i = 0; i < rules.length; i++) {
            var rule = rules[i];
            if (height >= rule.minHeight && height <= rule.maxHeight &&
                weight >= rule.minWeight && weight <= rule.maxWeight) {
                return rule.size;
            }
        }

        // If no exact match, find closest based on height and weight
        var closestRule = null;
        var minDiff = Infinity;

        for (var i = 0; i < rules.length; i++) {
            var rule = rules[i];
            var heightMid = (rule.minHeight + rule.maxHeight) / 2;
            var weightMid = (rule.minWeight + rule.maxWeight) / 2;
            var diff = Math.abs(height - heightMid) + Math.abs(weight - weightMid);

            if (diff < minDiff) {
                minDiff = diff;
                closestRule = rule;
            }
        }

        if (closestRule) {
            return closestRule.size;
        }

        return null;
    }

    // Show recommendation
    function showRecommendation() {
        var height = parseInt($('#userHeight').val());
        var weight = parseInt($('#userWeight').val());

        if (!height || !weight) {
            alert('Vui lòng nhập đầy đủ chiều cao và cân nặng!');
            return;
        }

        if (height < 120 || height > 200) {
            alert('Chiều cao phải trong khoảng 120-200 cm!');
            return;
        }

        if (weight < 30 || weight > 150) {
            alert('Cân nặng phải trong khoảng 30-150 kg!');
            return;
        }

        var recommendedSize = getSizeRecommendation(height, weight);
        
        if (recommendedSize) {
            $('#recommendedSize').text('Size ' + recommendedSize + ' - Phù hợp với chiều cao ' + height + 'cm và cân nặng ' + weight + 'kg');
            $('#recommendationResult').addClass('active');
            
            // Scroll to result
            $('html, body').animate({
                scrollTop: $('#recommendationResult').offset().top - 100
            }, 300);
        } else {
            $('#recommendedSize').text('Không tìm thấy size phù hợp. Vui lòng thử lại hoặc liên hệ với chúng tôi để được tư vấn.');
            $('#recommendationResult').addClass('active');
        }
    }

    // Document ready
    $(document).ready(function() {
        // Open popup when help button is clicked
        $(document).on('click', '.size-guide-help-btn', function(e) {
            e.preventDefault();
            var categoryName = $(this).data('category') || '';
            
            // Initialize popup with category if function exists
            if (typeof window.initSizeGuidePopup === 'function') {
                window.initSizeGuidePopup(categoryName);
                // Store current category for recommendation
                var categoryData = window.sizeGuideData ? getCategoryFromName(categoryName, window.sizeGuideData) : null;
                window.currentCategory = categoryData;
            }
            
            openSizeGuide();
        });
        
        // Helper function to get category from name (from SizeGuidePopup.cshtml)
        function getCategoryFromName(categoryName, sizeGuideData) {
            if (!categoryName || !sizeGuideData) return sizeGuideData.default || null;
            
            var lowerName = categoryName.toLowerCase();
            if (lowerName.indexOf("áo") !== -1 || lowerName.indexOf("ao") !== -1 || lowerName.indexOf("shirt") !== -1 || lowerName.indexOf("top") !== -1) {
                return sizeGuideData.categories["Áo"] || sizeGuideData.default;
            } else if (lowerName.indexOf("quần") !== -1 || lowerName.indexOf("quan") !== -1 || lowerName.indexOf("pant") !== -1 || lowerName.indexOf("trouser") !== -1) {
                return sizeGuideData.categories["Quần"] || sizeGuideData.default;
            } else if (lowerName.indexOf("váy") !== -1 || lowerName.indexOf("vay") !== -1 || lowerName.indexOf("dress") !== -1 || lowerName.indexOf("skirt") !== -1) {
                return sizeGuideData.categories["Váy"] || sizeGuideData.default;
            }
            return sizeGuideData.default || null;
        }

        // Close popup when close button is clicked
        $(document).on('click', '#sizeGuideClose', function() {
            closeSizeGuide();
        });

        // Close popup when "Đã hiểu" button is clicked
        $(document).on('click', '#sizeGuideUnderstandBtn', function() {
            closeSizeGuide();
        });

        // Close popup when overlay is clicked
        $(document).on('click', '#sizeGuideOverlay', function(e) {
            if (e.target === this) {
                closeSizeGuide();
            }
        });

        // Tab switching
        $(document).on('click', '.size-guide-tab', function() {
            var tabName = $(this).data('tab');
            switchTab(tabName);
        });

        // Get recommendation button
        $(document).on('click', '#getRecommendationBtn', function() {
            showRecommendation();
        });

        // Allow Enter key in input fields to trigger recommendation
        $(document).on('keypress', '#userHeight, #userWeight', function(e) {
            if (e.which === 13) {
                e.preventDefault();
                showRecommendation();
            }
        });

        // Close popup with Escape key
        $(document).on('keydown', function(e) {
            if (e.key === 'Escape' && $('#sizeGuideModal').hasClass('active')) {
                closeSizeGuide();
            }
        });
    });

    // Expose open function globally for initialization
    window.openSizeGuide = openSizeGuide;
    window.closeSizeGuide = closeSizeGuide;

})(jQuery);

