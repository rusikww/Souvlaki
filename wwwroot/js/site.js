const search = document.getElementById("search");

if (search) {
    search.addEventListener("input", function () {
        const value = search.value.toLowerCase();
        const rows = document.querySelectorAll("#menu tbody tr");

        for (const row of rows) {
            row.hidden = !row.cells[0].textContent.toLowerCase().includes(value);
        }
    });
}
