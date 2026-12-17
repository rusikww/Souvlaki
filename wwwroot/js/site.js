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

const quantities = document.querySelectorAll(".quantity");
const total = document.getElementById("total");

if (total) {
    for (const input of quantities) {
        input.addEventListener("input", function () {
            let sum = 0;
            for (const item of quantities) {
                sum += Number(item.value) * Number(item.dataset.price);
            }
            total.textContent = sum.toFixed(2);
        });
    }
}
