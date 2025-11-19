/**
 * Product Image Gallery Navigation
 * Handles image gallery with arrow navigation, thumbnails, keyboard, and touch support
 */

(function() {
    'use strict';

    /**
     * Initialize product gallery
     */
    function initProductGallery() {
        const galleries = document.querySelectorAll('.product-gallery');
        
        galleries.forEach(function(gallery) {
            const imagesData = gallery.getAttribute('data-images');
            if (!imagesData) return;
            
            const images = imagesData.split(',').map(function(img) {
                return img.trim();
            }).filter(function(img) {
                return img.length > 0;
            });
            
            if (images.length === 0) return;
            
            // If only one image, add single class and return
            if (images.length === 1) {
                gallery.classList.add('product-gallery--single');
                return;
            }
            
            const galleryMain = gallery.querySelector('.product-gallery__main');
            const mainImage = gallery.querySelector('.gallery-main-image');
            const prevBtn = gallery.querySelector('.gallery-nav--prev');
            const nextBtn = gallery.querySelector('.gallery-nav--next');
            const counter = gallery.querySelector('.gallery-counter');
            const thumbnailsContainer = gallery.querySelector('.product-gallery__thumbnails');
            
            if (!galleryMain || !mainImage || !prevBtn || !nextBtn || !counter || !thumbnailsContainer) return;
            
            let currentIndex = 0;
            const imageBasePath = '/Areas/Admin/Images/Product_Images/';
            
            /**
             * Update main image
             */
            function updateMainImage(index) {
                if (index < 0 || index >= images.length) return;
                
                currentIndex = index;
                const imagePath = imageBasePath + images[index];
                
                // Add fade effect
                mainImage.classList.add('fade-out');
                
                setTimeout(function() {
                    mainImage.src = imagePath;
                    mainImage.alt = 'Product image ' + (index + 1);
                    mainImage.classList.remove('fade-out');
                    mainImage.classList.add('fade-in', 'animating');
                    
                    setTimeout(function() {
                        mainImage.classList.remove('fade-in', 'animating');
                    }, 300);
                }, 150);
                
                // Update counter
                const currentSpan = counter.querySelector('.current');
                if (currentSpan) {
                    currentSpan.textContent = index + 1;
                }
                
                // Update navigation buttons
                updateNavigationButtons();
                
                // Update thumbnails
                updateThumbnails();
            }
            
            /**
             * Update navigation buttons state
             */
            function updateNavigationButtons() {
                if (currentIndex === 0) {
                    prevBtn.disabled = true;
                    prevBtn.classList.add('disabled');
                } else {
                    prevBtn.disabled = false;
                    prevBtn.classList.remove('disabled');
                }
                
                if (currentIndex === images.length - 1) {
                    nextBtn.disabled = true;
                    nextBtn.classList.add('disabled');
                } else {
                    nextBtn.disabled = false;
                    nextBtn.classList.remove('disabled');
                }
            }
            
            /**
             * Update thumbnails active state
             */
            function updateThumbnails() {
                const thumbnails = thumbnailsContainer.querySelectorAll('.thumbnail-item');
                thumbnails.forEach(function(thumb, index) {
                    if (index === currentIndex) {
                        thumb.classList.add('active');
                        // Scroll thumbnail into view
                        thumb.scrollIntoView({ behavior: 'smooth', block: 'nearest', inline: 'center' });
                    } else {
                        thumb.classList.remove('active');
                    }
                });
            }
            
            /**
             * Create thumbnails
             */
            function createThumbnails() {
                thumbnailsContainer.innerHTML = '';
                
                images.forEach(function(imageName, index) {
                    const thumbItem = document.createElement('div');
                    thumbItem.className = 'thumbnail-item';
                    if (index === 0) {
                        thumbItem.classList.add('active');
                    }
                    thumbItem.setAttribute('data-index', index);
                    thumbItem.setAttribute('tabindex', '0');
                    thumbItem.setAttribute('role', 'button');
                    thumbItem.setAttribute('aria-label', 'Xem ảnh ' + (index + 1));
                    
                    const thumbImg = document.createElement('img');
                    thumbImg.src = imageBasePath + imageName;
                    thumbImg.alt = 'Thumbnail ' + (index + 1);
                    thumbImg.loading = 'lazy';
                    
                    thumbItem.appendChild(thumbImg);
                    thumbnailsContainer.appendChild(thumbItem);
                    
                    // Click handler
                    thumbItem.addEventListener('click', function() {
                        updateMainImage(index);
                    });
                    
                    // Keyboard handler
                    thumbItem.addEventListener('keydown', function(e) {
                        if (e.key === 'Enter' || e.key === ' ') {
                            e.preventDefault();
                            updateMainImage(index);
                        }
                    });
                });
            }
            
            /**
             * Navigate to previous image
             */
            function goToPrevious() {
                if (currentIndex > 0) {
                    updateMainImage(currentIndex - 1);
                }
            }
            
            /**
             * Navigate to next image
             */
            function goToNext() {
                if (currentIndex < images.length - 1) {
                    updateMainImage(currentIndex + 1);
                }
            }
            
            // Event listeners
            prevBtn.addEventListener('click', goToPrevious);
            nextBtn.addEventListener('click', goToNext);
            
            // Keyboard navigation
            gallery.addEventListener('keydown', function(e) {
                if (e.target.tagName === 'INPUT' || e.target.tagName === 'TEXTAREA') {
                    return; // Don't interfere with form inputs
                }
                
                if (e.key === 'ArrowLeft') {
                    e.preventDefault();
                    goToPrevious();
                } else if (e.key === 'ArrowRight') {
                    e.preventDefault();
                    goToNext();
                }
            });
            
            // Touch/swipe support for mobile
            let touchStartX = 0;
            let touchEndX = 0;
            
            galleryMain.addEventListener('touchstart', function(e) {
                touchStartX = e.changedTouches[0].screenX;
            }, { passive: true });
            
            galleryMain.addEventListener('touchend', function(e) {
                touchEndX = e.changedTouches[0].screenX;
                handleSwipe();
            }, { passive: true });
            
            function handleSwipe() {
                const swipeThreshold = 50;
                const diff = touchStartX - touchEndX;
                
                if (Math.abs(diff) > swipeThreshold) {
                    if (diff > 0) {
                        // Swipe left - next image
                        goToNext();
                    } else {
                        // Swipe right - previous image
                        goToPrevious();
                    }
                }
            }
            
            // Initialize
            createThumbnails();
            updateNavigationButtons();
            updateMainImage(0);
        });
    }
    
    // Initialize when DOM is ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initProductGallery);
    } else {
        // DOM is already ready
        initProductGallery();
    }
    
    // Also initialize on dynamic content load (if using AJAX)
    if (typeof jQuery !== 'undefined') {
        jQuery(document).on('ajaxComplete', function() {
            setTimeout(initProductGallery, 100);
        });
    }
    
})();

