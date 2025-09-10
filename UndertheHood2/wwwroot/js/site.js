document.addEventListener('DOMContentLoaded', () => {
    /* ================= Sidebar Toggle ================= */
    const sidebarToggle = document.querySelector('#sidebarToggle');
    const sidebar = document.querySelector('#sidebar');
    if (sidebarToggle && sidebar) {
        sidebarToggle.addEventListener('click', () => {
            sidebar.classList.toggle('collapsed');
            sidebar.classList.add('transition-all');
        });
    }

    /* ================= Dark Mode Toggle ================= */
    const darkModeToggle = document.querySelector('#darkModeToggle');
    if (darkModeToggle) {
        darkModeToggle.addEventListener('click', () => {
            document.documentElement.classList.toggle('dark');
            localStorage.setItem(
                'theme',
                document.documentElement.classList.contains('dark') ? 'dark' : 'light'
            );
        });

        // Load preference on page load
        if (localStorage.getItem('theme') === 'dark') {
            document.documentElement.classList.add('dark');
        }
    }

    /* ================= Table Row Hover Highlight ================= */
    const rows = document.querySelectorAll('.table-hover tbody tr');
    rows.forEach(row => {
        row.addEventListener('mouseenter', () => row.classList.add('table-active'));
        row.addEventListener('mouseleave', () => row.classList.remove('table-active'));
    });

    /* ================= Toast Notifications ================= */
    window.showToast = function (message, type = 'info') {
        const toastContainer = document.querySelector('#toastContainer') || createToastContainer();
        const toast = document.createElement('div');
        toast.className = `toast fade-in shadow-sm px-3 py-2 mb-2 rounded-md text-sm bg-${type}`;
        toast.innerHTML = `
            <div class="flex justify-between items-center">
                <span>${message}</span>
                <button class="btn-close ms-3" aria-label="Close">&times;</button>
            </div>
        `;

        toast.querySelector('.btn-close').addEventListener('click', () => toast.remove());
        toastContainer.appendChild(toast);

        setTimeout(() => toast.remove(), 4000);
    };

    function createToastContainer() {
        const container = document.createElement('div');
        container.id = 'toastContainer';
        container.style.position = 'fixed';
        container.style.top = '1rem';
        container.style.right = '1rem';
        container.style.zIndex = '1055';
        document.body.appendChild(container);
        return container;
    }

    /* ================= Smooth Scroll for Anchor Links ================= */
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            e.preventDefault();
            const target = document.querySelector(this.getAttribute('href'));
            if (target) {
                target.scrollIntoView({ behavior: 'smooth', block: 'start' });
            }
        });
    });

    /* ================= Dynamic Table Search / Filter ================= */
    const searchInput = document.querySelector('#employeeSearch');
    if (searchInput) {
        searchInput.addEventListener('input', function () {
            const filter = this.value.toLowerCase();
            const rows = document.querySelectorAll('#employeeTable tbody tr');

            rows.forEach(row => {
                const text = row.textContent.toLowerCase();
                row.style.display = text.includes(filter) ? '' : 'none';
            });
        });
    }
});
