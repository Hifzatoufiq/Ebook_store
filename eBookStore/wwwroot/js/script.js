document.addEventListener('DOMContentLoaded', () => {
    const navbar = document.querySelector('.navbar');

    // Navbar Scroll Effect
    window.addEventListener('scroll', () => {
        if (window.scrollY > 50) {
            navbar.style.padding = '1rem 0';
            navbar.style.boxShadow = '0 10px 30px rgba(26, 42, 58, 0.1)';
            navbar.style.background = 'rgba(253, 250, 246, 0.98)';
        } else {
            navbar.style.padding = '1.5rem 0';
            navbar.style.boxShadow = 'none';
            navbar.style.background = 'rgba(253, 250, 246, 0.9)';
        }
    });

    // Contact Form Submission
    const contactForm = document.getElementById('contactForm');
    if (contactForm) {
        contactForm.addEventListener('submit', (e) => {
            e.preventDefault();
            alert('Your inquiry has been sent. Our concierge will contact you shortly.');
            contactForm.reset();
        });
    }

    // Product Detail Thumbnail Switcher
    const thumbnails = document.querySelectorAll('.thumbnail-item');
    const mainImage = document.getElementById('mainProductImage');

    if (thumbnails.length > 0 && mainImage) {
        thumbnails.forEach(thumb => {
            thumb.addEventListener('click', () => {
                const newSrc = thumb.getAttribute('src').replace('w=400', 'w=1200');

                // Smooth transition for main image
                mainImage.style.opacity = '0';
                setTimeout(() => {
                    mainImage.setAttribute('src', newSrc);
                    mainImage.style.opacity = '1';
                }, 200);

                // Update active state
                thumbnails.forEach(t => {
                    t.classList.add('opacity-50');
                    t.classList.remove('active');
                });
                thumb.classList.remove('opacity-50');
                thumb.classList.add('active');
            });
        });
    }

    // Quantity Selector Logic
    const qtyInput = document.getElementById('qtyInput');
    const qtyPlus = document.getElementById('qtyPlus');
    const qtyMinus = document.getElementById('qtyMinus');

    if (qtyInput && qtyPlus && qtyMinus) {
        qtyPlus.addEventListener('click', () => {
            let val = parseInt(qtyInput.value);
            if (val < 99) qtyInput.value = val + 1;
        });

        qtyMinus.addEventListener('click', () => {
            let val = parseInt(qtyInput.value);
            if (val > 1) qtyInput.value = val - 1;
        });
    }

    // Cart Logic
    const cartItemsWrapper = document.getElementById('cart-items-wrapper');
    if (cartItemsWrapper) {
        const updateCartTotals = () => {
            const items = document.querySelectorAll('.cart-item');
            let subtotal = 0;
            let totalItems = 0;

            items.forEach(item => {
                const price = parseFloat(item.getAttribute('data-price'));
                const qty = parseInt(item.querySelector('.cart-qty-input').value);
                const itemTotal = price * qty;

                item.querySelector('.item-total').textContent = itemTotal.toFixed(2);
                subtotal += itemTotal;
                totalItems += qty;
            });

            const subtotalEl = document.getElementById('cart-subtotal');
            const totalEl = document.getElementById('cart-total');
            const countBadge = document.getElementById('cart-count-badge');

            if (subtotalEl) subtotalEl.textContent = subtotal.toFixed(2);
            if (totalEl) totalEl.textContent = subtotal.toFixed(2);
            //if (countBadge) countBadge.textContent = totalItems;
            if (countBadge) countBadge.textContent = items.length;

            // Show empty state if no items
            if (items.length === 0) {
                document.getElementById('empty-cart-msg').classList.remove('d-none');
                document.getElementById('cart-summary-container').classList.add('d-none');
                const header = document.querySelector('.row.border-bottom.pb-3.mb-4');
                if (header) header.classList.add('d-none');
            }
        };

        // Event delegation for cart actions
        cartItemsWrapper.addEventListener('click', (e) => {
            const target = e.target;
            const cartItem = target.closest('.cart-item');

            if (!cartItem) return;

            // Handle Remove
            if (target.closest('.remove-item-btn')) {
                cartItem.style.opacity = '0';
                cartItem.style.transform = 'translateX(20px)';
                cartItem.style.transition = 'all 0.3s ease';
                setTimeout(() => {
                    cartItem.remove();
                    updateCartTotals();
                }, 300);
                return;
            }

            // Handle Quantity Plus
            //if (target.closest('.cart-qty-plus')) {
            //    const input = cartItem.querySelector('.cart-qty-input');
            //    let val = parseInt(input.value);
            //    if (val < 99) {
            //        input.value = val + 1;
            //        updateCartTotals();
            //    }
            //    return;
            //}
            if (target.closest('.cart-qty-plus')) {

                const input = cartItem.querySelector('.cart-qty-input');
                let val = parseInt(input.value);

                if (val < 99) {

                    val++;
                    input.value = val;

                    const cartId = cartItem.getAttribute("data-id");

                    fetch('/product/UpdateCartQuantity', {
                        method: 'POST',
                        headers: {
                            'Content-Type': 'application/json'
                        },
                        body: JSON.stringify({
                            id: cartId,
                            quantity: val
                        })
                    });

                    updateCartTotals();
                }
            }

            // Handle Quantity Minus
            //if (target.closest('.cart-qty-minus')) {
            //    const input = cartItem.querySelector('.cart-qty-input');
            //    let val = parseInt(input.value);
            //    if (val > 1) {
            //        input.value = val - 1;
            //        updateCartTotals();
            //    }
            //    return;
            //}


            if (target.closest('.cart-qty-minus')) {

                const input = cartItem.querySelector('.cart-qty-input');
                let val = parseInt(input.value);

                if (val > 1) {

                    val--;
                    input.value = val;

                    const cartId = cartItem.getAttribute("data-id");

                    fetch('/product/UpdateCartQuantity', {
                        method: 'POST',
                        headers: {
                            'Content-Type': 'application/json'
                        },
                        body: JSON.stringify({
                            id: cartId,
                            quantity: val
                        })
                    });

                    updateCartTotals();
                }
            }
        });

        // Initial calculation
        updateCartTotals();
    }

    // Search Overlay Logic
    const searchToggles = document.querySelectorAll('.search-toggle');
    const searchClose = document.querySelector('.search-close');
    const searchOverlay = document.getElementById('searchOverlay');
    const searchInput = document.querySelector('.search-overlay-input');

    if (searchOverlay) {
        searchToggles.forEach(toggle => {
            toggle.addEventListener('click', (e) => {
                e.preventDefault();
                searchOverlay.classList.add('active');
                setTimeout(() => {
                    if (searchInput) searchInput.focus();
                }, 100);
            });
        });

        if (searchClose) {
            searchClose.addEventListener('click', () => {
                searchOverlay.classList.remove('active');
            });
        }

        // Close on escape key
        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape' && searchOverlay.classList.contains('active')) {
                searchOverlay.classList.remove('active');
            }
        });
    }
});

    document.getElementById("searchBtn").addEventListener("click", function () {

        let query = document.getElementById("searchInput").value;

    if(query.trim() !== "")
    {
        window.location.href = "/Home/Search?query=" + encodeURIComponent(query);
    }

});

    document.getElementById("searchInput").addEventListener("keypress", function(e){

    if(e.key === "Enter")
    {
        let query = document.getElementById("searchInput").value;

    if(query.trim() !== "")
    {
        window.location.href = "/Home/Search?query=" + encodeURIComponent(query);
        }
    }

});
