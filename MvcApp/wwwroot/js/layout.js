document.addEventListener('DOMContentLoaded', function () {
    const sidebar = document.getElementById('mainSidebar');
    const overlay = document.getElementById('sidebarOverlay');
    const toggleBtn = document.getElementById('sidebarToggle');
    const closeBtn = document.getElementById('sidebarClose');
    const hoverZone = document.getElementById('sidebarHoverZone');

    let sidebarPinned = false;
    let openedByHover = false;
    let closeHoverTimer = null;

    const profileBtn = document.getElementById('profileMenuBtn');
    const profileMenu = document.getElementById('profileFloatingMenu');
    const profileArrow = document.querySelector('.profile-arrow');

    const logoutModal = document.getElementById('logoutModal');
    const logoutOpenBtn = document.getElementById('logoutOpenBtn');
    const logoutCancelBtn = document.getElementById('logoutCancelBtn');
    const logoutConfirmBtn = document.getElementById('logoutConfirmBtn');
    const logoutForm = document.getElementById('logoutForm');

    function openSidebarByClick() {
        sidebarPinned = true;
        openedByHover = false;

        sidebar?.classList.add('active');
        overlay?.classList.add('active');
        toggleBtn?.classList.add('hidden');
    }

    function openSidebarByHover() {
        if (sidebarPinned) return;

        openedByHover = true;

        sidebar?.classList.add('active');
        overlay?.classList.remove('active');
        toggleBtn?.classList.add('hidden');
    }

    function closeSidebar() {
        sidebarPinned = false;
        openedByHover = false;

        sidebar?.classList.remove('active');
        overlay?.classList.remove('active');
        toggleBtn?.classList.remove('hidden');
    }

    function closeHoverSidebar() {
        if (sidebarPinned) return;
        if (!openedByHover) return;

        openedByHover = false;
        sidebar?.classList.remove('active');
        toggleBtn?.classList.remove('hidden');
    }

    toggleBtn?.addEventListener('click', function (e) {
        e.preventDefault();
        openSidebarByClick();
    });

    closeBtn?.addEventListener('click', closeSidebar);
    overlay?.addEventListener('click', closeSidebar);

    hoverZone?.addEventListener('mouseenter', function () {
        clearTimeout(closeHoverTimer);
        openSidebarByHover();
    });

    sidebar?.addEventListener('mouseenter', function () {
        clearTimeout(closeHoverTimer);
    });

    sidebar?.addEventListener('mouseleave', function () {
        if (!openedByHover || sidebarPinned) return;

        closeHoverTimer = setTimeout(function () {
            closeHoverSidebar();
        }, 120);
    });

    document.addEventListener('mousemove', function (e) {
        if (!openedByHover || sidebarPinned || !sidebar) return;

        const rect = sidebar.getBoundingClientRect();

        const insideSidebar =
            e.clientX >= rect.left &&
            e.clientX <= rect.right &&
            e.clientY >= rect.top &&
            e.clientY <= rect.bottom;

        const insideHoverZone = e.clientX <= 18;

        if (!insideSidebar && !insideHoverZone) {
            closeHoverSidebar();
        }
    });

    profileBtn?.addEventListener('click', function (e) {
        e.stopPropagation();
        profileMenu?.classList.toggle('show');
        profileArrow?.classList.toggle('rotate');
    });

    profileMenu?.addEventListener('click', function (e) {
        e.stopPropagation();
    });

    document.addEventListener('click', function () {
        profileMenu?.classList.remove('show');
        profileArrow?.classList.remove('rotate');
    });

    logoutOpenBtn?.addEventListener('click', function () {
        profileMenu?.classList.remove('show');
        profileArrow?.classList.remove('rotate');
        logoutModal?.classList.add('show');
    });

    logoutCancelBtn?.addEventListener('click', function () {
        logoutModal?.classList.remove('show');
    });

    logoutModal?.addEventListener('click', function (e) {
        if (e.target === logoutModal) {
            logoutModal.classList.remove('show');
        }
    });

    logoutConfirmBtn?.addEventListener('click', function () {
        logoutForm?.submit();
    });

    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') {
            closeSidebar();
            profileMenu?.classList.remove('show');
            profileArrow?.classList.remove('rotate');
            logoutModal?.classList.remove('show');
        }
    });
});