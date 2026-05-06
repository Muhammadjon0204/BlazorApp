document.addEventListener('DOMContentLoaded', function () {
    const sidebar = document.getElementById('adminSidebar');
    const overlay = document.getElementById('adminSidebarOverlay');
    const toggle = document.getElementById('adminSidebarToggle');
    const close = document.getElementById('adminSidebarClose');

    function openSidebar() {
        sidebar?.classList.add('active');
        overlay?.classList.add('active');
        toggle?.classList.add('hidden');
    }

    function closeSidebar() {
        sidebar?.classList.remove('active');
        overlay?.classList.remove('active');
        toggle?.classList.remove('hidden');
    }

    toggle?.addEventListener('click', openSidebar);
    close?.addEventListener('click', closeSidebar);
    overlay?.addEventListener('click', closeSidebar);

    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') closeSidebar();
    });
});


    function openEditModal(id, title, description, price, level, categoryId) {
    document.getElementById("editId").value = id;
    document.getElementById("editTitle").value = title;
    document.getElementById("editDescription").value = description;
    document.getElementById("editPrice").value = price;
    document.getElementById("editLevel").value = level;
    document.getElementById("editCategory").value = categoryId;

    document.getElementById("editCourseModal").style.display = "flex";
        function openEditModal(id, title, description, price, level, categoryId, instructorId) {
            document.getElementById('editId').value = id;
            document.getElementById('editTitle').value = title;
            document.getElementById('editDescription').value = description;
            document.getElementById('editPrice').value = price;
            document.getElementById('editLevel').value = level;
            document.getElementById('editCategory').value = categoryId;
            document.getElementById('editInstructor').value = instructorId;

            document.getElementById('editCourseModal').classList.add('show');
        }
}

    function closeEditModal() {
    document.getElementById("editCourseModal").style.display = "none";
}
