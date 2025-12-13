(function () {
    document.addEventListener('DOMContentLoaded', function () {
        // Handle category toggle buttons
        const toggleButtons = document.querySelectorAll('.category-toggle');

        toggleButtons.forEach(function (button) {
            button.addEventListener('click', function (e) {
                e.preventDefault();
                e.stopPropagation();

                const categoryId = this.getAttribute('data-category-id');
                const subcategoryList = document.querySelector(`.subcategory-list[data-parent-id="${categoryId}"]`);
                const isExpanded = this.classList.contains('expanded');

                if (isExpanded) {
                    // Collapse
                    this.classList.remove('expanded');
                    if (subcategoryList) {
                        subcategoryList.classList.remove('show');
                    }
                } else {
                    // Expand
                    this.classList.add('expanded');
                    if (subcategoryList) {
                        subcategoryList.classList.add('show');
                    }
                }
            });
        });
    });
})();
