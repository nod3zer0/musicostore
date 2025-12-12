(function () {
    const searchInput = document.getElementById('globalSearch');
    const searchDropdown = document.getElementById('searchDropdown');
    let debounceTimer;
    const DEBOUNCE_DELAY = 300; // ms
    // Try to get API base URL from data attribute or use default
    const API_BASE_URL = document.body.dataset.apiBaseUrl || 'http://localhost:5220'; // WebAPI base URL

    if (!searchInput) {
        console.warn('Search input not found');
        return;
    }

    searchInput.addEventListener('input', function (e) {
        const query = e.target.value.trim();

        clearTimeout(debounceTimer);

        if (query.length < 2) {
            hideDropdown();
            return;
        }

        debounceTimer = setTimeout(() => {
            performSearch(query);
        }, DEBOUNCE_DELAY);
    });

    // Hide dropdown when clicking outside
    document.addEventListener('click', function (e) {
        if (!searchInput.contains(e.target) && !searchDropdown.contains(e.target)) {
            hideDropdown();
        }
    });

    // Show dropdown when search input is focused and has content
    searchInput.addEventListener('focus', function () {
        if (searchInput.value.trim().length >= 2 && searchDropdown.innerHTML !== '') {
            showDropdown();
        }
    });

    async function performSearch(query) {
        try {
            const response = await fetch(
                `${API_BASE_URL}/api/search/quick?q=${encodeURIComponent(query)}`,
                {
                    headers: {
                        'Accept': 'application/json'
                    }
                }
            );

            if (!response.ok) {
                if (response.status === 400) {
                    const error = await response.json();
                    showError(error.message || 'Invalid search term');
                } else {
                    throw new Error(`HTTP ${response.status}`);
                }
                return;
            }

            const data = await response.json();
            displayResults(data, query);
        } catch (error) {
            console.error('Search error:', error);
            showError('Search failed. Please try again.');
        }
    }

    function displayResults(data, query) {
        const hasProducts = data.products && data.products.length > 0;
        const hasCategories = data.categories && data.categories.length > 0;
        const hasManufacturers = data.manufacturers && data.manufacturers.length > 0;

        if (!hasProducts && !hasCategories && !hasManufacturers) {
            searchDropdown.innerHTML = '<div class="dropdown-item text-muted">No results found</div>';
            showDropdown();
            return;
        }

        let html = '';

        // Products section
        if (hasProducts) {
            html += '<h6 class="dropdown-header">Products</h6>';
            data.products.forEach(product => {
                // TODO: Update with URL to product detail page route once implemented
                html += `
                    <a href="/TestOrder/Details/${product.id}" class="dropdown-item">
                        <div class="d-flex align-items-center">
                            <img src="${escapeHtml(product.imageUrl)}"
                                 alt="${escapeHtml(product.name)}"
                                 class="me-2"
                                 style="width: 40px; height: 40px; object-fit: cover;"
                                 onerror="this.src='/images/placeholder.png'">
                            <div class="flex-grow-1">
                                <div class="fw-bold">${highlightMatch(escapeHtml(product.name), query)}</div>
                                <small class="text-muted">$${product.price.toFixed(2)} - ${escapeHtml(product.manufacturerName)}</small>
                            </div>
                        </div>
                    </a>
                `;
            });
            html += '<div class="dropdown-divider"></div>';
        }

        // Categories section
        if (hasCategories) {
            html += '<h6 class="dropdown-header">Categories</h6>';
            data.categories.forEach(category => {
                html += `
                    <a href="/TestOrder/Index?categoryId=${category.id}" class="dropdown-item">
                        <div class="fw-bold">${highlightMatch(escapeHtml(category.name), query)}</div>
                        <small class="text-muted">${category.productCount} product${category.productCount !== 1 ? 's' : ''}</small>
                    </a>
                `;
            });
            html += '<div class="dropdown-divider"></div>';
        }

        // Manufacturers section
        if (hasManufacturers) {
            html += '<h6 class="dropdown-header">Manufacturers</h6>';
            data.manufacturers.forEach(manufacturer => {
                html += `
                    <a href="/TestOrder/Index?manufacturerId=${manufacturer.id}" class="dropdown-item">
                        <div class="fw-bold">${highlightMatch(escapeHtml(manufacturer.name), query)}</div>
                        <small class="text-muted">${escapeHtml(manufacturer.country)} - ${manufacturer.productCount} product${manufacturer.productCount !== 1 ? 's' : ''}</small>
                    </a>
                `;
            });
        }

        searchDropdown.innerHTML = html;
        showDropdown();
    }

    function showError(message) {
        searchDropdown.innerHTML = `<div class="dropdown-item text-danger">${escapeHtml(message)}</div>`;
        showDropdown();
    }

    function showDropdown() {
        searchDropdown.style.display = 'block';
        searchDropdown.classList.add('show');
    }

    function hideDropdown() {
        searchDropdown.style.display = 'none';
        searchDropdown.classList.remove('show');
    }

    function escapeHtml(text) {
        if (!text) return '';
        const div = document.createElement('div');
        div.textContent = text;
        return div.innerHTML;
    }

    function highlightMatch(text, query) {
        if (!query || !text) return text;

        // Create a case-insensitive regex to find the query
        const regex = new RegExp(`(${escapeRegex(query)})`, 'gi');
        return text.replace(regex, '<mark>$1</mark>');
    }

    function escapeRegex(string) {
        return string.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
    }

    // Clear search on Escape key
    searchInput.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') {
            searchInput.value = '';
            hideDropdown();
            searchInput.blur();
        }
    });
})();
